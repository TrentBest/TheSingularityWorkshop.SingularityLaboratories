using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// Persists immutable staff responsibility assignments as individual JSON documents.
/// Identity-derived filenames prevent caller-controlled identifiers from becoming filesystem paths.
/// Writes use a same-directory temporary file and a non-overwriting atomic move.
/// </summary>
/// <remarks>
/// This store records responsibility metadata only. It does not authenticate principals,
/// authorize actions, revoke assignments, or provide a protected audit log.
/// </remarks>
public sealed class FileSystemLaboratoryStaffAssignmentStore : ILaboratoryStaffAssignmentStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string _directory;

    public FileSystemLaboratoryStaffAssignmentStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = Path.GetFullPath(directory);
        Directory.CreateDirectory(_directory);
    }

    public async ValueTask SaveAsync(
        LaboratoryStaffAssignment assignment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        cancellationToken.ThrowIfCancellationRequested();

        var destination = GetPath(assignment.AssignmentId);
        var temporary = Path.Combine(_directory, $".{Guid.NewGuid():N}.tmp");
        try
        {
            await using (var stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, assignment, SerializerOptions, cancellationToken)
                    .ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporary, destination, overwrite: false);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    public async ValueTask<LaboratoryStaffAssignment?> GetAsync(
        string assignmentId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assignmentId);
        cancellationToken.ThrowIfCancellationRequested();

        var path = GetPath(assignmentId);
        if (!File.Exists(path))
            return null;

        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read,
            4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var assignment = await JsonSerializer.DeserializeAsync<LaboratoryStaffAssignment>(
            stream, SerializerOptions, cancellationToken).ConfigureAwait(false);

        if (assignment is null ||
            !string.Equals(assignment.AssignmentId, assignmentId.Trim(), StringComparison.Ordinal))
            throw new InvalidDataException("The persisted staff assignment does not match its requested identity.");

        return assignment;
    }

    public async ValueTask<IReadOnlyList<LaboratoryStaffAssignment>> ListAsync(
        string laboratoryId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(laboratoryId);
        cancellationToken.ThrowIfCancellationRequested();

        var assignments = new List<LaboratoryStaffAssignment>();
        foreach (var path in Directory.EnumerateFiles(_directory, "*.json", SearchOption.TopDirectoryOnly))
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read,
                4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var assignment = await JsonSerializer.DeserializeAsync<LaboratoryStaffAssignment>(
                stream, SerializerOptions, cancellationToken).ConfigureAwait(false);

            if (assignment is null || !string.Equals(
                Path.GetFullPath(path), GetPath(assignment.AssignmentId), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("A persisted staff assignment has an invalid identity or filename.");

            if (string.Equals(assignment.LaboratoryId, laboratoryId.Trim(), StringComparison.Ordinal))
                assignments.Add(assignment);
        }

        return Array.AsReadOnly(assignments
            .OrderBy(item => item.AssignmentId, StringComparer.Ordinal)
            .ToArray());
    }

    private string GetPath(string assignmentId)
    {
        var normalized = assignmentId.Trim();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
        return Path.Combine(_directory, $"{hash}.json");
    }
}
