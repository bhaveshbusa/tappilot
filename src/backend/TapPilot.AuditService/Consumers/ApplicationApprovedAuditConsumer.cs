using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class ApplicationApprovedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<ApplicationApproved>
{
    public Task Consume(ConsumeContext<ApplicationApproved> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(ApplicationApproved),
            context.Message,
            context.Message.DecidedAt,
            context.CancellationToken);
}
