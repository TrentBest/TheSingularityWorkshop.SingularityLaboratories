using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class ExperimentCampaignExecutionComparisonTests
{
    [Test]
    public void Compare_IgnoresRunIdentityAndTimestampsWhenEvidenceIsEquivalent()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":42}");

        var comparison = ExperimentCampaignExecutionComparison.Compare(before, after);

        Assert.That(comparison.IsEquivalent, Is.True);
        Assert.That(comparison.Differences, Is.Empty);
        Assert.That(comparison.BeforeExecutionId, Is.EqualTo(before.ExecutionId));
        Assert.That(comparison.AfterExecutionId, Is.EqualTo(after.ExecutionId));
    }

    [Test]
    public void Compare_ReportsChangedOpaqueResultByStableHashWithoutInterpretingIt()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":43}");

        var comparison = ExperimentCampaignExecutionComparison.Compare(before, after);

        Assert.That(comparison.IsEquivalent, Is.False);
        Assert.That(comparison.Differences, Has.Count.EqualTo(1));
        var difference = comparison.Differences[0];
        Assert.That(difference.ScenarioId, Is.EqualTo("baseline"));
        Assert.That(difference.ResultChanged, Is.True);
        Assert.That(difference.ConfigurationChanged, Is.False);
        Assert.That(difference.BeforeResultSha256, Is.Not.EqualTo(difference.AfterResultSha256));
        Assert.That(difference.BeforeResultSha256, Does.Match("^[A-F0-9]{64}$"));
    }

    [Test]
    public void Compare_ReportsConfigurationPayloadChanges()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(
            Guid.NewGuid(), 2, "{\"temperatureC\":42}", configurationPayload: "{\"voltageV\":13}");

        var comparison = ExperimentCampaignExecutionComparison.Compare(before, after);

        Assert.That(comparison.IsEquivalent, Is.False);
        Assert.That(comparison.Differences, Has.Count.EqualTo(1));
        Assert.That(comparison.Differences[0].ConfigurationChanged, Is.True);
        Assert.That(comparison.Differences[0].ResultChanged, Is.False);
    }

    [Test]
    public void Compare_ReportsScenarioStatusChanges()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(
            Guid.NewGuid(), 2, "{\"temperatureC\":42}", boundaryStatus: ExperimentCampaignScenarioStatus.Failed);

        var comparison = ExperimentCampaignExecutionComparison.Compare(before, after);

        Assert.That(comparison.IsEquivalent, Is.False);
        Assert.That(comparison.Differences, Has.Count.EqualTo(1));
        Assert.That(comparison.Differences[0].ScenarioId, Is.EqualTo("boundary"));
        Assert.That(comparison.Differences[0].BeforeStatus, Is.EqualTo(ExperimentCampaignScenarioStatus.NotRun));
        Assert.That(comparison.Differences[0].AfterStatus, Is.EqualTo(ExperimentCampaignScenarioStatus.Failed));
    }

    [Test]
    public void Compare_RejectsDifferentCampaignOrModelVersions()
    {
        var baseline = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var differentCampaign = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":42}", campaignVersion: "2.0.0");

        Assert.Throws<ArgumentException>(() =>
            ExperimentCampaignExecutionComparison.Compare(baseline, differentCampaign));
    }

    [Test]
    public void Compare_RejectsDifferentCampaignObjectiveUnderTheSameVersion()
    {
        var baseline = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var changed = CreateExecution(
            Guid.NewGuid(), 2, "{\"temperatureC\":42}",
            campaignObjective: "A different objective under the same version.");

        Assert.Throws<ArgumentException>(() =>
            ExperimentCampaignExecutionComparison.Compare(baseline, changed));
    }

    [Test]
    public void Compare_RejectsDifferentScenarioConfigurationUnderTheSameVersion()
    {
        var baseline = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var changed = CreateExecution(
            Guid.NewGuid(), 2, "{\"temperatureC\":42}",
            runConfigurationPayload: "{\"voltageV\":13}");

        Assert.Throws<ArgumentException>(() =>
            ExperimentCampaignExecutionComparison.Compare(baseline, changed));
    }

    [Test]
    public void Compare_RejectsDifferentScenarioCountUnderTheSameVersion()
    {
        var baseline = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var changed = CreateExecution(
            Guid.NewGuid(), 2, "{\"temperatureC\":42}",
            includeAdditionalScenario: true);

        Assert.Throws<ArgumentException>(() =>
            ExperimentCampaignExecutionComparison.Compare(baseline, changed));
    }

    private static ExperimentCampaignExecutionRecord CreateExecution(
        Guid executionId,
        int second,
        string result,
        string campaignVersion = "1.0.0",
        string configurationPayload = "{\"voltageV\":12}",
        ExperimentCampaignScenarioStatus boundaryStatus = ExperimentCampaignScenarioStatus.NotRun,
        string campaignObjective = "Compare declared thermal response.",
        bool includeAdditionalScenario = false,
        string? runConfigurationPayload = null)
    {
        const string campaignId = "thermal-study";
        const string experimentId = "electrical-thermal";
        const string experimentVersion = "1.2.0";
        const string modelId = "electrical-thermal-coupling";
        const string modelVersion = "2.1.0";
        var configuration = new ExperimentConfiguration(
            experimentId, experimentVersion, 1, "application/json", configurationPayload);
        var campaign = new ExperimentCampaignDefinition(
            campaignId, campaignVersion, campaignObjective,
            experimentId, experimentVersion, modelId, modelVersion,
            ["Temperature remains within the declared envelope."],
            [
                new ExperimentCampaignScenario(
                    "baseline", "Baseline", ExperimentScenarioKind.Baseline,
                    "Reference condition.", configuration),
                new ExperimentCampaignScenario(
                    "boundary", "Boundary", ExperimentScenarioKind.Boundary,
                    "Boundary condition.", new ExperimentConfiguration(
                        experimentId, experimentVersion, 1, "application/json", "{\"voltageV\":15}")),
                .. (includeAdditionalScenario
                    ? new[]
                    {
                        new ExperimentCampaignScenario(
                            "stress", "Stress", ExperimentScenarioKind.Sensitivity,
                            "Additional sensitivity condition.", new ExperimentConfiguration(
                                experimentId, experimentVersion, 1, "application/json", "{\"voltageV\":18}"))
                    }
                    : Array.Empty<ExperimentCampaignScenario>())
            ]);
        var started = new DateTimeOffset(2026, 12, 18, 12, 0, second, TimeSpan.Zero);
        var run = new ExperimentRunRecord(
            Guid.NewGuid(), "thermal-lab", "1.0.0", experimentId, experimentVersion,
            modelId, modelVersion, 1, "application/json", runConfigurationPayload ?? configuration.Payload,
            ScientificValidationLevel.EducationalModel, started, started.AddSeconds(1),
            "application/json", result, ["Ideal fixed-voltage source."],
            ["Educational fixture; not a validated appliance prediction."]);
        var boundary = boundaryStatus == ExperimentCampaignScenarioStatus.Failed
            ? new ExperimentCampaignScenarioResult(
                "boundary", boundaryStatus, null, "FixtureFailure", "Declared boundary fixture failure.")
            : new ExperimentCampaignScenarioResult("boundary", boundaryStatus, null);
        return new ExperimentCampaignExecutionRecord(
            executionId, campaignId, campaignVersion, campaign,
            "thermal-lab", "1.0.0", experimentId, experimentVersion, modelId, modelVersion,
            started, started.AddSeconds(2), ExperimentCampaignExecutionStatus.PartiallyCompleted,
            [
                new ExperimentCampaignScenarioResult(
                    "baseline", ExperimentCampaignScenarioStatus.Completed, run),
                boundary,
                .. (includeAdditionalScenario
                    ? new[]
                    {
                        new ExperimentCampaignScenarioResult(
                            "stress", ExperimentCampaignScenarioStatus.NotRun, null)
                    }
                    : Array.Empty<ExperimentCampaignScenarioResult>())
            ]);
    }
}
