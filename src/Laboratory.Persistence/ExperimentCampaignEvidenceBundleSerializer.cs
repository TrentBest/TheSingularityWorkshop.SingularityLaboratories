using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// A portable set of at least two executions of one immutable campaign version,
/// with deterministic pairwise evidence comparisons.
/// </summary>
public sealed record ExperimentCampaignEvidenceBundle
{
    public ExperimentCampaignEvidenceBundle(
        Guid bundleId,
        DateTimeOffset createdAtUtc,
        IReadOnlyList<ExperimentCampaignExecutionRecord> executions)
    {
        if (bundleId == Guid.Empty)
            throw new ArgumentException("A bundle identity is required.", nameof(bundleId));
        if (createdAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("Bundle creation time must be UTC.", nameof(createdAtUtc));
        ArgumentNullException.ThrowIfNull(executions);
        var snapshot = executions.ToArray();
        if (snapshot.Length < 2 || snapshot.Any(execution => execution is null))
            throw new ArgumentException("An evidence bundle requires at least two complete executions.", nameof(executions));
        if (snapshot.Select(execution => execution.ExecutionId).Distinct().Count() != snapshot.Length)
            throw new ArgumentException("Execution identities must be unique within an evidence bundle.", nameof(executions));

        var comparisons = new List<ExperimentCampaignExecutionComparison>();
        for (var left = 0; left < snapshot.Length; left++)
        for (var right = left + 1; right < snapshot.Length; right++)
            comparisons.Add(ExperimentCampaignExecutionComparison.Compare(snapshot[left], snapshot[right]));

        BundleId = bundleId;
        CreatedAtUtc = createdAtUtc;
        Executions = Array.AsReadOnly(snapshot);
        Comparisons = Array.AsReadOnly(comparisons.ToArray());
    }

    public Guid BundleId { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public IReadOnlyList<ExperimentCampaignExecutionRecord> Executions { get; }
    public IReadOnlyList<ExperimentCampaignExecutionComparison> Comparisons { get; }
}

/// <summary>
/// Exports multi-execution campaign evidence with a hashed manifest and independently
/// hashed execution payloads. Hashes detect byte changes; they do not authenticate a publisher.
/// </summary>
public static class ExperimentCampaignEvidenceBundleSerializer
{
    private const int CurrentFormatVersion = 1;
    private static readonly JsonSerializerOptions PayloadOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };
    private static readonly JsonSerializerOptions PackageOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>Exports a bundle manifest and one independently hashed payload per execution.</summary>
    public static string ExportToJson(ExperimentCampaignEvidenceBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        var entries = bundle.Executions.Select(execution =>
        {
            var payload = JsonSerializer.SerializeToUtf8Bytes(execution, PayloadOptions);
            return new ExecutionEntryDocument
            {
                ExecutionId = execution.ExecutionId,
                Payload = Convert.ToBase64String(payload),
                Sha256 = Convert.ToHexString(SHA256.HashData(payload))
            };
        }).ToArray();

        var manifest = new ManifestDocument
        {
            BundleId = bundle.BundleId,
            CreatedAtUtc = bundle.CreatedAtUtc,
            CampaignId = bundle.Executions[0].CampaignId,
            CampaignVersion = bundle.Executions[0].CampaignVersion,
            ExecutionCount = entries.Length,
            Executions = entries
        };
        var manifestBytes = JsonSerializer.SerializeToUtf8Bytes(manifest, PayloadOptions);
        var package = new ExportPackageDocument
        {
            FormatVersion = CurrentFormatVersion,
            Manifest = Convert.ToBase64String(manifestBytes),
            ManifestSha256 = Convert.ToHexString(SHA256.HashData(manifestBytes))
        };
        return JsonSerializer.Serialize(package, PackageOptions);
    }

    /// <summary>Verifies manifest and execution hashes, then validates all domain relationships.</summary>
    public static ExperimentCampaignEvidenceBundle ImportFromJson(string packageJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageJson);
        ExportPackageDocument package;
        try
        {
            package = JsonSerializer.Deserialize<ExportPackageDocument>(packageJson, PackageOptions)
                ?? throw new InvalidDataException("The campaign evidence bundle is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The campaign evidence bundle is not valid JSON.", exception);
        }

        if (package.FormatVersion != CurrentFormatVersion)
            throw new NotSupportedException($"Campaign evidence bundle format version '{package.FormatVersion}' is not supported.");
        if (string.IsNullOrWhiteSpace(package.Manifest) || string.IsNullOrWhiteSpace(package.ManifestSha256))
            throw new InvalidDataException("The campaign evidence bundle is missing its manifest or manifest digest.");

        byte[] manifestBytes;
        byte[] expectedManifestDigest;
        try
        {
            manifestBytes = Convert.FromBase64String(package.Manifest);
            expectedManifestDigest = Convert.FromHexString(package.ManifestSha256);
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException("The campaign evidence bundle contains malformed manifest encoding.", exception);
        }

        VerifyDigest(manifestBytes, expectedManifestDigest, "manifest");
        ManifestDocument manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<ManifestDocument>(manifestBytes, PayloadOptions)
                ?? throw new InvalidDataException("The campaign evidence bundle manifest is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The campaign evidence bundle manifest cannot be reconstructed.", exception);
        }

