using MassTransit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TapPilot.CardService.Consumers;
using TapPilot.CardService.Data;
using TapPilot.Contracts.Events;

namespace TapPilot.CardService.Tests;

public sealed class ApplicationApprovedConsumerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly CardDbContext _dbContext;
    private readonly Mock<IPublishEndpoint> _publishEndpoint = new();

    public ApplicationApprovedConsumerTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<CardDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new CardDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task Consume_ApplicationApproved_CreatesCard()
    {
        var message = CreateApprovedMessage();

        var consumer = CreateConsumer();
        var context = Mock.Of<ConsumeContext<ApplicationApproved>>(ctx =>
            ctx.Message == message && ctx.CancellationToken == CancellationToken.None);

        await consumer.Consume(context);

        var card = await _dbContext.Cards.SingleAsync();
        Assert.Equal(message.ApplicationId, card.ApplicationId);
        Assert.Equal(message.ApplicationId, card.CustomerId);

        _publishEndpoint.Verify(
            endpoint => endpoint.Publish(
                It.Is<CardCreated>(created =>
                    created.ApplicationId == message.ApplicationId &&
                    created.CustomerId == message.ApplicationId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Consume_DuplicateApplicationApproved_DoesNotCreateDuplicateCard()
    {
        var message = CreateApprovedMessage();

        var consumer = CreateConsumer();
        var context = Mock.Of<ConsumeContext<ApplicationApproved>>(ctx =>
            ctx.Message == message && ctx.CancellationToken == CancellationToken.None);

        await consumer.Consume(context);
        await consumer.Consume(context);

        var cardCount = await _dbContext.Cards.CountAsync();
        Assert.Equal(1, cardCount);

        _publishEndpoint.Verify(
            endpoint => endpoint.Publish(
                It.IsAny<CardCreated>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private ApplicationApprovedConsumer CreateConsumer() =>
        new(
            _dbContext,
            _publishEndpoint.Object,
            NullLogger<ApplicationApprovedConsumer>.Instance);

    private static ApplicationApproved CreateApprovedMessage() =>
        new()
        {
            ApplicationId = Guid.NewGuid(),
            CorrelationId = Guid.NewGuid(),
            Reason = "Approved",
            DecidedAt = DateTime.UtcNow
        };

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
