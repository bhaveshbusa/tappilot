using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class CardCreatedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<CardCreated>
{
    public Task Consume(ConsumeContext<CardCreated> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(CardCreated),
            context.Message,
            context.Message.CreatedAt,
            context.CancellationToken);
}
