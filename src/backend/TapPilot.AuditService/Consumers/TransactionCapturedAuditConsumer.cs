using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class TransactionCapturedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<TransactionCaptured>
{
    public Task Consume(ConsumeContext<TransactionCaptured> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(TransactionCaptured),
            context.Message,
            context.Message.CapturedAt,
            context.CancellationToken);
}
