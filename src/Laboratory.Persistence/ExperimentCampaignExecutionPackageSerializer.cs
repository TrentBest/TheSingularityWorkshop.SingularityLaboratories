using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// Exports and imports complete, portable campaign execution evidence.
/// SHA-256 detects accidental or unauthorized byte changes; it is not a signature or trusted timestamp.
/// </summary>
public static class ExperimentCampaignExecutionPackageSerializer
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

    /// <summary>Exports the exact campaign definition and all scenario outcomes, including embedded run records.</summary>
    public static string ExportToJson(ExperimentCampaignExecutionRecord execution)
    {
        ArgumentNullException.ThrowIfNull(execution);
        var payload = JsonSerializer.SerializeToUtf8Bytes(execution, PayloadOptions);
        var package = new ExportPackageDocument
        {
            FormatVersion = CurrentFormatVersion,
            Payload = Convert.ToBase64String(payload),
            Sha256 = Convert.ToHexString(SHA256.HashData(payload))
        };
        return JsonSerializer.Serialize(package, PackageOptions);
    }

    /// <summary>Verifies package format and payload integrity, then reconstructs the execution envelope.</summary>
    public static ExperimentCampaignExecutionRecord ImportFromJson(string packageJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageJson);
        ExportPackageDocument package;
        try
        {
            package = JsonSerializer.Deserialize<ExportPackageDocument>(packageJson, PackageOptions)
                ?? throw new InvalidDataException("The campaign evidence package is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The campaign evidence package is not valid JSON.", exception);
        }

        if (package.FormatVersion != CurrentFormatVersion)
            throw new NotSupportedException($"Campaign evidence package format version '{package.FormatVersion}' is not supported.");
        if (string.IsNullOrWhiteSpace(package.Payload) || string.IsNullOrWhiteSpace(package.Sha256))
            throw new InvalidDataException("The campaign evidence package is missing its payload or integrity digest.");

        byte[] payload;
        byte[] expectedDigest;
        try
        {
            payload = Convert.FromBase64String(package.Payload);
            expectedDigest = Convert.FromHexString(package.Sha256);
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException("The campaign evidence package contains malformed Base64 payload or SHA-256 digest data.", exception);
        }

        var actualDigest = SHA256.HashData(payload);
        if (expectedDigest.Length != actualDigest.Length ||
            !CryptographicOperations.FixedTimeEquals(expectedDigest, actualDigest))
            throw new InvalidDataException("The campaign evidence package failed its SHA-256 integrity check.");

        try
        {
            var execution = JsonSerializer.Deserialize<ExperimentCampaignExecutionRecord>(payload, PayloadOptions)
                ?? throw new InvalidDataException("The campaign evidence package payload is empty.");
            if (execution.ExecutionId == Guid.Empty || execution.Scenarios.Count == 0)
                throw new InvalidDataException("The campaign evidence package does not contain a complete execution envelope.");
            return execution;
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The campaign evidence package payload cannot be reconstructed.", exception);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException("The campaign evidence package violates campaign execution domain invariants.", exception);
        }
    }

    private sealed record ExportPackageDocument
    {
        public required int FormatVersion { get; init; }
        public required string Payload { get; init; }
        public required string Sha256 { get; init; }
    }
}
