using System.Security.Cryptography;
using System.Text;

namespace TheSingularityWorkshop.SingularityLaboratories.Contracts;

/// <summary>
/// Compares two executions of the same immutable campaign definition without treating
/// opaque model output as a universal numeric or statistical format.
/// </summary>
public sealed record ExperimentCampaignExecutionComparison
{
    private ExperimentCampaignExecutionComparison(
        Guid beforeExecutionId,
        Guid afterExecutionId,
        string campaignId,
        string campaignVersion,
        IReadOnlyList<ExperimentCampaignScenarioDifference> differences)
    {
        BeforeExecutionId = beforeExecutionId;
        AfterExecutionId = afterExecutionId;
        CampaignId = campaignId;
        CampaignVersion = campaignVersion;
        Differences = differences;
    }

    public Guid BeforeExecutionId { get; }
    public Guid AfterExecutionId { get; }
    public string CampaignId { get; }
    public string CampaignVersion { get; }
    public IReadOnlyList<ExperimentCampaignScenarioDifference> Differences { get; }
    public bool IsEquivalent => Differences.Count == 0;

    /// <summary>
    /// Compares scenario outcomes, configuration bytes, and result bytes. Run IDs and
    /// timestamps are retained as provenance but are not treated as scientific differences.
    /// </summary>
    public static ExperimentCampaignExecutionComparison Compare(
        ExperimentCampaignExecutionRecord before,
        ExperimentCampaignExecutionRecord after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);

        RequireSame(before.CampaignId, after.CampaignId, "campaign identity");
        RequireSame(before.CampaignVersion, after.CampaignVersion, "campaign version");
        RequireSame(before.ExperimentId, after.ExperimentId, "experiment identity");
        RequireSame(before.ExperimentVersion, after.ExperimentVersion, "experiment version");
        RequireSame(before.LaboratoryId, after.LaboratoryId, "laboratory identity");
        RequireSame(before.LaboratoryVersion, after.LaboratoryVersion, "laboratory version");
        RequireSame(before.ModelId, after.ModelId, "model identity");
        RequireSame(before.ModelVersion, after.ModelVersion, "model version");
        RequireSameCampaignDefinition(before.CampaignDefinition, after.CampaignDefinition);

        var differences = new List<ExperimentCampaignScenarioDifference>();
        for (var index = 0; index < before.Scenarios.Count; index++)
        {
            var left = before.Scenarios[index];
            var right = after.Scenarios[index];
            if (!StringComparer.Ordinal.Equals(left.ScenarioId, right.ScenarioId))
                throw new ArgumentException("Campaign executions must preserve identical scenario identity and order.");

            var leftRun = left.Run;
            var rightRun = right.Run;
            var configurationChanged = leftRun is not null && rightRun is not null &&
                (leftRun.ConfigurationSchemaVersion != rightRun.ConfigurationSchemaVersion ||
                 !StringComparer.Ordinal.Equals(leftRun.ConfigurationContentType, rightRun.ConfigurationContentType) ||
                 !StringComparer.Ordinal.Equals(leftRun.ConfigurationPayload, rightRun.ConfigurationPayload));
            var resultChanged = leftRun is not null && rightRun is not null &&
                (!StringComparer.Ordinal.Equals(leftRun.ResultContentType, rightRun.ResultContentType) ||
                 !StringComparer.Ordinal.Equals(leftRun.ResultPayload, rightRun.ResultPayload));

            if (left.Status == right.Status && !configurationChanged && !resultChanged)
                continue;

            differences.Add(new ExperimentCampaignScenarioDifference(
                left.ScenarioId,
                left.Status,
                right.Status,
                configurationChanged,
                resultChanged,
                leftRun?.RunId,
                rightRun?.RunId,
                leftRun is null ? null : Hash(leftRun.ResultContentType + "\n" + leftRun.ResultPayload),
                rightRun is null ? null : Hash(rightRun.ResultContentType + "\n" + rightRun.ResultPayload)));
        }

        return new ExperimentCampaignExecutionComparison(
            before.ExecutionId,
            after.ExecutionId,
            before.CampaignId,
            before.CampaignVersion,
            Array.AsReadOnly(differences.ToArray()));
    }

    private static void RequireSameCampaignDefinition(
        ExperimentCampaignDefinition left,
        ExperimentCampaignDefinition right)
    {
        RequireSame(left.Objective, right.Objective, "campaign objective");
        if (!left.AcceptanceCriteria.SequenceEqual(right.AcceptanceCriteria, StringComparer.Ordinal))
            throw new ArgumentException("Campaign comparison requires identical ordered acceptance criteria.");
        if (left.Scenarios.Count != right.Scenarios.Count)
            throw new ArgumentException("Campaign comparison requires identical scenario count and order.");

        for (var index = 0; index < left.Scenarios.Count; index++)
        {
            var leftScenario = left.Scenarios[index];
            var rightScenario = right.Scenarios[index];
            RequireSame(leftScenario.Id, rightScenario.Id, "scenario identity");
            RequireSame(leftScenario.Name, rightScenario.Name, "scenario name");
            RequireSame(leftScenario.Rationale, rightScenario.Rationale, "scenario rationale");
            if (leftScenario.Kind != rightScenario.Kind)
                throw new ArgumentException("Campaign comparison requires identical scenario kinds.");

            var leftConfiguration = leftScenario.Configuration;
            var rightConfiguration = rightScenario.Configuration;
            RequireSame(leftConfiguration.ExperimentId, rightConfiguration.ExperimentId, "scenario experiment identity");
            RequireSame(leftConfiguration.ExperimentVersion, rightConfiguration.ExperimentVersion, "scenario experiment version");
            if (leftConfiguration.SchemaVersion != rightConfiguration.SchemaVersion)
                throw new ArgumentException("Campaign comparison requires identical scenario configuration schema versions.");
            RequireSame(leftConfiguration.ContentType, rightConfiguration.ContentType, "scenario configuration content type");
            RequireSame(leftConfiguration.Payload, rightConfiguration.Payload, "scenario configuration payload");
        }
    }

    private static void RequireSame(string left, string right, string description)
    {
        if (!StringComparer.Ordinal.Equals(left, right))
            throw new ArgumentException($"Campaign comparison requires the same {description}.");
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}

/// <summary>A scenario-level difference between two executions of one campaign version.</summary>
public sealed record ExperimentCampaignScenarioDifference(
    string ScenarioId,
    ExperimentCampaignScenarioStatus BeforeStatus,
    ExperimentCampaignScenarioStatus AfterStatus,
    bool ConfigurationChanged,
    bool ResultChanged,
    Guid? BeforeRunId,
    Guid? AfterRunId,
    string? BeforeResultSha256,
    string? AfterResultSha256);
