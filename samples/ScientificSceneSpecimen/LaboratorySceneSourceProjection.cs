using System.Security.Cryptography;
using System.Text.Json;

namespace TheSingularityWorkshop.SingularityLaboratories.SampleProjection;

/// <summary>
/// Builds a deterministic, graphics-free source snapshot for downstream presentation consumers.
/// This projection preserves scientific identity and provenance; it assigns no geometry, materials,
/// renderer resources, transforms, or camera policy.
/// </summary>
public static class LaboratorySceneSourceProjection
{
    /// <summary>Projects the exact specimen bytes into a stable semantic snapshot.</summary>
    public static LaboratorySceneSourceSnapshot Create(ReadOnlyMemory<byte> specimenJson)
    {
        if (specimenJson.IsEmpty)
            throw new ArgumentException("A specimen document is required.", nameof(specimenJson));

        using var document = JsonDocument.Parse(specimenJson);
        var root = document.RootElement;
        var fixtureId = Required(root, "fixtureId");
        var sourceRevision = root.GetProperty("sourceRevision").GetInt64();
        if (sourceRevision < 0)
            throw new InvalidOperationException("The specimen source revision cannot be negative.");

        var facility = root.GetProperty("facility");
        var experiment = root.GetProperty("experiment");
        var semanticEntities = root.GetProperty("sceneEntities").EnumerateArray()
            .Select(entity => new LaboratorySceneSemanticEntity(
                Required(entity, "semanticId"),
                Required(entity, "source"),
                Required(entity, "role"),
                Required(entity, "label")))
            .ToArray();

        if (semanticEntities.Length == 0 ||
            semanticEntities.Select(entity => entity.SemanticId).Distinct(StringComparer.Ordinal).Count() != semanticEntities.Length)
            throw new InvalidOperationException("The specimen must declare unique semantic scene identities.");

        var rooms = facility.GetProperty("rooms").EnumerateArray()
            .Select(x => Required(x, "id")).ToArray();
        var apparatus = facility.GetProperty("apparatus").EnumerateArray()
            .Select(x => Required(x, "id")).ToArray();
        var instruments = facility.GetProperty("instruments").EnumerateArray()
            .Select(x => Required(x, "id")).ToArray();
        var channels = facility.GetProperty("measurementChannels").EnumerateArray()
            .Select(x => Required(x, "id")).ToArray();

        var digest = Convert.ToHexString(SHA256.HashData(specimenJson.Span)).ToLowerInvariant();
        return new LaboratorySceneSourceSnapshot(
            fixtureId,
            sourceRevision,
            $"sha256:{digest}",
            Required(facility, "id"),
            Required(facility, "version"),
            Required(experiment, "id"),
            Required(experiment, "version"),
            Required(experiment, "modelId"),
            Required(experiment, "modelVersion"),
            Array.AsReadOnly(rooms),
            Array.AsReadOnly(apparatus),
            Array.AsReadOnly(instruments),
            Array.AsReadOnly(channels),
            Array.AsReadOnly(semanticEntities));
    }

    private static string Required(JsonElement element, string propertyName)
    {
        var value = element.GetProperty(propertyName).GetString();
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Specimen property '{propertyName}' must be a non-empty string.");
        return value;
    }
}

/// <summary>Immutable semantic source identity and revision data for a laboratory scene consumer.</summary>
public sealed record LaboratorySceneSourceSnapshot(
    string SourceId,
    long SourceRevision,
    string SourceRevisionId,
    string FacilityId,
    string FacilityVersion,
    string ExperimentId,
    string ExperimentVersion,
    string ModelId,
    string ModelVersion,
    IReadOnlyList<string> RoomIds,
    IReadOnlyList<string> ApparatusIds,
    IReadOnlyList<string> InstrumentIds,
    IReadOnlyList<string> MeasurementChannelIds,
    IReadOnlyList<LaboratorySceneSemanticEntity> SemanticEntities);

/// <summary>A scientific semantic entity with its exact specimen source reference.</summary>
public sealed record LaboratorySceneSemanticEntity(
    string SemanticId,
    string SourceReference,
    string Role,
    string Label);
