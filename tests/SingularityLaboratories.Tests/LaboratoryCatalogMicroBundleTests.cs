using NUnit.Framework;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.MicroBundles;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class LaboratoryCatalogMicroBundleTests
{
    [Test]
    public void Constructor_ExposesPortableCatalogThroughTypedLoadedBundle()
    {
        var laboratories = new List<LaboratoryDefinition>
        {
            new("electrical-thermal", "1.0.0", "Electrical and thermal lab", "Educational coupling experiment.")
        };
        var facilities = new List<LaboratoryFacility>
        {
            new("teaching-facility", "1.0.0", "Teaching facility",
                [new LaboratoryRoom("bench", "Bench", "Controlled experiments.")],
                [], [], [])
        };

        var campus = new LaboratoryCampus(
            "teaching-campus", "1.0.0", "Teaching campus", "Original flagship research and teaching campus.",
            laboratories,
            facilities,
            [new LaboratoryCampusWorkspace("thermal-workspace", "electrical-thermal", "teaching-facility", "bench")]);
        var campuses = new List<LaboratoryCampus> { campus };
        var bundle = new LaboratoryCatalogMicroBundle(laboratories, facilities, campuses);
        laboratories.Clear();
        facilities.Clear();
        campuses.Clear();

        Assert.That(bundle, Is.InstanceOf<IMicroBundle>());
        Assert.That(bundle, Is.InstanceOf<ILaboratoryCatalogProvider>());
        Assert.That(bundle.Descriptor.Id, Is.EqualTo(LaboratoryCatalogMicroBundle.BundleId));
        Assert.That(bundle.Descriptor.Providers.Select(x => x.Id), Does.Contain(LaboratoryCatalogMicroBundle.ProviderId));
        Assert.That(bundle.Dependencies, Is.Empty);
        Assert.That(bundle.Laboratories, Has.Count.EqualTo(1));
        Assert.That(bundle.Facilities, Has.Count.EqualTo(1));
        Assert.That(bundle.Campuses, Has.Count.EqualTo(1));
        Assert.That(bundle.TryGetCampus("teaching-campus", out var resolvedCampus), Is.True);
        Assert.That(resolvedCampus!.Workspaces[0].RoomId, Is.EqualTo("bench"));
        Assert.That(bundle.TryGetLaboratory("electrical-thermal", out var laboratory), Is.True);
        Assert.That(laboratory!.Version, Is.EqualTo("1.0.0"));
        Assert.That(bundle.TryGetFacility("teaching-facility", out var facility), Is.True);
        Assert.That(facility!.Rooms[0].Id, Is.EqualTo("bench"));
        Assert.That(bundle.TryGetLaboratory("missing", out _), Is.False);
    }

    [Test]
    public void Constructor_RejectsDuplicateCatalogIdentifiers()
    {
        var duplicateLabs = new[]
        {
            new LaboratoryDefinition("lab", "1.0.0", "Lab A", "First."),
            new LaboratoryDefinition("lab", "2.0.0", "Lab B", "Second.")
        };

        Assert.Throws<ArgumentException>(() => new LaboratoryCatalogMicroBundle(duplicateLabs, []));
    }

    [Test]
    public void FsmCos_ComposesCatalogAndHostResolvesTypedProviderFromRuntimeAssembly()
    {
        var laboratory = new LaboratoryDefinition(
            "electrical-thermal", "1.0.0", "Electrical and thermal lab", "Educational coupling experiment.");
        var facility = new LaboratoryFacility(
            "teaching-facility", "1.0.0", "Teaching facility",
            [new LaboratoryRoom("bench", "Bench", "Controlled experiments.")],
            [], [], []);
        var bundle = new LaboratoryCatalogMicroBundle([laboratory], [facility]);
        const string verifiedSha256 = "cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc";
        var catalog = new TestBundleCatalog(bundle);
        var binding = new PlatformMicroBundleDomainBinding(
            LaboratoryCatalogMicroBundle.PortableOntology,
            new PlatformMicroBundleSlot(16),
            LaboratoryCatalogMicroBundle.BundleId,
            bundle,
            bundle.Descriptor.Version,
            verifiedSha256);
        var bindings = new PlatformMicroBundleDomainBindingSet([binding]);
        var manifest = new PortableRuntimeManifest(
            1001,
            [new PortableMicroBundleReference(
                LaboratoryCatalogMicroBundle.PortableOntology,
                bundle.Descriptor.Version,
                verifiedSha256)]);

        var assembly = new FsmCos(catalog).ExecutePortable(manifest, bindings);

        Assert.That(assembly.TryGetBundle<LaboratoryCatalogMicroBundle>(
            LaboratoryCatalogMicroBundle.BundleId, out var loaded), Is.True);
        Assert.That(loaded, Is.SameAs(bundle));
        var provider = (ILaboratoryCatalogProvider)loaded!;
        Assert.That(provider.TryGetLaboratory("electrical-thermal", out var resolved), Is.True);
        Assert.That(resolved, Is.SameAs(laboratory));
        Assert.That(provider.TryGetFacility("teaching-facility", out var resolvedFacility), Is.True);
        Assert.That(resolvedFacility, Is.SameAs(facility));
    }

    [Test]
    public void FsmCos_ComposesCatalogFromContentPinnedPortableManifestAndVerifiedBinding()
    {
        const string verifiedSha256 = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        var bundle = new LaboratoryCatalogMicroBundle(
            [new LaboratoryDefinition("wave-basin", "1.0.0", "Wave basin", "Measured shallow-water evidence.")],
            []);
        var catalog = new TestBundleCatalog(bundle);
        var binding = new PlatformMicroBundleDomainBinding(
            LaboratoryCatalogMicroBundle.PortableOntology,
            new PlatformMicroBundleSlot(17),
            LaboratoryCatalogMicroBundle.BundleId,
            bundle,
            bundle.Descriptor.Version,
            verifiedSha256);
        var bindings = new PlatformMicroBundleDomainBindingSet([binding]);
        var manifest = new PortableRuntimeManifest(
            1002,
            [new PortableMicroBundleReference(
                LaboratoryCatalogMicroBundle.PortableOntology,
                bundle.Descriptor.Version,
                verifiedSha256)]);

        var assembly = new FsmCos(catalog).ExecutePortable(manifest, bindings);

        Assert.That(assembly.TryGetBundle<LaboratoryCatalogMicroBundle>(
            LaboratoryCatalogMicroBundle.BundleId, out var loaded), Is.True);
        Assert.That(loaded, Is.SameAs(bundle));
        Assert.That(loaded!.PortableIdentity.Ontology, Is.EqualTo(LaboratoryCatalogMicroBundle.PortableOntology));
        Assert.That(loaded.PortableIdentity.Version, Is.EqualTo(bundle.Descriptor.Version));
        Assert.That(loaded.PortableDependencies, Is.Empty);
        Assert.That(((ILaboratoryCatalogProvider)loaded).TryGetLaboratory("wave-basin", out var resolved), Is.True);
        Assert.That(resolved!.Id, Is.EqualTo("wave-basin"));
    }

    [Test]
    public void FsmCos_RejectsPortableCatalogWhenMaterializerDigestDoesNotMatchManifest()
    {
        const string manifestSha256 = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        const string materializedSha256 = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
        var bundle = new LaboratoryCatalogMicroBundle([], []);
        var catalog = new TestBundleCatalog(bundle);
        var binding = new PlatformMicroBundleDomainBinding(
            LaboratoryCatalogMicroBundle.PortableOntology,
            new PlatformMicroBundleSlot(18),
            LaboratoryCatalogMicroBundle.BundleId,
            bundle,
            bundle.Descriptor.Version,
            materializedSha256);
        var bindings = new PlatformMicroBundleDomainBindingSet([binding]);
        var manifest = new PortableRuntimeManifest(
            1003,
            [new PortableMicroBundleReference(
                LaboratoryCatalogMicroBundle.PortableOntology,
                bundle.Descriptor.Version,
                manifestSha256)]);

        Assert.Throws<InvalidOperationException>(() =>
            new FsmCos(catalog).ExecutePortable(manifest, bindings));
    }

    [Test]
    public void LoadAndArbitration_RespectNeutralMicroBundleLifecycle()
    {
        var bundle = new LaboratoryCatalogMicroBundle([], []);
        var loadContext = new TestLoadContext();
        var arbitrationContext = new TestArbitrationContext(bundle);

        Assert.DoesNotThrow(() => bundle.Load(loadContext));
        Assert.That(bundle.Arbitrate(arbitrationContext, 0), Is.False);
        Assert.Throws<ArgumentOutOfRangeException>(() => bundle.Arbitrate(arbitrationContext, -1));
    }

    private sealed class TestBundleCatalog(params IMicroBundle[] bundles) : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles =
            bundles.ToDictionary(bundle => bundle.Id);

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            if (_bundles.TryGetValue(bundleId, out var found) &&
                string.Equals(found.Descriptor.Version, version, StringComparison.Ordinal))
            {
                bundle = found;
                return true;
            }

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }

    private sealed class TestLoadContext : IMicroBundleLoadContext
    {
        public ulong RuntimeId => 42;
        public bool TryGetConfiguration(ulong bundleId, out ReadOnlyMemory<byte> configuration)
        {
            configuration = ReadOnlyMemory<byte>.Empty;
            return false;
        }
    }

    private sealed class TestArbitrationContext(IMicroBundle bundle) : IMicroBundleArbitrationContext
    {
        public ulong RuntimeId => 42;
        public IReadOnlyList<IMicroBundle> Bundles { get; } = [bundle];
        public object? ExperienceContext => null;
    }
}
