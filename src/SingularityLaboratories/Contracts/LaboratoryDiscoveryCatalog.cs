namespace TheSingularityWorkshop.SingularityLaboratories.Contracts;

/// <summary>
/// A versioned, read-only discovery projection for host integrations and companions.
/// It exposes only declared Laboratory identities and evidence disclosures; it is not
/// an authorization grant, execution endpoint, telemetry feed, or capability to mutate state.
/// </summary>
public sealed class LaboratoryDiscoveryCatalog
{
    private LaboratoryDiscoveryCatalog(
        string id,
        string version,
        string name,
        IReadOnlyList<LaboratoryDiscoveryWorkspace> workspaces,
        IReadOnlyList<LaboratoryDiscoveryExperiment> experiments)
    {
        Id = id;
        Version = version;
        Name = name;
        Workspaces = workspaces;
        Experiments = experiments;
    }

    /// <summary>Gets the stable identity of the source campus catalog.</summary>
    public string Id { get; }

    /// <summary>Gets the exact source campus version represented by this projection.</summary>
    public string Version { get; }

    /// <summary>Gets the source campus display name.</summary>
    public string Name { get; }

    /// <summary>Gets the declared workspace and facility identities in source order.</summary>
    public IReadOnlyList<LaboratoryDiscoveryWorkspace> Workspaces { get; }

    /// <summary>Gets the explicitly supplied experiment definitions in source order.</summary>
    public IReadOnlyList<LaboratoryDiscoveryExperiment> Experiments { get; }

    /// <summary>
    /// Creates a discovery snapshot from authoritative Laboratory definitions.
    /// No host connectivity, runtime execution, live telemetry, or authorization is inferred.
    /// </summary>
    public static LaboratoryDiscoveryCatalog Create(
        LaboratoryCampus campus,
        IEnumerable<ExperimentDefinition>? experiments = null)
    {
        ArgumentNullException.ThrowIfNull(campus);
        experiments ??= [];

        var overview = LaboratoryCampusOverview.Create(campus);
        var workspaces = overview.Workspaces.Select(workspace =>
        {
            var apparatus = workspace.Apparatus
                .Select(item => new LaboratoryDiscoveryApparatus(item.Id, item.Name, item.ApparatusType))
                .ToArray();
            var instruments = workspace.Instruments.Select(instrument =>
            {
                var channels = instrument.MeasurementChannels
                    .Select(channel => new LaboratoryDiscoveryMeasurementChannel(
                        channel.Id,
                        channel.Name,
                        channel.Quantity,
                        channel.UnitSymbol,
                        channel.SamplingMode,
                        channel.SamplesPerSecond))
                    .ToArray();

                return new LaboratoryDiscoveryInstrument(
                    instrument.Id,
                    instrument.Name,
                    instrument.InstrumentType,
                    instrument.InstrumentVersion,
                    Array.AsReadOnly(channels));
            }).ToArray();

            return new LaboratoryDiscoveryWorkspace(
                workspace.Id,
                workspace.LaboratoryId,
                workspace.LaboratoryName,
                workspace.FacilityId,
                workspace.FacilityName,
                workspace.RoomId,
                workspace.RoomName,
                Array.AsReadOnly(apparatus),
                Array.AsReadOnly(instruments));
        }).ToArray();

        var definitions = experiments.ToArray();
        if (definitions.Any(definition => definition is null))
            throw new ArgumentException("Experiment definitions cannot contain null entries.", nameof(experiments));
        if (definitions.Select(definition => (definition.Id, definition.Version))
            .Distinct().Count() != definitions.Length)
            throw new ArgumentException("Experiment identity and version pairs must be unique.", nameof(experiments));

        var experimentSummaries = definitions.Select(definition => new LaboratoryDiscoveryExperiment(
            definition.Id,
            definition.Version,
            definition.Name,
            definition.ModelId,
            definition.ModelVersion,
            definition.ValidationLevel,
            Array.AsReadOnly(definition.Assumptions.ToArray()),
            Array.AsReadOnly(definition.Limitations.ToArray()),
            definition.ValidationAssessment?.State.ToString(),
            definition.SafetyMetadata?.RiskLevel.ToString())).ToArray();

        return new LaboratoryDiscoveryCatalog(
            campus.Id,
            campus.Version,
            campus.Name,
            Array.AsReadOnly(workspaces),
            Array.AsReadOnly(experimentSummaries));
    }
}

/// <summary>Host-neutral discovery metadata for a declared campus workspace.</summary>
public sealed record LaboratoryDiscoveryWorkspace(
    string Id,
    string LaboratoryId,
    string LaboratoryName,
    string FacilityId,
    string FacilityName,
    string RoomId,
    string RoomName,
    IReadOnlyList<LaboratoryDiscoveryApparatus> Apparatus,
    IReadOnlyList<LaboratoryDiscoveryInstrument> Instruments);

/// <summary>Declared apparatus identity without host interaction or spatial data.</summary>
public sealed record LaboratoryDiscoveryApparatus(string Id, string Name, string Type);

/// <summary>Declared instrument identity and version, not proof of a connected device.</summary>
public sealed record LaboratoryDiscoveryInstrument(
    string Id,
    string Name,
    string Type,
    string Version,
    IReadOnlyList<LaboratoryDiscoveryMeasurementChannel> MeasurementChannels);

/// <summary>Declared observation-channel metadata; contains no measurements or telemetry.</summary>
public sealed record LaboratoryDiscoveryMeasurementChannel(
    string Id,
    string Name,
    string Quantity,
    string UnitSymbol,
    MeasurementSamplingMode SamplingMode,
    double? SamplesPerSecond);

/// <summary>
/// Evidence disclosure for one exact experiment/model version.
/// A validation state is reported only when an assessment exists.
/// </summary>
public sealed record LaboratoryDiscoveryExperiment(
    string Id,
    string Version,
    string Name,
    string ModelId,
    string ModelVersion,
    ScientificValidationLevel ValidationLevel,
    IReadOnlyList<string> Assumptions,
    IReadOnlyList<string> Limitations,
    string? ValidationAssessmentState,
    string? SafetyRiskLevel);
