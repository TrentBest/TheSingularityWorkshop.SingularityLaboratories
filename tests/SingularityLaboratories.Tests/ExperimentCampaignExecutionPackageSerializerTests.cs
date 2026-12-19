using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.Persistence;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class ExperimentCampaignExecutionPackageSerializerTests
{
    [Test]
    public void ExportImport_RoundTripsCompleteCampaignAndRunLineage()
    {
        var expected = CreateExecution();

        var package = ExperimentCampaignExecutionPackageSerializer.ExportToJson(expected);
        var actual = ExperimentCampaignExecutionPackageSerializer.ImportFromJson(package);

        Assert.That(actual.ExecutionId, Is.EqualTo(expected.ExecutionId));
        Assert.That(actual.CampaignDefinition.Scenarios.Select(item => item.Id),
            Is.EqualTo(expected.CampaignDefinition.Scenarios.Select(item => item.Id)));
        Assert.That(actual.Scenarios, Has.Count.EqualTo(2));
        Assert.That(actual.Scenarios[0].Run!.RunId, Is.EqualTo(expected.Scenarios[0].Run!.RunId));
        Assert.That(actual.Scenarios[0].Run!.ConfigurationPayload,
            Is.EqualTo(expected.Scenarios[0].Run!.ConfigurationPayload));
        Assert.That(actual.Scenarios[0].Run!.ResultPayload,
            Is.EqualTo(expected.Scenarios[0].Run!.ResultPayload));
        Assert.That(actual.Scenarios[1].Status, Is.EqualTo(ExperimentCampaignScenarioStatus.Failed));
        Assert.That(actual.Scenarios[1].FailureType, Is.EqualTo(expected.Scenarios[1].FailureType));
        Assert.That(actual.Scenarios[1].FailureMessage, Is.EqualTo(expected.Scenarios[1].FailureMessage));
    }

    [Test]
    public void ExportToJson_IsDeterministicForTheSameExecution()
    {
        var execution = CreateExecution();

        Assert.That(
            ExperimentCampaignExecutionPackageSerializer.ExportToJson(execution),
            Is.EqualTo(ExperimentCampaignExecutionPackageSerializer.ExportToJson(execution)));
    }

    [Test]
    public void ImportFromJson_RejectsTamperedPayload()
    {
        var json = ExperimentCampaignExecutionPackageSerializer.ExportToJson(CreateExecution());
        const string payloadMarker = "\"payload\": \"";
        var payloadStart = json.IndexOf(payloadMarker, StringComparison.Ordinal) + payloadMarker.Length;
        var tampered = json[..payloadStart] +
            (json[payloadStart] == 'A' ? 'B' : 'A') +
            json[(payloadStart + 1)..];

        Assert.Throws<InvalidDataException>(() =>
            ExperimentCampaignExecutionPackageSerializer.ImportFromJson(tampered));
    }

    [Test]
    public void ImportFromJson_RejectsUnsupportedFormatVersion()
    {
        var json = ExperimentCampaignExecutionPackageSerializer.ExportToJson(CreateExecution())
            .Replace("\"formatVersion\": 1", "\"formatVersion\": 2", StringComparison.Ordinal);

        Assert.Throws<NotSupportedException>(() =>
            ExperimentCampaignExecutionPackageSerializer.ImportFromJson(json));
    }

    [Test]
    public void ImportFromJson_RejectsMalformedPackageJson()
    {
        Assert.Throws<InvalidDataException>(() =>
            ExperimentCampaignExecutionPackageSerializer.ImportFromJson("{not-json"));
    }

    private static ExperimentCampaignExecutionRecord CreateExecution()
    {
        var started = DateTimeOffset.Parse("2026-11-23T10:00:00+00:00");
        var run = new ExperimentRunRecord(
            Guid.NewGuid(), "thermal-lab", "1.0.0", "electrical-thermal", "1.2.0",
            "electrical-thermal-model", "2.1.0", 1, "application/json",
            """{"voltageV":12}""", ScientificValidationLevel.EducationalModel,
            started, started.AddSeconds(1), "application/json", """{"temperatureC":42}""",
            ["Ideal fixed-voltage source."], ["No spatial temperature gradients."]);

        var definition = new ExperimentCampaignDefinition(
            "thermal-campaign", "1.0.0", "Compare baseline and upper boundary.",
            "electrical-thermal", "1.2.0", "electrical-thermal-model", "2.1.0",
            ["Temperature remains within the declared envelope."],
            [
                new("baseline", "Baseline", ExperimentScenarioKind.Baseline, "Reference condition.",
                    new ExperimentConfiguration("electrical-thermal", "1.2.0", 1,
                        "application/json", """{"voltageV":12}""")),
                new("boundary", "Boundary", ExperimentScenarioKind.Boundary, "Upper operating condition.",
                    new ExperimentConfiguration("electrical-thermal", "1.2.0", 1,
                        "application/json", """{"voltageV":15}"""))
            ]);

        return new ExperimentCampaignExecutionRecord(
            Guid.NewGuid(), "thermal-campaign", "1.0.0", definition,
            "thermal-lab", "1.0.0", "electrical-thermal", "1.2.0",
            "electrical-thermal-model", "2.1.0", started, started.AddSeconds(2),
            ExperimentCampaignExecutionStatus.PartiallyCompleted,
            [
                new("baseline", ExperimentCampaignScenarioStatus.Completed, run),
                new("boundary", ExperimentCampaignScenarioStatus.Failed, null,
                    "FixtureFailure", "The declared model range was exceeded.")
            ]);
    }
}
