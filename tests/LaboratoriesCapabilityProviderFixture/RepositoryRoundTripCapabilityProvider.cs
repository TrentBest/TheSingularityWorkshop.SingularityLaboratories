using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.LaboratoriesCapabilityProviderFixture;

/// <summary>A separate assembly artifact that provides the laboratory round-trip capability.</summary>
public sealed class RepositoryRoundTripCapabilityProvider : IPortableMicroBundle
{
    public const string Ontology = "workshop/labs/repository-roundtrip-capability-provider";
    public const string Version = "1.0.0";
    public const ulong DomainId = 6202;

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