        if (manifest.BundleId == Guid.Empty || manifest.ExecutionCount < 2 ||
            manifest.Executions is null || manifest.Executions.Length != manifest.ExecutionCount)
            throw new InvalidDataException("The campaign evidence bundle manifest is incomplete.");
        if (manifest.CreatedAtUtc.Offset != TimeSpan.Zero)
            throw new InvalidDataException("The campaign evidence bundle creation timestamp must be UTC.");

        var executions = new List<ExperimentCampaignExecutionRecord>(manifest.Executions.Length);
        foreach (var entry in manifest.Executions)
        {
            if (entry.ExecutionId == Guid.Empty || string.IsNullOrWhiteSpace(entry.Payload) ||
                string.IsNullOrWhiteSpace(entry.Sha256))
                throw new InvalidDataException("The campaign evidence bundle contains an incomplete execution entry.");

            byte[] payload;
            byte[] expectedDigest;
            try
            {
                payload = Convert.FromBase64String(entry.Payload);
                expectedDigest = Convert.FromHexString(entry.Sha256);
            }
            catch (FormatException exception)
            {
                throw new InvalidDataException("The campaign evidence bundle contains malformed execution encoding.", exception);
            }

            VerifyDigest(payload, expectedDigest, "execution");
            try
            {
                var execution = JsonSerializer.Deserialize<ExperimentCampaignExecutionRecord>(payload, PayloadOptions)
                    ?? throw new InvalidDataException("A campaign evidence execution payload is empty.");
                if (execution.ExecutionId != entry.ExecutionId ||
                    !StringComparer.Ordinal.Equals(execution.CampaignId, manifest.CampaignId) ||
                    !StringComparer.Ordinal.Equals(execution.CampaignVersion, manifest.CampaignVersion))
                    throw new InvalidDataException("An execution payload does not match its manifest identity.");
                executions.Add(execution);
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException("A campaign evidence execution payload cannot be reconstructed.", exception);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidDataException("A campaign evidence execution violates domain invariants.", exception);
            }
        }

        try
        {
            return new ExperimentCampaignEvidenceBundle(manifest.BundleId, manifest.CreatedAtUtc, executions);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException("The campaign evidence bundle violates cross-execution invariants.", exception);
        }
    }

    private static void VerifyDigest(byte[] payload, byte[] expectedDigest, string subject)
    {
        var actualDigest = SHA256.HashData(payload);
        if (expectedDigest.Length != actualDigest.Length ||
            !CryptographicOperations.FixedTimeEquals(expectedDigest, actualDigest))
            throw new InvalidDataException($"The campaign evidence {subject} failed its SHA-256 integrity check.");
    }

    private sealed record ExportPackageDocument
    {
        public required int FormatVersion { get; init; }
        public required string Manifest { get; init; }
        public required string ManifestSha256 { get; init; }
    }

    private sealed record ManifestDocument
    {
        public required Guid BundleId { get; init; }
        public required DateTimeOffset CreatedAtUtc { get; init; }
        public required string CampaignId { get; init; }
        public required string CampaignVersion { get; init; }
        public required int ExecutionCount { get; init; }
        public required ExecutionEntryDocument[] Executions { get; init; }
    }

    private sealed record ExecutionEntryDocument
    {
        public required Guid ExecutionId { get; init; }
        public required string Payload { get; init; }
        public required string Sha256 { get; init; }
    }
}
