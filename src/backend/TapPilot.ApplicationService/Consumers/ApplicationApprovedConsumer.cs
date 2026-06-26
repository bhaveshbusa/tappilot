using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Data;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;

namespace TapPilot.ApplicationService.Consumers;

public sealed class ApplicationApprovedConsumer(ApplicationDbContext dbContext) : IConsumer<ApplicationApproved>
{
    public async Task Consume(ConsumeContext<ApplicationApproved> context)
    {
        var message = context.Message;
        var application = await dbContext.Applications
            .SingleOrDefaultAsync(entity => entity.Id == message.ApplicationId, context.CancellationToken);

        if (application is null)
        {
            return;
        }

        application.Status = ApplicationStatus.Approved;
        application.UpdatedAt = message.DecidedAt;
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}
