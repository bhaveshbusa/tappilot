using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.Contracts.Events;
using TapPilot.RewardsService.Data;
using TapPilot.RewardsService.Domain;

namespace TapPilot.RewardsService.Consumers;

public sealed class TransactionCapturedConsumer(
    RewardsDbContext dbContext,
    IPublishEndpoint publishEndpoint,
    ILogger<TransactionCapturedConsumer> logger) : IConsumer<TransactionCaptured>
{
    private const decimal CashbackRate = 0.01m;

    public async Task Consume(ConsumeContext<TransactionCaptured> context)
    {
        var message = context.Message;

        var existingReward = await dbContext.Rewards
            .AsNoTracking()
            .SingleOrDefaultAsync(
                reward => reward.TransactionId == message.TransactionId,
                context.CancellationToken);

        if (existingReward is not null)
        {
            logger.LogInformation(
                "Reward already exists for transaction {TransactionId}. Skipping duplicate.",
                message.TransactionId);
            return;
        }

        var postedAt = DateTime.UtcNow;
        var rewardAmount = Math.Round(message.Amount * CashbackRate, 2, MidpointRounding.AwayFromZero);
        var reward = new Reward
        {
            Id = Guid.NewGuid(),
            TransactionId = message.TransactionId,
            ApplicationId = message.ApplicationId,
            CustomerId = message.CustomerId,
            Amount = rewardAmount,
            Currency = message.Currency,
            PostedAt = postedAt
        };

        dbContext.Rewards.Add(reward);

        try
        {
            await dbContext.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException)
        {
            logger.LogInformation(
                "Concurrent reward insert detected for transaction {TransactionId}. Skipping duplicate.",
                message.TransactionId);
            return;
        }

        await publishEndpoint.Publish(new RewardPosted
        {
            RewardId = reward.Id,
            TransactionId = reward.TransactionId,
            ApplicationId = reward.ApplicationId,
            CustomerId = reward.CustomerId,
            Amount = reward.Amount,
            Currency = reward.Currency,
            CorrelationId = message.CorrelationId,
            PostedAt = postedAt
        }, context.CancellationToken);
    }
}
