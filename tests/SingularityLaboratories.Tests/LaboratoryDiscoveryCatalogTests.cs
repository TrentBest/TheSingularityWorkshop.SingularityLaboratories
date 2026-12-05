using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class LaboratoryDiscoveryCatalogTests
{
    [Test]
    public void Create_ProjectsOnlyDeclaredCampusAndExperimentMetadata()
    {
        var campus = TeachingResearchCampusFixture.Create();
        var experiment = new ExperimentDefinition(
            "electrical-thermal-coupling", "1.0.0", "Electrical to Thermal Coupling",
            "physics.electrical-thermal-coupling", "1.0.0",
            ScientificValidationLevel.EducationalModel,
            ["Lumped thermal capacity is assumed."],
            ["This educational model is not a validated appliance prediction."]);

        var catalog = LaboratoryDiscoveryCatalog.Create(campus, [experiment]);

        Assert.That(catalog.Id, Is.EqualTo(campus.Id));
        Assert.That(catalog.Version, Is.EqualTo(campus.Version));
        Assert.That(catalog.Workspaces, Has.Count.EqualTo(2));
        Assert.That(catalog.Experiments, Has.Count.EqualTo(1));

        var workspace = catalog.Workspaces.Single(x => x.Id == "teaching-physics-workspace");
        Assert.That(workspace.FacilityId, Is.EqualTo("teaching-hall"));
        Assert.That(workspace.Instruments.Single().Version, Is.EqualTo("1.0.0"));
        Assert.That(workspace.Instruments.Single().MeasurementChannels.Single().UnitSymbol, Is.EqualTo("K"));

        var discovered = catalog.Experiments.Single();
        Assert.That(discovered.Id, Is.EqualTo(experiment.Id));
        Assert.That(discovered.ModelVersion, Is.EqualTo(experiment.ModelVersion));
        Assert.That(discovered.ValidationLevel, Is.EqualTo(ScientificValidationLevel.EducationalModel));
        Assert.That(discovered.ValidationAssessmentState, Is.Null);
        Assert.That(discovered.Assumptions, Is.EqualTo(experiment.Assumptions));
        Assert.That(discovered.Limitations, Is.EqualTo(experiment.Limitations));
    }

    [Test]
    public void Create_ProducesReadOnlySnapshots()
    {
        var catalog = LaboratoryDiscoveryCatalog.Create(TeachingResearchCampusFixture.Create());
        var workspaces = (IList<LaboratoryDiscoveryWorkspace>)catalog.Workspaces;
        var apparatus = (IList<LaboratoryDiscoveryApparatus>)workspaces[0].Apparatus;
        var instruments = (IList<LaboratoryDiscoveryInstrument>)workspaces[0].Instruments;
        var channels = (IList<LaboratoryDiscoveryMeasurementChannel>)instruments[0].MeasurementChannels;

        Assert.That(workspaces.IsReadOnly, Is.True);
        Assert.That(apparatus.IsReadOnly, Is.True);
        Assert.That(instruments.IsReadOnly, Is.True);
        Assert.That(channels.IsReadOnly, Is.True);
        Assert.Throws<NotSupportedException>(() => workspaces.RemoveAt(0));
        Assert.Throws<NotSupportedException>(() => apparatus.RemoveAt(0));
        Assert.Throws<NotSupportedException>(() => instruments.RemoveAt(0));
        Assert.Throws<NotSupportedException>(() => channels.RemoveAt(0));
    }

    [Test]
    public void Create_RejectsNullCampusAndDuplicateExperimentVersions()
    {
        Assert.Throws<ArgumentNullException>(() => LaboratoryDiscoveryCatalog.Create(null!));

        var experiment = new ExperimentDefinition(
            "sample", "1.0.0", "Sample", "sample-model", "1.0.0",
            ScientificValidationLevel.ConceptDemonstration,
            ["Assumption."], ["Limitation."]);

        Assert.Throws<ArgumentException>(() => LaboratoryDiscoveryCatalog.Create(
            TeachingResearchCampusFixture.Create(), [experiment, experiment]));
    }

    [Test]
    public void Create_RejectsNullExperimentEntries()
    {
        Assert.Throws<ArgumentException>(() => LaboratoryDiscoveryCatalog.Create(
            TeachingResearchCampusFixture.Create(), new ExperimentDefinition[] { null! }));
    }
}
