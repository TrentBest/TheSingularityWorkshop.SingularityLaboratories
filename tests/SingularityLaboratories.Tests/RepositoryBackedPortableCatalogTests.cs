using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using TheSingularityWorkshop.Experiences.Contracts;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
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
            var bytes = await File.ReadAllBytesAsync(Assembly.GetExecutingAssembly().Location);
            var expectedHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();

            var stored = await repository.PutAsync(
                RepositoryRoundTripPortableBundle.Ontology,
                RepositoryRoundTripPortableBundle.Version,
                bytes);

            Assert.That(stored.Identity.ContentHash, Is.EqualTo(expectedHash));
            Assert.That(stored.Address.BundleId, Is.Not.Zero);

            // The canonical Experience manifest is a separate immutable artifact with its own
            // identity/hash. Its MicroBundle roots remain portable ontology/version/digest tuples.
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
                        expectedHash)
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

            // Provider matching is a separate, pure Experiences contract step. This fixture
            // deliberately uses the same immutable artifact as authored root and provider:
            // it proves selection/closure plumbing, not independent provider implementation.
            var providerArtifact = parsedManifest.Artifacts.Single();
            var provider = new SemanticCapabilityProvider(
                "labs.repository-roundtrip.provider",
                providerArtifact,
                [
                    new ProvidedSemanticCapability(
                        "workshop.laboratories.repository-roundtrip",
                        new ContractVersion(1, 0, 0))
                ]);
            var descriptor = new ArtifactDescriptor(providerArtifact, []);
            var experienceResolution = ExperienceManifestResolver.Resolve(
                parsedManifest,
                [provider],
                [descriptor]);

            Assert.That(experienceResolution.Success, Is.True,
                string.Join("; ", experienceResolution.Issues.Select(issue => issue.Message)));
            Assert.That(experienceResolution.CapabilitySelections, Has.Count.EqualTo(1));
            Assert.That(
                experienceResolution.CapabilitySelections.Single().Provider.ProviderId,
                Is.EqualTo("labs.repository-roundtrip.provider"));
            Assert.That(experienceResolution.OrderedArtifacts, Has.Count.EqualTo(1));
            Assert.That(
                experienceResolution.OrderedArtifacts.Single().Identity.StableKey,
                Is.EqualTo(providerArtifact.StableKey));

            var references = experienceResolution.OrderedArtifacts
                .Select(artifact => new PortableMicroBundleReference(
                    artifact.Identity.BundleId,
                    artifact.Identity.Version,
                    artifact.Identity.Sha256))
                .ToArray();
            var reference = references.Single();
            var slotStore = new FileSystemPlatformMicroBundleSlotStore(Path.Combine(root, "platform-slots"));
            var catalog = new RestPortableMicroBundleCatalog(
                repository,
                new AssemblyMicroBundleArtifactMaterializer(),
                new PlatformMicroBundleSlotIndex(slotStore));

            var bindings = await catalog.PreloadClosureAsync(references);
            // Runtime/session ID is host-local and intentionally distinct from ExperienceId.
            var runtimeManifest = new PortableRuntimeManifest(91001, references);
            var composition = new FsmCos(catalog).ExecutePortable(runtimeManifest, bindings);

            Assert.That(composition.TryGetBundle(RepositoryRoundTripPortableBundle.DomainId, out var loaded), Is.True);
            Assert.That(loaded, Is.InstanceOf<IPortableMicroBundle>());
            var portable = (IPortableMicroBundle)loaded!;
            Assert.That(portable.PortableIdentity.Ontology, Is.EqualTo(reference.Ontology));
            Assert.That(portable.PortableIdentity.Version, Is.EqualTo(reference.Version));
            Assert.That(bindings.Bindings, Has.Count.EqualTo(1));
            Assert.That(bindings.Bindings.Single().VerifiedSha256, Is.EqualTo(expectedHash));
            Assert.That(catalog.TryResolveDomainId(reference.Ontology, out var domainId), Is.True);
            Assert.That(domainId, Is.EqualTo(RepositoryRoundTripPortableBundle.DomainId));
            Assert.That(slotStore.Read().Assignments.ContainsKey(reference.Ontology), Is.True);

            var resolved = await repository.ResolveArtifactAsync(
                new MicroBundleArtifactIdentity(reference.Ontology, reference.Version, expectedHash));
            Assert.That(resolved, Is.Not.Null);
            Assert.That(resolved!.Binding.Address.BundleId, Is.EqualTo(stored.Address.BundleId));
            Assert.That(resolved.Artifact.Content.ToArray(), Is.EqualTo(bytes));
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
