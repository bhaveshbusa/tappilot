using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapPilot.AuditService.Data;
using TapPilot.Contracts;

namespace TapPilot.AuditService.Controllers;

[ApiController]
[Route("audit/applications")]
public sealed class AuditController(AuditDbContext dbContext) : ControllerBase
{
    [HttpGet("{applicationId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<AuditEventResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuditEventResponse>>> GetByApplicationId(
        Guid applicationId,
        CancellationToken cancellationToken)
    {
        var events = await dbContext.AuditEvents
            .AsNoTracking()
            .Where(auditEvent => auditEvent.EntityId == applicationId)
            .OrderBy(auditEvent => auditEvent.CreatedAt)
            .Select(auditEvent => new AuditEventResponse
            {
                Id = auditEvent.Id,
                CorrelationId = auditEvent.CorrelationId,
                EntityType = auditEvent.EntityType,
                EntityId = auditEvent.EntityId,
                EventType = auditEvent.EventType,
                PayloadJson = auditEvent.PayloadJson,
                CreatedAt = auditEvent.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(events);
    }
}
