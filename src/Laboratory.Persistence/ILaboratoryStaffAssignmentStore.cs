using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Persistence;

/// <summary>
/// Stores immutable laboratory responsibility assignments independently of host identity and
/// authorization services.
/// </summary>
public interface ILaboratoryStaffAssignmentStore
{
    /// <summary>Persists an assignment without replacing an existing assignment identity.</summary>
    ValueTask SaveAsync(
        LaboratoryStaffAssignment assignment,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves an assignment by its stable identity, or null when it does not exist.</summary>
    ValueTask<LaboratoryStaffAssignment?> GetAsync(
        string assignmentId,
        CancellationToken cancellationToken = default);

    /// <summary>Lists assignments for one laboratory in stable identity order.</summary>
    ValueTask<IReadOnlyList<LaboratoryStaffAssignment>> ListAsync(
        string laboratoryId,
        CancellationToken cancellationToken = default);
}
