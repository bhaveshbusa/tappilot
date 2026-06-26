using MassTransit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TapPilot.Contracts.Events;
using TapPilot.RewardsService.Consumers;
using TapPilot.RewardsService.Data;

namespace TapPilot.RewardsService.Tests;

public sealed class TransactionCapturedConsumerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly RewardsDbContext _dbContext;
    private readonly Mock<IPublishEndpoint> _publishEndpoint = new();

    public TransactionCapturedConsumerTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<RewardsDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new RewardsDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task Consume_TransactionCaptured_CreatesOnePercentReward()
    {
        var message = CreateTransactionMessage(amount: 100m);

        var consumer = CreateConsumer();
        var context = Mock.Of<ConsumeContext<TransactionCaptured>>(ctx =>
            ctx.Message == message && ctx.CancellationToken == CancellationToken.None);

        await consumer.Consume(context);

        var reward = await _dbContext.Rewards.SingleAsync();
        Assert.Equal(1.00m, reward.Amount);
        Assert.Equal(message.TransactionId, reward.TransactionId);
        Assert.Equal(message.Currency, reward.Currency);

        _publishEndpoint.Verify(
            endpoint => endpoint.Publish(
                It.Is<RewardPosted>(posted =>
                    posted.TransactionId == message.TransactionId &&
                    posted.Amount == 1.00m),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Consume_DuplicateTransactionCaptured_DoesNotCreateDuplicateReward()
    {
        var message = CreateTransactionMessage(amount: 100m);

        var consumer = CreateConsumer();
        var context = Mock.Of<ConsumeContext<TransactionCaptured>>(ctx =>
            ctx.Message == message && ctx.CancellationToken == CancellationToken.None);

        await consumer.Consume(context);
        await consumer.Consume(context);

        var rewardCount = await _dbContext.Rewards.CountAsync();
        Assert.Equal(1, rewardCount);

        _publishEndpoint.Verify(
            endpoint => endpoint.Publish(
                It.IsAny<RewardPosted>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private TransactionCapturedConsumer CreateConsumer() =>
        new(
            _dbContext,
            _publishEndpoint.Object,
            NullLogger<TransactionCapturedConsumer>.Instance);

    private static TransactionCaptured CreateTransactionMessage(decimal amount) =>
        new()
        {
            TransactionId = Guid.NewGuid(),
            CardId = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            MerchantName = "AWS",
            Amount = amount,
            Currency = "GBP",
            CorrelationId = Guid.NewGuid(),
            CapturedAt = DateTime.UtcNow
        };

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
