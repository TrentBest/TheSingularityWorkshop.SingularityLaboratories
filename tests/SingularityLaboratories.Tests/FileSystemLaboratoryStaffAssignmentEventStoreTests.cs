using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.Persistence;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class FileSystemLaboratoryStaffAssignmentEventStoreTests
{
    private static readonly DateTimeOffset RecordedAt =
        new(2026, 12, 8, 7, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task AppendAndListAsync_RoundTripsEventsInDeterministicRecordedOrder()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentEventStore(directory);
            var later = CreateEvent("event-b", "assignment-1", LaboratoryStaffAssignmentEventKind.Ended,
                RecordedAt.AddHours(-1), RecordedAt, "operator-1", "Appointment concluded");
            var earlier = CreateEvent("event-a", "assignment-1", LaboratoryStaffAssignmentEventKind.Created,
                RecordedAt.AddHours(-2), RecordedAt.AddHours(-2), "operator-1", "Appointment created");
            var unrelated = CreateEvent("event-c", "assignment-2", LaboratoryStaffAssignmentEventKind.Created,
                RecordedAt.AddHours(-1), RecordedAt.AddHours(-1), "operator-2", "Different appointment");

            await store.AppendAsync(later);
            await store.AppendAsync(unrelated);
            await store.AppendAsync(earlier);

            var actual = await store.ListAsync("assignment-1");

            Assert.That(actual, Is.EqualTo(new[] { earlier, later }));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task AppendAsync_DoesNotReplaceAnExistingEventIdentity()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentEventStore(directory);
            var original = CreateEvent("event-1", "assignment-1", LaboratoryStaffAssignmentEventKind.Created,
                RecordedAt, RecordedAt, "operator-1", "Created");
            var replacement = CreateEvent("event-1", "assignment-1", LaboratoryStaffAssignmentEventKind.Ended,
                RecordedAt, RecordedAt, "operator-2", "Replacement");

            await store.AppendAsync(original);

            Assert.ThrowsAsync<IOException>(async () => await store.AppendAsync(replacement));
            Assert.That(await store.ListAsync("assignment-1"), Is.EqualTo(new[] { original }));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task AppendAndListAsync_TreatsEventIdentityAsDataRatherThanAPath()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentEventStore(directory);
            var expected = CreateEvent("../outside/event", "assignment-1",
                LaboratoryStaffAssignmentEventKind.Created, RecordedAt, RecordedAt, "operator-1", "Created");

            await store.AppendAsync(expected);

            Assert.That(await store.ListAsync("assignment-1"), Is.EqualTo(new[] { expected }));
            Assert.That(Directory.GetFiles(directory, "*.json"), Has.Length.EqualTo(1));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public void Constructor_RequiresSuccessorForSupersededEvent()
    {
        Assert.Throws<ArgumentException>(() => CreateEvent(
            "event-1", "assignment-1", LaboratoryStaffAssignmentEventKind.Superseded,
            RecordedAt, RecordedAt, "operator-1", "Replaced"));
    }

    [Test]
    public void Constructor_RejectsRecordedTimeBeforeEffectiveTime()
    {
        Assert.Throws<ArgumentException>(() => CreateEvent(
            "event-1", "assignment-1", LaboratoryStaffAssignmentEventKind.Ended,
            RecordedAt, RecordedAt.AddMinutes(-1), "operator-1", "Ended"));
    }

    private static LaboratoryStaffAssignmentEvent CreateEvent(
        string eventId,
        string assignmentId,
        LaboratoryStaffAssignmentEventKind kind,
        DateTimeOffset effectiveAt,
        DateTimeOffset recordedAt,
        string actor,
        string reason,
        string? successor = null) =>
        new(eventId, assignmentId, "materials-lab", kind, effectiveAt, recordedAt, actor, reason, successor);

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "singularity-laboratory-staff-event-tests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
