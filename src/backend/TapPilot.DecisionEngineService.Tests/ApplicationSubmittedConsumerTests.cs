using MassTransit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;
using TapPilot.DecisionEngineService.Consumers;
using TapPilot.DecisionEngineService.Data;

namespace TapPilot.DecisionEngineService.Tests;

public sealed class ApplicationSubmittedConsumerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DecisionDbContext _dbContext;
    private readonly Mock<IPublishEndpoint> _publishEndpoint = new();

    public ApplicationSubmittedConsumerTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<DecisionDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new DecisionDbContext(options);
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task Consume_DuplicateApplicationSubmitted_DoesNotCreateDuplicateDecision()
    {
        var message = new ApplicationSubmitted
        {
            ApplicationId = Guid.NewGuid(),
            CorrelationId = Guid.NewGuid(),
            CompanyName = "Acme Ltd",
            CompanyNumber = "12345678",
            MonthlyRevenue = 30000,
            RequestedCreditLimit = 5000,
            CompanyAgeMonths = 24,
            SubmittedAt = DateTime.UtcNow
        };

        var consumer = new ApplicationSubmittedConsumer(
            _dbContext,
            _publishEndpoint.Object,
            NullLogger<ApplicationSubmittedConsumer>.Instance);

        var context = Mock.Of<ConsumeContext<ApplicationSubmitted>>(ctx =>
            ctx.Message == message && ctx.CancellationToken == CancellationToken.None);

        await consumer.Consume(context);
        await consumer.Consume(context);

        var decisionCount = await _dbContext.Decisions.CountAsync();
        Assert.Equal(1, decisionCount);

        _publishEndpoint.Verify(
            endpoint => endpoint.Publish(
                It.IsAny<ApplicationApproved>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
