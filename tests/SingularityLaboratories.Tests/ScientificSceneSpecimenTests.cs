using System.Text.Json;
using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.Physics;
using TheSingularityWorkshop.SingularityLaboratories.SampleProjection;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class ScientificSceneSpecimenTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = false
    };

    [Test]
    public async Task SceneSourceProjection_PreservesScientificIdentityAndExactByteProvenance()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "scientific-scene-specimen.json");
        var bytes = await File.ReadAllBytesAsync(path);
        var snapshot = LaboratorySceneSourceProjection.Create(bytes);
        var repeated = LaboratorySceneSourceProjection.Create(bytes);

        Assert.Multiple(() =>
        {
            Assert.That(snapshot.SourceId, Is.EqualTo("singularity-laboratories.electrical-thermal-teaching-specimen"));
            Assert.That(snapshot.SourceRevision, Is.EqualTo(1));
            Assert.That(snapshot.SourceRevisionId, Is.EqualTo(repeated.SourceRevisionId));
            Assert.That(snapshot.SourceRevisionId, Does.StartWith("sha256:"));
            Assert.That(snapshot.FacilityId, Is.EqualTo("teaching-calorimetry-facility"));
            Assert.That(snapshot.FacilityVersion, Is.EqualTo("1.0.0"));
            Assert.That(snapshot.ExperimentId, Is.EqualTo("electrical-thermal-coupling"));
            Assert.That(snapshot.ExperimentVersion, Is.EqualTo("1.0.0"));
            Assert.That(snapshot.ModelId, Is.EqualTo("TheSingularityWorkshop.Physics.Experiments.ElectricalThermalCouplingExperiment"));
            Assert.That(snapshot.ModelVersion, Is.EqualTo("0.1.0-alpha.1"));
            Assert.That(snapshot.RoomIds, Is.EqualTo(new[] { "electrical-thermal-bench" }));
            Assert.That(snapshot.ApparatusIds, Is.EqualTo(new[] { "dc-resistive-heater" }));
            Assert.That(snapshot.InstrumentIds, Is.EquivalentTo(new[] { "electrical-meter", "thermal-state-probe" }));
            Assert.That(snapshot.MeasurementChannelIds, Has.Count.EqualTo(5));
            Assert.That(snapshot.SemanticEntities.Select(x => x.SemanticId), Is.EquivalentTo(new[]
            {
                "lab.electrical.bus",
                "lab.electrical.resistive-load",
                "lab.thermal.lumped-body",
                "lab.instrument.electrical-meter",
                "lab.instrument.thermal-probe"
            }));
            Assert.That(snapshot.SemanticEntities.Single(x => x.SemanticId == "lab.thermal.lumped-body").SourceReference,
                Is.EqualTo("experiment.configuration.InitialMassKilograms+SpecificHeatCapacityJoulesPerKilogramKelvin"));
        });

        var changed = bytes.Concat(new byte[] { (byte)' ' }).ToArray();
        Assert.That(LaboratorySceneSourceProjection.Create(changed).SourceRevisionId, Is.Not.EqualTo(snapshot.SourceRevisionId));
    }

    [Test]
    public async Task VersionedSpecimen_BindsFacilitySemanticsToAuthoritativePhysicsObservation()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "scientific-scene-specimen.json");
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        var root = document.RootElement;

        Assert.That(root.GetProperty("schemaVersion").GetInt32(), Is.EqualTo(1));
        Assert.That(root.GetProperty("evidenceClass").GetString(),
            Is.EqualTo("deterministic-educational-model-fixture"));
        Assert.That(root.GetProperty("scientificStatus").GetString(),
            Is.EqualTo("illustrative-model-output-not-physical-measurement"));

        var facilityElement = root.GetProperty("facility");
        var facility = new LaboratoryFacility(
            facilityElement.GetProperty("id").GetString()!,
            facilityElement.GetProperty("version").GetString()!,
            facilityElement.GetProperty("name").GetString()!,
            facilityElement.GetProperty("rooms").EnumerateArray().Select(x => new LaboratoryRoom(
                x.GetProperty("id").GetString()!,
                x.GetProperty("name").GetString()!,
                x.GetProperty("purpose").GetString()!)),
            facilityElement.GetProperty("apparatus").EnumerateArray().Select(x => new LaboratoryApparatus(
                x.GetProperty("id").GetString()!,
                x.GetProperty("name").GetString()!,
                x.GetProperty("apparatusType").GetString()!,
                x.GetProperty("roomId").GetString()!,
                x.GetProperty("description").GetString()!)),
            facilityElement.GetProperty("instruments").EnumerateArray().Select(x => new LaboratoryInstrument(
                x.GetProperty("id").GetString()!,
                x.GetProperty("name").GetString()!,
                x.GetProperty("instrumentType").GetString()!,
                x.GetProperty("apparatusId").GetString()!,
                x.GetProperty("instrumentVersion").GetString()!,
                x.GetProperty("calibrationReference").GetString()!)),
            facilityElement.GetProperty("measurementChannels").EnumerateArray().Select(x => new MeasurementChannel(
                x.GetProperty("id").GetString()!,
                x.GetProperty("name").GetString()!,
                x.GetProperty("instrumentId").GetString()!,
                x.GetProperty("quantity").GetString()!,
                x.GetProperty("unitSymbol").GetString()!,
                Enum.Parse<MeasurementSamplingMode>(x.GetProperty("samplingMode").GetString()!, false))));

        Assert.That(facility.Rooms, Has.Count.EqualTo(1));
        Assert.That(facility.Apparatus, Has.Count.EqualTo(1));
        Assert.That(facility.Instruments, Has.Count.EqualTo(2));
        Assert.That(facility.MeasurementChannels, Has.Count.EqualTo(5));
        Assert.That(facility.Instruments.All(x => x.CalibrationReference == "illustrative-not-calibrated"), Is.True);

        var experiment = root.GetProperty("experiment");
        var model = new ElectricalThermalCouplingModel();
        Assert.That(experiment.GetProperty("id").GetString(), Is.EqualTo(model.Definition.Id));
        Assert.That(experiment.GetProperty("version").GetString(), Is.EqualTo(model.Definition.Version));
        Assert.That(experiment.GetProperty("modelId").GetString(), Is.EqualTo(model.Definition.ModelId));
        Assert.That(experiment.GetProperty("modelVersion").GetString(), Is.EqualTo(model.Definition.ModelVersion));
        Assert.That(experiment.GetProperty("validationLevel").GetString(), Is.EqualTo("EducationalModel"));
        Assert.That(model.Definition.ValidationLevel, Is.EqualTo(ScientificValidationLevel.EducationalModel));

        var configurationElement = experiment.GetProperty("configuration");
        var configuration = new ExperimentConfiguration(
            model.Definition.Id,
            model.Definition.Version,
            configurationElement.GetProperty("schemaVersion").GetInt32(),
            configurationElement.GetProperty("contentType").GetString()!,
            configurationElement.GetProperty("payload").GetRawText());

        var output = await model.ExecuteAsync(configuration);
        var observation = JsonSerializer.Deserialize<ElectricalThermalCouplingObservation>(output.Payload, JsonOptions);
        Assert.That(observation, Is.Not.Null);

        var expected = experiment.GetProperty("expectedObservation");
        Assert.Multiple(() =>
        {
            Assert.That(observation!.TotalCurrentAmperes, Is.EqualTo(expected.GetProperty("TotalCurrentAmperes").GetDouble()).Within(1e-12));
            Assert.That(observation.DemandWatts, Is.EqualTo(expected.GetProperty("DemandWatts").GetDouble()).Within(1e-12));
            Assert.That(observation.ElectricalEnergyJoules, Is.EqualTo(expected.GetProperty("ElectricalEnergyJoules").GetDouble()).Within(1e-12));
            Assert.That(observation.ThermalEnergyTransferJoules, Is.EqualTo(expected.GetProperty("ThermalEnergyTransferJoules").GetDouble()).Within(1e-12));
            Assert.That(observation.EnergyNotTransferredToThermalBodyJoules, Is.EqualTo(expected.GetProperty("EnergyNotTransferredToThermalBodyJoules").GetDouble()).Within(1e-12));
            Assert.That(observation.FinalThermalState.TemperatureKelvin, Is.EqualTo(expected.GetProperty("FinalTemperatureKelvin").GetDouble()).Within(1e-10));
            Assert.That(observation.IsOverloaded, Is.EqualTo(expected.GetProperty("IsOverloaded").GetBoolean()));
            Assert.That(observation.Assumptions, Is.EquivalentTo(model.Definition.Assumptions));
            Assert.That(observation.Limitations, Is.EquivalentTo(model.Definition.Limitations));
        });

        var sceneEntities = root.GetProperty("sceneEntities").EnumerateArray().ToArray();
        var semanticIds = sceneEntities.Select(x => x.GetProperty("semanticId").GetString()).ToArray();
        Assert.That(semanticIds, Has.Length.GreaterThanOrEqualTo(2));
        Assert.That(semanticIds.Distinct(StringComparer.Ordinal).Count(), Is.EqualTo(semanticIds.Length));
        Assert.That(semanticIds, Does.Contain("lab.electrical.resistive-load"));
        Assert.That(semanticIds, Does.Contain("lab.thermal.lumped-body"));
    }
}
