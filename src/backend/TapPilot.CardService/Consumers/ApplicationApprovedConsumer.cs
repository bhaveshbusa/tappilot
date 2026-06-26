using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.CardService.Data;
using TapPilot.CardService.Domain;
using TapPilot.Contracts.Events;

namespace TapPilot.CardService.Consumers;

public sealed class ApplicationApprovedConsumer(
    CardDbContext dbContext,
    IPublishEndpoint publishEndpoint,
    ILogger<ApplicationApprovedConsumer> logger) : IConsumer<ApplicationApproved>
{
    public async Task Consume(ConsumeContext<ApplicationApproved> context)
    {
        var message = context.Message;

        var existingCard = await dbContext.Cards
            .AsNoTracking()
            .SingleOrDefaultAsync(
                card => card.ApplicationId == message.ApplicationId,
                context.CancellationToken);

        if (existingCard is not null)
        {
            logger.LogInformation(
                "Card already exists for application {ApplicationId}. Skipping duplicate.",
                message.ApplicationId);
            return;
        }

        var createdAt = DateTime.UtcNow;
        var card = new Card
        {
            Id = Guid.NewGuid(),
            ApplicationId = message.ApplicationId,
            CustomerId = message.ApplicationId,
            CreatedAt = createdAt
        };

        dbContext.Cards.Add(card);

        try
        {
            await dbContext.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException)
        {
            logger.LogInformation(
                "Concurrent card insert detected for application {ApplicationId}. Skipping duplicate.",
                message.ApplicationId);
            return;
        }

        await publishEndpoint.Publish(new CardCreated
        {
            CardId = card.Id,
            ApplicationId = card.ApplicationId,
            CustomerId = card.CustomerId,
            CorrelationId = message.CorrelationId,
            CreatedAt = createdAt
        }, context.CancellationToken);
    }
}
