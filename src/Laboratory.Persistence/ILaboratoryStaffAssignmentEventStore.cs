using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// Appends immutable staff-assignment lifecycle facts and retrieves an assignment's history.
/// </summary>
/// <remarks>
/// This is a domain-history store, not tamper-evident or protected audit infrastructure.
/// </remarks>
public interface ILaboratoryStaffAssignmentEventStore
{
    /// <summary>Appends an event without replacing an existing event identity.</summary>
    ValueTask AppendAsync(
        LaboratoryStaffAssignmentEvent staffEvent,
        CancellationToken cancellationToken = default);

    /// <summary>Returns an assignment's events in recorded-time and event-identity order.</summary>
    ValueTask<IReadOnlyList<LaboratoryStaffAssignmentEvent>> ListAsync(
        string assignmentId,
        CancellationToken cancellationToken = default);
}
