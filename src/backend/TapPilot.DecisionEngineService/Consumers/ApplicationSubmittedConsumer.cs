using MassTransit;
using Microsoft.EntityFrameworkCore;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;
using TapPilot.DecisionEngineService.Data;
using TapPilot.DecisionEngineService.Domain;
using TapPilot.DecisionEngineService.Rules;

namespace TapPilot.DecisionEngineService.Consumers;

public sealed class ApplicationSubmittedConsumer(
    DecisionDbContext dbContext,
    IPublishEndpoint publishEndpoint,
    ILogger<ApplicationSubmittedConsumer> logger) : IConsumer<ApplicationSubmitted>
{
    public async Task Consume(ConsumeContext<ApplicationSubmitted> context)
    {
        var message = context.Message;

        var existingDecision = await dbContext.Decisions
            .AsNoTracking()
            .SingleOrDefaultAsync(
                decision => decision.ApplicationId == message.ApplicationId,
                context.CancellationToken);

        if (existingDecision is not null)
        {
            logger.LogInformation(
                "Decision already exists for application {ApplicationId}. Skipping duplicate.",
                message.ApplicationId);
            return;
        }

        var outcome = UnderwritingRules.Evaluate(
            message.MonthlyRevenue,
            message.RequestedCreditLimit,
            message.CompanyAgeMonths,
            out var reason);

        var decidedAt = DateTime.UtcNow;
        var decision = new Decision
        {
            Id = Guid.NewGuid(),
            ApplicationId = message.ApplicationId,
            CorrelationId = message.CorrelationId,
            Outcome = outcome,
            Reason = reason,
            CreatedAt = decidedAt
        };

        dbContext.Decisions.Add(decision);

        try
        {
            await dbContext.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException)
        {
            logger.LogInformation(
                "Concurrent decision insert detected for application {ApplicationId}. Skipping duplicate.",
                message.ApplicationId);
            return;
        }

        switch (outcome)
        {
            case ApplicationStatus.Approved:
                await publishEndpoint.Publish(new ApplicationApproved
                {
                    ApplicationId = message.ApplicationId,
                    CorrelationId = message.CorrelationId,
                    Reason = reason,
                    DecidedAt = decidedAt
                }, context.CancellationToken);
                break;

            case ApplicationStatus.Rejected:
                await publishEndpoint.Publish(new ApplicationRejected
                {
                    ApplicationId = message.ApplicationId,
                    CorrelationId = message.CorrelationId,
                    Reason = reason,
                    DecidedAt = decidedAt
                }, context.CancellationToken);
                break;

            case ApplicationStatus.ManualReview:
                await publishEndpoint.Publish(new ApplicationReferredForManualReview
                {
                    ApplicationId = message.ApplicationId,
                    CorrelationId = message.CorrelationId,
                    Reason = reason,
                    DecidedAt = decidedAt
                }, context.CancellationToken);
                break;
        }
    }
}
