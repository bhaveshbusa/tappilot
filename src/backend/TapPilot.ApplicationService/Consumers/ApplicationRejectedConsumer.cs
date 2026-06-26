using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Data;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;

namespace TapPilot.ApplicationService.Consumers;

public sealed class ApplicationRejectedConsumer(ApplicationDbContext dbContext) : IConsumer<ApplicationRejected>
{
    public async Task Consume(ConsumeContext<ApplicationRejected> context)
    {
        var message = context.Message;
        var application = await dbContext.Applications
            .SingleOrDefaultAsync(entity => entity.Id == message.ApplicationId, context.CancellationToken);

        if (application is null)
        {
            return;
        }

        application.Status = ApplicationStatus.Rejected;
        application.UpdatedAt = message.DecidedAt;
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
