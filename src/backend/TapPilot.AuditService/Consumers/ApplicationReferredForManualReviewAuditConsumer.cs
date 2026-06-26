using MassTransit;
using TapPilot.AuditService.Services;
using TapPilot.Contracts.Events;

namespace TapPilot.AuditService.Consumers;

public sealed class ApplicationReferredForManualReviewAuditConsumer(AuditRecorder auditRecorder)
    : IConsumer<ApplicationReferredForManualReview>
{
    public Task Consume(ConsumeContext<ApplicationReferredForManualReview> context) =>
        auditRecorder.RecordAsync(
            context.Message.CorrelationId,
            context.Message.ApplicationId,
            nameof(ApplicationReferredForManualReview),
            context.Message,
            context.Message.DecidedAt,
            context.CancellationToken);
}
