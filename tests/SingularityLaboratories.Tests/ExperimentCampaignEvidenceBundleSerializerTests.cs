using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.Persistence;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class ExperimentCampaignEvidenceBundleSerializerTests
{
    [Test]
    public void ExportImport_RoundTripsMultipleExecutionsAndPairwiseComparisons()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":43}");
        var expected = new ExperimentCampaignEvidenceBundle(
            Guid.NewGuid(), DateTimeOffset.Parse("2026-12-19T12:00:00+00:00"), [before, after]);

        var package = ExperimentCampaignEvidenceBundleSerializer.ExportToJson(expected);
        var actual = ExperimentCampaignEvidenceBundleSerializer.ImportFromJson(package);

        Assert.That(actual.BundleId, Is.EqualTo(expected.BundleId));
        Assert.That(actual.CreatedAtUtc, Is.EqualTo(expected.CreatedAtUtc));
        Assert.That(actual.Executions.Select(item => item.ExecutionId),
            Is.EqualTo(expected.Executions.Select(item => item.ExecutionId)));
        Assert.That(actual.Comparisons, Has.Count.EqualTo(1));
        Assert.That(actual.Comparisons[0].IsEquivalent, Is.False);
        Assert.That(actual.Comparisons[0].Differences[0].ResultChanged, Is.True);
    }

    [Test]
    public void Constructor_DerivesEveryPairwiseComparisonForThreeExecutions()
    {
        var first = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var second = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":43}");
        var third = CreateExecution(Guid.NewGuid(), 3, "{\"temperatureC\":44}");
        var bundle = new ExperimentCampaignEvidenceBundle(
            Guid.NewGuid(), DateTimeOffset.Parse("2026-12-19T12:00:00+00:00"),
            [first, second, third]);

        Assert.That(bundle.Comparisons, Has.Count.EqualTo(3));
        Assert.That(bundle.Comparisons.Select(item => item.BeforeExecutionId),
            Is.EqualTo(new[] { first.ExecutionId, first.ExecutionId, second.ExecutionId }));
        Assert.That(bundle.Comparisons.Select(item => item.AfterExecutionId),
            Is.EqualTo(new[] { second.ExecutionId, third.ExecutionId, third.ExecutionId }));
    }

    [Test]
    public void ExportToJson_IsDeterministicForTheSameBundle()
    {
        var bundle = CreateBundle();

        Assert.That(
            ExperimentCampaignEvidenceBundleSerializer.ExportToJson(bundle),
            Is.EqualTo(ExperimentCampaignEvidenceBundleSerializer.ExportToJson(bundle)));
    }

    [Test]
    public void ImportFromJson_RejectsTamperedManifest()
    {
        var json = ExperimentCampaignEvidenceBundleSerializer.ExportToJson(CreateBundle());
        const string manifestMarker = "\"manifest\": \"";
        var manifestStart = json.IndexOf(manifestMarker, StringComparison.Ordinal) + manifestMarker.Length;
        var tampered = json[..manifestStart] +
            (json[manifestStart] == 'A' ? 'B' : 'A') +
            json[(manifestStart + 1)..];

        Assert.Throws<InvalidDataException>(() =>
            ExperimentCampaignEvidenceBundleSerializer.ImportFromJson(tampered));
    }

    [Test]
    public void ImportFromJson_RejectsTamperedExecutionPayloadEvenWhenManifestIsRehashed()
    {
        var package = JsonNode.Parse(ExperimentCampaignEvidenceBundleSerializer.ExportToJson(CreateBundle()))!.AsObject();
        var manifestBytes = Convert.FromBase64String(package["manifest"]!.GetValue<string>());
        var manifest = JsonNode.Parse(manifestBytes)!.AsObject();
        var entry = manifest["executions"]!.AsArray()[0]!.AsObject();
        var payload = entry["payload"]!.GetValue<string>();
        entry["payload"] = (payload[0] == 'A' ? "B" : "A") + payload[1..];

        var updatedManifest = JsonSerializer.SerializeToUtf8Bytes(manifest);
        package["manifest"] = Convert.ToBase64String(updatedManifest);
        package["manifestSha256"] = Convert.ToHexString(SHA256.HashData(updatedManifest));

        Assert.Throws<InvalidDataException>(() =>
            ExperimentCampaignEvidenceBundleSerializer.ImportFromJson(package.ToJsonString()));
    }

    [Test]
    public void ImportFromJson_RejectsUnsupportedFormatVersion()
    {
        var json = ExperimentCampaignEvidenceBundleSerializer.ExportToJson(CreateBundle())
            .Replace("\"formatVersion\": 1", "\"formatVersion\": 2", StringComparison.Ordinal);

        Assert.Throws<NotSupportedException>(() =>
            ExperimentCampaignEvidenceBundleSerializer.ImportFromJson(json));
    }

    [Test]
    public void Constructor_RejectsDuplicateExecutionIdentity()
    {
        var execution = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");

        Assert.Throws<ArgumentException>(() =>
            new ExperimentCampaignEvidenceBundle(
                Guid.NewGuid(), DateTimeOffset.Parse("2026-12-19T12:00:00+00:00"),
                [execution, execution]));
    }

    [Test]
    public void Constructor_RejectsExecutionsFromDifferentCampaignVersions()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":43}", campaignVersion: "2.0.0");

        Assert.Throws<ArgumentException>(() =>
            new ExperimentCampaignEvidenceBundle(
                Guid.NewGuid(), DateTimeOffset.Parse("2026-12-19T12:00:00+00:00"),
                [before, after]));
    }

    private static ExperimentCampaignEvidenceBundle CreateBundle()
    {
        var before = CreateExecution(Guid.NewGuid(), 1, "{\"temperatureC\":42}");
        var after = CreateExecution(Guid.NewGuid(), 2, "{\"temperatureC\":42}");
        return new ExperimentCampaignEvidenceBundle(
            Guid.NewGuid(), DateTimeOffset.Parse("2026-12-19T12:00:00+00:00"), [before, after]);
    }

    private static ExperimentCampaignExecutionRecord CreateExecution(
        Guid executionId, int second, string result, string campaignVersion = "1.0.0")
    {
        const string campaignId = "thermal-study";
        const string experimentId = "electrical-thermal";
        const string experimentVersion = "1.2.0";
        const string modelId = "electrical-thermal-coupling";
        const string modelVersion = "2.1.0";
        var configuration = new ExperimentConfiguration(
            experimentId, experimentVersion, 1, "application/json", "{\"voltageV\":12}");
        var campaign = new ExperimentCampaignDefinition(
            campaignId, campaignVersion, "Compare declared thermal response.",
            experimentId, experimentVersion, modelId, modelVersion,
            ["Temperature remains within the declared envelope."],
            [
                new ExperimentCampaignScenario(
                    "baseline", "Baseline", ExperimentScenarioKind.Baseline,
                    "Reference condition.", configuration),
                new ExperimentCampaignScenario(
                    "boundary", "Boundary", ExperimentScenarioKind.Boundary,
                    "Boundary condition.", new ExperimentConfiguration(
                        experimentId, experimentVersion, 1, "application/json", "{\"voltageV\":15}"))
            ]);
        var started = new DateTimeOffset(2026, 12, 19, 12, 0, second, TimeSpan.Zero);
        var run = new ExperimentRunRecord(
            Guid.NewGuid(), "thermal-lab", "1.0.0", experimentId, experimentVersion,
            modelId, modelVersion, 1, "application/json", configuration.Payload,
            ScientificValidationLevel.EducationalModel, started, started.AddSeconds(1),
            "application/json", result, ["Ideal fixed-voltage source."],
            ["Educational fixture; not a validated appliance prediction."]);
        return new ExperimentCampaignExecutionRecord(
            executionId, campaignId, campaignVersion, campaign,
            "thermal-lab", "1.0.0", experimentId, experimentVersion, modelId, modelVersion,
            started, started.AddSeconds(2), ExperimentCampaignExecutionStatus.PartiallyCompleted,
            [
                new ExperimentCampaignScenarioResult(
                    "baseline", ExperimentCampaignScenarioStatus.Completed, run),
                new ExperimentCampaignScenarioResult("boundary", ExperimentCampaignScenarioStatus.NotRun, null)
            ]);
    }
}
