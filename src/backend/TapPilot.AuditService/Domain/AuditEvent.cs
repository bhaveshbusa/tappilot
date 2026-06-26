namespace TapPilot.AuditService.Domain;

public sealed class AuditEvent
{
    public Guid Id { get; set; }

    public Guid CorrelationId { get; set; }

    public string EntityType { get; set; } = string.Empty;

    public Guid EntityId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
