using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class ApplicationRejectedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<ApplicationRejected>
{
    public Task Consume(ConsumeContext<ApplicationRejected> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(ApplicationRejected),
            context.Message,
            context.Message.DecidedAt,
            context.CancellationToken);
}
