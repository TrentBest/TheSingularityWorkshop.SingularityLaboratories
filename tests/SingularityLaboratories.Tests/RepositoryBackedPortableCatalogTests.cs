using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using TheSingularityWorkshop.Experiences.Contracts;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.LaboratoriesCapabilityProviderFixture;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Local;
using TheSingularityWorkshop.MicroBundleRepository.Rest;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class RepositoryBackedPortableCatalogTests
{
    [Test]
    public async Task PortableAssembly_RoundTripsThroughFilesystemRepositoryAndRestCatalog_BeforeFsmCosComposition()
    {
        var root = Path.Combine(Path.GetTempPath(), "labs-repository-roundtrip", Guid.NewGuid().ToString("N"));
        try
        {
            using var factory = new LocalModeRestHostFactory(root);
            using var httpClient = factory.CreateClient();
            using var transport = new HttpClientRestTransport(httpClient);
            var repository = new RestMicroBundleRepository(
                new Uri("http://localhost/"), transport, "local-test-key");

            var authoredBytes = await File.ReadAllBytesAsync(
                typeof(RepositoryRoundTripPortableBundle).Assembly.Location);
            var authoredHash = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(authoredBytes)).ToLowerInvariant();
            var providerBytes = await File.ReadAllBytesAsync(
                typeof(RepositoryRoundTripCapabilityProvider).Assembly.Location);
            var providerHash = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(providerBytes)).ToLowerInvariant();

            var authoredStored = await repository.PutAsync(
                RepositoryRoundTripPortableBundle.Ontology,
                RepositoryRoundTripPortableBundle.Version,
                authoredBytes);
            var providerStored = await repository.PutAsync(
                RepositoryRoundTripCapabilityProvider.Ontology,
                RepositoryRoundTripCapabilityProvider.Version,
                providerBytes);

            Assert.That(authoredStored.Identity.ContentHash, Is.EqualTo(authoredHash));
            Assert.That(providerStored.Identity.ContentHash, Is.EqualTo(providerHash));
            Assert.That(providerHash, Is.Not.EqualTo(authoredHash));

            // The canonical Experience authors one root. The resolver independently selects
            // the provider artifact and adds it to the immutable resolved artifact closure.
            var authoredManifest = new ExperienceManifest
            {
                ExperienceId = 9001, // Test fixture identity only; not a reserved production Experience ID.
                ExperienceKey = "workshop.laboratories.repository-roundtrip.test",
                Version = "1.0.0",
                Title = "Laboratories Repository Round Trip Test",
                Artifacts =
                [
                    new ArtifactIdentity(
                        RepositoryRoundTripPortableBundle.Ontology,
                        RepositoryRoundTripPortableBundle.Version,
                        authoredHash)
                ],
                Requirements =
                [
                    new SemanticInteractionRequirement(
                        "workshop.laboratories.repository-roundtrip",
                        new ContractVersionRange(
                            new ContractVersion(1, 0, 0),
                            new ContractVersion(2, 0, 0)),
                        Required: true,
                        Rationale: "The integration fixture requires its portable repository-roundtrip capability.")
                ]
            };
            var experienceBytes = Encoding.UTF8.GetBytes(authoredManifest.ToCanonicalJson());
            var experienceHash = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(experienceBytes)).ToLowerInvariant();
            var experienceAddress = new ExperienceArtifactAddress(
                authoredManifest.ExperienceId, authoredManifest.Version, experienceHash);
            var experienceArtifact = new ExperienceArtifact(experienceAddress, experienceBytes);
            var publisher = new RestExperiencePublisher(
                new Uri("http://localhost/"), transport, "local-test-key");
            await publisher.PutAsync(experienceArtifact);
            await publisher.PublishAsync(new ExperiencePublication(experienceAddress));

            var experienceReader = new RestExperienceClient(new Uri("http://localhost/"), transport);
            var publishedAddress = await experienceReader.GetPublishedAddressAsync(authoredManifest.ExperienceId);
            Assert.That(publishedAddress, Is.EqualTo(experienceAddress));
            var retrievedExperience = await experienceReader.GetArtifactAsync(publishedAddress!);
            Assert.That(retrievedExperience, Is.Not.Null);
            Assert.That(retrievedExperience!.Content.ToArray(), Is.EqualTo(experienceBytes));
            var parsedManifest = ExperienceManifest.Parse(
                Encoding.UTF8.GetString(retrievedExperience.Content.Span));
            Assert.That(parsedManifest.ExperienceId, Is.EqualTo(authoredManifest.ExperienceId));
            Assert.That(parsedManifest.ExperienceKey, Is.EqualTo(authoredManifest.ExperienceKey));
            Assert.That(parsedManifest.Artifacts, Has.Count.EqualTo(1));
            Assert.That(parsedManifest.Requirements, Has.Count.EqualTo(1));

            var providerArtifact = new ArtifactIdentity(
                RepositoryRoundTripCapabilityProvider.Ontology,
                RepositoryRoundTripCapabilityProvider.Version,
                providerHash);
            var provider = new SemanticCapabilityProvider(
                "labs.repository-roundtrip.provider",
                providerArtifact,
                [
                    new ProvidedSemanticCapability(
                        "workshop.laboratories.repository-roundtrip",
                        new ContractVersion(1, 0, 0))
                ]);
            var descriptors = new[]
            {
                new ArtifactDescriptor(parsedManifest.Artifacts.Single(), []),
                new ArtifactDescriptor(providerArtifact, [])
            };
            var experienceResolution = ExperienceManifestResolver.Resolve(
                parsedManifest,
                [provider],
                descriptors);

            Assert.That(experienceResolution.Success, Is.True,
                string.Join("; ", experienceResolution.Issues.Select(issue => issue.Message)));
            Assert.That(experienceResolution.CapabilitySelections, Has.Count.EqualTo(1));
            Assert.That(
                experienceResolution.CapabilitySelections.Single().Provider.ProviderId,
                Is.EqualTo("labs.repository-roundtrip.provider"));
            Assert.That(experienceResolution.OrderedArtifacts, Has.Count.EqualTo(2));
            Assert.That(
                experienceResolution.OrderedArtifacts.Select(artifact => artifact.Identity.StableKey),
                Is.EquivalentTo(new[] { parsedManifest.Artifacts.Single().StableKey, providerArtifact.StableKey }));

            var references = experienceResolution.OrderedArtifacts
                .Select(artifact => new PortableMicroBundleReference(
                    artifact.Identity.BundleId,
                    artifact.Identity.Version,
                    artifact.Identity.Sha256))
                .ToArray();
            var authoredReference = references.Single(reference =>
                reference.Ontology == RepositoryRoundTripPortableBundle.Ontology);
            var providerReference = references.Single(reference =>
                reference.Ontology == RepositoryRoundTripCapabilityProvider.Ontology);
            var slotStore = new FileSystemPlatformMicroBundleSlotStore(Path.Combine(root, "platform-slots"));
            var catalog = new RestPortableMicroBundleCatalog(
                repository,
                new AssemblyMicroBundleArtifactMaterializer(),
                new PlatformMicroBundleSlotIndex(slotStore));

            var bindings = await catalog.PreloadClosureAsync(references);
            // Runtime/session ID is host-local and intentionally distinct from ExperienceId.
            var runtimeManifest = new PortableRuntimeManifest(91001, references);
            var composition = new FsmCos(catalog).ExecutePortable(runtimeManifest, bindings);

            Assert.That(composition.TryGetBundle(RepositoryRoundTripPortableBundle.DomainId, out var authored), Is.True);
            Assert.That(authored, Is.InstanceOf<IPortableMicroBundle>());
            Assert.That(composition.TryGetBundle(RepositoryRoundTripCapabilityProvider.DomainId, out var providerBundle), Is.True);
            Assert.That(providerBundle, Is.InstanceOf<IPortableMicroBundle>());
            Assert.That(bindings.Bindings, Has.Count.EqualTo(2));
            Assert.That(
                bindings.Bindings.Single(binding => binding.CanonicalOntology == authoredReference.Ontology).VerifiedSha256,
                Is.EqualTo(authoredHash));
            Assert.That(
                bindings.Bindings.Single(binding => binding.CanonicalOntology == providerReference.Ontology).VerifiedSha256,
                Is.EqualTo(providerHash));
            Assert.That(catalog.TryResolveDomainId(authoredReference.Ontology, out var authoredDomainId), Is.True);
            Assert.That(authoredDomainId, Is.EqualTo(RepositoryRoundTripPortableBundle.DomainId));
            Assert.That(catalog.TryResolveDomainId(providerReference.Ontology, out var providerDomainId), Is.True);
            Assert.That(providerDomainId, Is.EqualTo(RepositoryRoundTripCapabilityProvider.DomainId));
            var assignments = slotStore.Read().Assignments;
            Assert.That(assignments.ContainsKey(authoredReference.Ontology), Is.True);
            Assert.That(assignments.ContainsKey(providerReference.Ontology), Is.True);

            var resolvedAuthored = await repository.ResolveArtifactAsync(
                new MicroBundleArtifactIdentity(authoredReference.Ontology, authoredReference.Version, authoredHash));
            var resolvedProvider = await repository.ResolveArtifactAsync(
                new MicroBundleArtifactIdentity(providerReference.Ontology, providerReference.Version, providerHash));
            Assert.That(resolvedAuthored, Is.Not.Null);
            Assert.That(resolvedProvider, Is.Not.Null);
            Assert.That(resolvedAuthored!.Artifact.Content.ToArray(), Is.EqualTo(authoredBytes));
            Assert.That(resolvedProvider!.Artifact.Content.ToArray(), Is.EqualTo(providerBytes));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private sealed class LocalModeRestHostFactory(string root) : WebApplicationFactory<global::Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Repository:Mode"] = "Local",
                    ["Repository:LocalRoot"] = root,
                    ["Repository:WorkshopPublisherKey"] = "local-test-key"
                }));
        }
    }
}

public sealed class RepositoryRoundTripPortableBundle : IPortableMicroBundle
{
    public const string Ontology = "workshop/labs/repository-roundtrip";
    public const string Version = "1.0.0";
    public const ulong DomainId = 6201;

    public MicroBundleDescriptor Descriptor { get; } = new(DomainId, Version);
    public ulong Id => DomainId;
    public PortableMicroBundleReference PortableIdentity => new(Ontology, Version);
    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } = Array.Empty<PortableMicroBundleDependency>();
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } = Array.Empty<MicroBundleDependencyRequest>();

    public void Load(IMicroBundleLoadContext context) => ArgumentNullException.ThrowIfNull(context);

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentOutOfRangeException.ThrowIfNegative(roundIndex);
        return false;
    }
}
