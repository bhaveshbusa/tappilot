using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class ApplicationSubmittedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<ApplicationSubmitted>
{
    public Task Consume(ConsumeContext<ApplicationSubmitted> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(ApplicationSubmitted),
            context.Message,
            context.Message.SubmittedAt,
            context.CancellationToken);
}
