namespace Dracma.Contracts.Events;

public record AuditEntryRecorded(
    Guid           CorrelationId,
    string         Service,
    string         Action,
    string?        Actor,
    string         Outcome,
    int            DurationMs,
    string         PayloadJson,
    DateTimeOffset At);
