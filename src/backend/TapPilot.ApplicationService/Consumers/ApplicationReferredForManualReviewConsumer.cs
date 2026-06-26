using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Data;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;

namespace TapPilot.ApplicationService.Consumers;

public sealed class ApplicationReferredForManualReviewConsumer(ApplicationDbContext dbContext)
    : IConsumer<ApplicationReferredForManualReview>
{
    public async Task Consume(ConsumeContext<ApplicationReferredForManualReview> context)
    {
        var message = context.Message;
        var application = await dbContext.Applications
            .SingleOrDefaultAsync(entity => entity.Id == message.ApplicationId, context.CancellationToken);

        if (application is null)
        {
            return;
        }

        application.Status = ApplicationStatus.ManualReview;
        application.UpdatedAt = message.DecidedAt;
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
