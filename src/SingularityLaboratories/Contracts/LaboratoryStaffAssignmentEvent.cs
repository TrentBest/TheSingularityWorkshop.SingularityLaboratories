namespace TheSingularityWorkshop.SingularityLaboratories.Contracts;

/// <summary>
/// An immutable domain fact describing a staffing appointment's lifecycle.
/// </summary>
/// <remarks>
/// Events are domain history, not a protected security audit trail. A trusted host must
/// authenticate the actor, authorize the change, protect storage, and enforce access revocation.
/// </remarks>
public sealed record LaboratoryStaffAssignmentEvent
{
    public LaboratoryStaffAssignmentEvent(
        string eventId,
        string assignmentId,
        string laboratoryId,
        LaboratoryStaffAssignmentEventKind kind,
        DateTimeOffset effectiveAtUtc,
        DateTimeOffset recordedAtUtc,
        string actorPrincipalId,
        string reason,
        string? successorAssignmentId = null)
    {
        EventId = Required(eventId, nameof(eventId));
        AssignmentId = Required(assignmentId, nameof(assignmentId));
        LaboratoryId = Required(laboratoryId, nameof(laboratoryId));
        ActorPrincipalId = Required(actorPrincipalId, nameof(actorPrincipalId));
        Reason = Required(reason, nameof(reason));

        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if (effectiveAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("Effective timestamps must be UTC.", nameof(effectiveAtUtc));
        if (recordedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("Recorded timestamps must be UTC.", nameof(recordedAtUtc));
        if (recordedAtUtc < effectiveAtUtc)
            throw new ArgumentException("An event cannot be recorded before its effective time.", nameof(recordedAtUtc));
        if (successorAssignmentId is not null && string.IsNullOrWhiteSpace(successorAssignmentId))
            throw new ArgumentException("A successor assignment identity must be non-empty when supplied.", nameof(successorAssignmentId));
        if (kind == LaboratoryStaffAssignmentEventKind.Superseded && successorAssignmentId is null)
            throw new ArgumentException("A superseded assignment must identify its successor.", nameof(successorAssignmentId));
        if (kind != LaboratoryStaffAssignmentEventKind.Superseded && successorAssignmentId is not null)
            throw new ArgumentException("Only a superseded event may identify a successor.", nameof(successorAssignmentId));

        Kind = kind;
        EffectiveAtUtc = effectiveAtUtc;
        RecordedAtUtc = recordedAtUtc;
        SuccessorAssignmentId = successorAssignmentId?.Trim();
    }

    public string EventId { get; }
    public string AssignmentId { get; }
    public string LaboratoryId { get; }
    public LaboratoryStaffAssignmentEventKind Kind { get; }
    public DateTimeOffset EffectiveAtUtc { get; }
    public DateTimeOffset RecordedAtUtc { get; }
    public string ActorPrincipalId { get; }
    public string Reason { get; }
    public string? SuccessorAssignmentId { get; }

    private static string Required(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }
}

/// <summary>Lifecycle facts for an immutable laboratory staff assignment.</summary>
public enum LaboratoryStaffAssignmentEventKind
{
    Created = 0,
    Ended = 1,
    Superseded = 2
}
