using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class RewardPostedAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<RewardPosted>
{
    public Task Consume(ConsumeContext<RewardPosted> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(RewardPosted),
            context.Message,
            context.Message.PostedAt,
            context.CancellationToken);
}
