using System.Text.Json;
using TapPilot.AuditService.Data;
using TapPilot.AuditService.Domain;

namespace TapPilot.AuditService.Services;

public sealed class AuditRecorder(AuditDbContext dbContext)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task RecordAsync<T>(
        Guid correlationId,
        Guid entityId,
        string eventType,
        T payload,
        DateTime createdAt,
        CancellationToken cancellationToken)
    {
        var auditEvent = new AuditEvent
        {
            Id = Guid.NewGuid(),
            CorrelationId = correlationId,
            EntityType = "Application",
            EntityId = entityId,
            EventType = eventType,
            PayloadJson = JsonSerializer.Serialize(payload, JsonOptions),
            CreatedAt = createdAt
        };

        dbContext.AuditEvents.Add(auditEvent);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
