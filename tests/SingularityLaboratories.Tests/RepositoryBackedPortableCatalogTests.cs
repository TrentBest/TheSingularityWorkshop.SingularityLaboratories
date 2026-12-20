using System.Reflection;
using System.Text.Json;
using NUnit.Framework;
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
            var storage = new FileSystemMicroBundleRepository(root);
            var transport = new FileSystemRepositoryRestTransport(storage);
            var repository = new RestMicroBundleRepository(
                new Uri("https://repository.test/"), transport, "test-publisher");
            var bytes = await File.ReadAllBytesAsync(Assembly.GetExecutingAssembly().Location);
            var expectedHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();

            var stored = await repository.PutAsync(
                RepositoryRoundTripPortableBundle.Ontology,
                RepositoryRoundTripPortableBundle.Version,
                bytes);

            Assert.That(stored.Identity.ContentHash, Is.EqualTo(expectedHash));
            Assert.That(stored.Address.BundleId, Is.Not.Zero);

            var slotStore = new FileSystemPlatformMicroBundleSlotStore(Path.Combine(root, "platform-slots"));
            var catalog = new RestPortableMicroBundleCatalog(
                repository,
                new AssemblyMicroBundleArtifactMaterializer(),
                new PlatformMicroBundleSlotIndex(slotStore));
            var reference = new PortableMicroBundleReference(
                RepositoryRoundTripPortableBundle.Ontology,
                RepositoryRoundTripPortableBundle.Version,
                expectedHash);

            var bindings = await catalog.PreloadClosureAsync([reference]);
            var manifest = new PortableRuntimeManifest(9001, [reference]);
            var composition = new FsmCos(catalog).ExecutePortable(manifest, bindings);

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

    private sealed class FileSystemRepositoryRestTransport(FileSystemMicroBundleRepository storage) : IRestTransport
    {
        public async Task<RestResponse> SendAsync(RestRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var segments = request.Uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (request.Method == "PUT" && request.Uri.AbsolutePath == "/api/microbundles/identity")
            {
                using var document = JsonDocument.Parse(request.Body!);
                var body = document.RootElement;
                var ontology = body.GetProperty("ontology").GetString()!;
                var version = body.GetProperty("version").GetString()!;
                var bytes = Convert.FromBase64String(body.GetProperty("contentBase64").GetString()!);
                var binding = await storage.PutAsync(ontology, version, bytes, cancellationToken);
                return Json(200, new
                {
                    ontology = binding.Identity.Ontology,
                    version = binding.Identity.Version,
                    contentHash = binding.Identity.ContentHash,
                    bundleId = binding.Address.BundleId
                });
            }

            if (request.Method == "GET" && request.Uri.AbsolutePath == "/api/microbundles/identity")
            {
                var query = ParseQuery(request.Uri.Query);
                var identity = new MicroBundleArtifactIdentity(query["ontology"], query["version"], query["contentHash"]);
                var binding = await storage.ResolveAsync(identity, cancellationToken);
                return binding is null ? Empty(404, "Not Found") : Json(200, new
                {
                    ontology = binding.Identity.Ontology,
                    version = binding.Identity.Version,
                    contentHash = binding.Identity.ContentHash,
                    bundleId = binding.Address.BundleId
                });
            }

            if (request.Method == "GET" && segments.Length == 4 && segments[0] == "api" && segments[1] == "microbundles")
            {
                var address = new MicroBundleArtifactAddress(
                    ulong.Parse(segments[2], System.Globalization.CultureInfo.InvariantCulture),
                    Uri.UnescapeDataString(segments[3]),
                    request.Uri.AbsolutePath.Split('/')[4]);
                var artifact = await storage.GetAsync(address, cancellationToken);
                return artifact is null ? Empty(404, "Not Found") : Json(200, new
                {
                    bundleId = artifact.Address.BundleId,
                    version = artifact.Address.Version,
                    contentHash = artifact.Address.ContentHash,
                    contentBase64 = Convert.ToBase64String(artifact.Content.ToArray())
                });
            }

            return Empty(404, "Not Found");
        }

        private static Dictionary<string, string> ParseQuery(string query) =>
            query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split('=', 2))
                .ToDictionary(
                    part => Uri.UnescapeDataString(part[0]),
                    part => Uri.UnescapeDataString(part.Length == 2 ? part[1] : string.Empty),
                    StringComparer.Ordinal);

        private static RestResponse Json(int status, object value) =>
            new(status, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(value));

        private static RestResponse Empty(int status, string reason) =>
            new(status, reason, new Dictionary<string, string>(), string.Empty);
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
