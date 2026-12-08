using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// Stores immutable staff-assignment lifecycle events as individual JSON documents.
/// Event IDs are hashed before becoming filenames; writes are atomic and non-overwriting.
/// </summary>
/// <remarks>
/// Filesystem history can be modified by an actor with sufficient storage access. This store
/// does not authenticate actors, authorize changes, enforce lifecycle transitions, revoke host
/// access, or provide tamper-evident/protected audit infrastructure.
/// </remarks>
public sealed class FileSystemLaboratoryStaffAssignmentEventStore : ILaboratoryStaffAssignmentEventStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string _directory;

    public FileSystemLaboratoryStaffAssignmentEventStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = Path.GetFullPath(directory);
        Directory.CreateDirectory(_directory);
    }

    public async ValueTask AppendAsync(
        LaboratoryStaffAssignmentEvent staffEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(staffEvent);
        cancellationToken.ThrowIfCancellationRequested();

        var destination = GetPath(staffEvent.EventId);
        var temporary = Path.Combine(_directory, $".{Guid.NewGuid():N}.tmp");
        try
        {
            await using (var stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, staffEvent, SerializerOptions, cancellationToken)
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

    public async ValueTask<IReadOnlyList<LaboratoryStaffAssignmentEvent>> ListAsync(
        string assignmentId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assignmentId);
        cancellationToken.ThrowIfCancellationRequested();

        var normalizedId = assignmentId.Trim();
        var events = new List<LaboratoryStaffAssignmentEvent>();
        foreach (var path in Directory.EnumerateFiles(_directory, "*.json", SearchOption.TopDirectoryOnly))
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read,
                4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var staffEvent = await JsonSerializer.DeserializeAsync<LaboratoryStaffAssignmentEvent>(
                stream, SerializerOptions, cancellationToken).ConfigureAwait(false);

            if (staffEvent is null ||
                !string.Equals(Path.GetFullPath(path), GetPath(staffEvent.EventId), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("A persisted staff-assignment event has an invalid identity or filename.");

            if (string.Equals(staffEvent.AssignmentId, normalizedId, StringComparison.Ordinal))
                events.Add(staffEvent);
        }

        return Array.AsReadOnly(events
            .OrderBy(item => item.RecordedAtUtc)
            .ThenBy(item => item.EventId, StringComparer.Ordinal)
            .ToArray());
    }

    private string GetPath(string eventId)
    {
        var normalized = eventId.Trim();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
        return Path.Combine(_directory, $"{hash}.json");
    }
}
