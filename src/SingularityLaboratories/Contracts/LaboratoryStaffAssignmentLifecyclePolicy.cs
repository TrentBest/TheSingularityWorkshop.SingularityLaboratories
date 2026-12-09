namespace TheSingularityWorkshop.SingularityLaboratories.Contracts;

/// <summary>
/// Evaluates whether a staff assignment's recorded lifecycle forms a coherent domain history.
/// </summary>
/// <remarks>
/// This is structural domain validation only. It does not authenticate actors, authorize changes,
/// prove that a successor exists, or enforce host access revocation.
/// </remarks>
public static class LaboratoryStaffAssignmentLifecyclePolicy
{
    public static LaboratoryStaffAssignmentLifecycleEvaluation Evaluate(
        LaboratoryStaffAssignment assignment,
        IEnumerable<LaboratoryStaffAssignmentEvent> events)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        ArgumentNullException.ThrowIfNull(events);

        var history = events.ToArray();
        var errors = new List<string>();

        if (history.Any(item => item is null))
        {
            errors.Add("Lifecycle history cannot contain null events.");
            return new LaboratoryStaffAssignmentLifecycleEvaluation(false, errors);
        }

        foreach (var duplicate in history.GroupBy(item => item.EventId, StringComparer.Ordinal).Where(group => group.Count() > 1))
            errors.Add($"Lifecycle event identity '{duplicate.Key}' appears more than once.");

        foreach (var item in history)
        {
            if (!string.Equals(item.AssignmentId, assignment.AssignmentId, StringComparison.Ordinal))
                errors.Add($"Event '{item.EventId}' belongs to a different assignment.");
            if (!string.Equals(item.LaboratoryId, assignment.LaboratoryId, StringComparison.Ordinal))
                errors.Add($"Event '{item.EventId}' belongs to a different laboratory.");
        }

        if (errors.Count > 0)
            return new LaboratoryStaffAssignmentLifecycleEvaluation(false, errors);

        var ordered = history
            .OrderBy(item => item.EffectiveAtUtc)
            .ThenBy(item => item.RecordedAtUtc)
            .ThenBy(item => item.EventId, StringComparer.Ordinal)
            .ToArray();

        if (ordered.Length == 0)
        {
            errors.Add("Lifecycle history must contain exactly one creation event.");
            return new LaboratoryStaffAssignmentLifecycleEvaluation(false, errors);
        }

        var created = ordered.Where(item => item.Kind == LaboratoryStaffAssignmentEventKind.Created).ToArray();
        if (created.Length != 1)
            errors.Add($"Lifecycle history must contain exactly one creation event; found {created.Length}.");
        else if (created[0].EffectiveAtUtc != assignment.AssignedAtUtc)
            errors.Add("The creation event effective time must match the immutable assignment time.");

        if (ordered[0].Kind != LaboratoryStaffAssignmentEventKind.Created)
            errors.Add("The first effective lifecycle event must create the assignment.");

        var terminalEvents = ordered
            .Where(item => item.Kind is LaboratoryStaffAssignmentEventKind.Ended or LaboratoryStaffAssignmentEventKind.Superseded)
            .ToArray();

        if (terminalEvents.Length > 1)
            errors.Add("An assignment may have only one terminal lifecycle event.");

        if (terminalEvents.Length == 1 && ordered[^1] != terminalEvents[0])
            errors.Add("No lifecycle event may follow an assignment's terminal event.");

        if (terminalEvents.Length == 1 && terminalEvents[0].EffectiveAtUtc <= assignment.AssignedAtUtc)
            errors.Add("A terminal lifecycle event must be effective after assignment creation.");

        if (terminalEvents.Length == 1 &&
            terminalEvents[0].Kind == LaboratoryStaffAssignmentEventKind.Superseded &&
            string.Equals(terminalEvents[0].SuccessorAssignmentId, assignment.AssignmentId, StringComparison.Ordinal))
            errors.Add("An assignment cannot supersede itself.");


        return new LaboratoryStaffAssignmentLifecycleEvaluation(errors.Count == 0, errors);
    }
}

/// <summary>Structural result of evaluating a staff-assignment lifecycle history.</summary>
public sealed record LaboratoryStaffAssignmentLifecycleEvaluation
{
    public LaboratoryStaffAssignmentLifecycleEvaluation(bool isValid, IEnumerable<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors.ToArray();
        if (Errors.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Evaluation errors must be non-empty.", nameof(errors));
        if (isValid != (Errors.Count == 0))
            throw new ArgumentException("Validity must agree with whether errors are present.", nameof(isValid));
        IsValid = isValid;
    }

    public bool IsValid { get; }
    public IReadOnlyList<string> Errors { get; }
}
