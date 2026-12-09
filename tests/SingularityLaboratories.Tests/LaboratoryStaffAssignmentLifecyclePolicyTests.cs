using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class LaboratoryStaffAssignmentLifecyclePolicyTests
{
    private static readonly DateTimeOffset AssignedAt = new(2026, 12, 8, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset RecordedAt = AssignedAt.AddMinutes(1);

    [Test]
    public void Evaluate_AcceptsCreatedAssignmentWithoutTerminalEvent()
    {
        var assignment = CreateAssignment();
        var history = new[] { CreateEvent("created", LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt) };

        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, history);

        Assert.That(result.IsValid, Is.True);
        Assert.That(result.Errors, Is.Empty);
    }

    [Test]
    public void Evaluate_AcceptsOutOfOrderInputWhenEffectiveHistoryIsValid()
    {
        var assignment = CreateAssignment();
        var ended = CreateEvent("ended", LaboratoryStaffAssignmentEventKind.Ended,
            AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1));

        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[]
        {
            ended,
            CreateEvent("created", LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt)
        });

        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void Evaluate_RejectsMissingCreationEvent()
    {
        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(
            CreateAssignment(),
            new[] { CreateEvent("ended", LaboratoryStaffAssignmentEventKind.Ended,
                AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1)) });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("exactly one creation"));
    }

    [Test]
    public void Evaluate_RejectsMultipleTerminalEvents()
    {
        var assignment = CreateAssignment();
        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[]
        {
            CreateEvent("created", LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt),
            CreateEvent("ended", LaboratoryStaffAssignmentEventKind.Ended,
                AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1)),
            CreateEvent("superseded", LaboratoryStaffAssignmentEventKind.Superseded,
                AssignedAt.AddDays(2), AssignedAt.AddDays(2).AddMinutes(1), "assignment-2")
        });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("only one terminal"));
    }

    [Test]
    public void Evaluate_RejectsEventsFromAnotherLaboratory()
    {
        var assignment = CreateAssignment();
        var foreign = new LaboratoryStaffAssignmentEvent(
            "created", assignment.AssignmentId, "other-lab",
            LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt,
            "operator-1", "Created");

        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[] { foreign });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("different laboratory"));
    }

    [Test]
    public void Evaluate_RejectsAnEventAfterTheTerminalEvent()
    {
        var assignment = CreateAssignment();
        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[]
        {
            CreateEvent("created", LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt),
            CreateEvent("ended", LaboratoryStaffAssignmentEventKind.Ended,
                AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1)),
            CreateEvent("late", LaboratoryStaffAssignmentEventKind.Created,
                AssignedAt.AddDays(2), AssignedAt.AddDays(2).AddMinutes(1))
        });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("exactly one creation"));
    }

    [Test]
    public void Evaluate_RejectsSelfSupersession()
    {
        var assignment = CreateAssignment();
        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[]
        {
            CreateEvent("created", LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt),
            CreateEvent("superseded", LaboratoryStaffAssignmentEventKind.Superseded,
                AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1), assignment.AssignmentId)
        });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("cannot supersede itself"));
    }

    [Test]
    public void Evaluate_RejectsDuplicateEventIdentities()
    {
        var assignment = CreateAssignment();
        var duplicateId = "event-duplicate";
        var result = LaboratoryStaffAssignmentLifecyclePolicy.Evaluate(assignment, new[]
        {
            CreateEvent(duplicateId, LaboratoryStaffAssignmentEventKind.Created, AssignedAt, RecordedAt),
            CreateEvent(duplicateId, LaboratoryStaffAssignmentEventKind.Ended,
                AssignedAt.AddDays(1), AssignedAt.AddDays(1).AddMinutes(1))
        });

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Some.Contains("appears more than once"));
    }

    private static LaboratoryStaffAssignment CreateAssignment() =>
        new("assignment-1", "materials-lab", "principal-1", LaboratoryStaffRole.Technician, AssignedAt);

    private static LaboratoryStaffAssignmentEvent CreateEvent(
        string eventId,
        LaboratoryStaffAssignmentEventKind kind,
        DateTimeOffset effectiveAt,
        DateTimeOffset recordedAt,
        string? successor = null) =>
        new(eventId, "assignment-1", "materials-lab", kind, effectiveAt, recordedAt,
            "operator-1", "Lifecycle policy test", successor);
}
