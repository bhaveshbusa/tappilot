using TapPilot.Contracts;
using TapPilot.DecisionEngineService.Rules;

namespace TapPilot.DecisionEngineService.Tests;

public sealed class UnderwritingRulesTests
{
    [Fact]
    public void Evaluate_ApproveRule_ReturnsApproved()
    {
        var outcome = UnderwritingRules.Evaluate(
            monthlyRevenue: 30000,
            requestedCreditLimit: 5000,
            companyAgeMonths: 24,
            out var reason);

        Assert.Equal(ApplicationStatus.Approved, outcome);
        Assert.Contains("auto-approval", reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Evaluate_RejectRule_LowRevenue_ReturnsRejected()
    {
        var outcome = UnderwritingRules.Evaluate(
            monthlyRevenue: 4000,
            requestedCreditLimit: 1000,
            companyAgeMonths: 24,
            out var reason);

        Assert.Equal(ApplicationStatus.Rejected, outcome);
        Assert.Contains("revenue", reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Evaluate_RejectRule_YoungCompany_ReturnsRejected()
    {
        var outcome = UnderwritingRules.Evaluate(
            monthlyRevenue: 15000,
            requestedCreditLimit: 2000,
            companyAgeMonths: 3,
            out var reason);

        Assert.Equal(ApplicationStatus.Rejected, outcome);
        Assert.Contains("age", reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Evaluate_ManualReviewRule_ReturnsManualReview()
    {
        var outcome = UnderwritingRules.Evaluate(
            monthlyRevenue: 10000,
            requestedCreditLimit: 2000,
            companyAgeMonths: 12,
            out var reason);

        Assert.Equal(ApplicationStatus.ManualReview, outcome);
        Assert.Contains("manual review", reason, StringComparison.OrdinalIgnoreCase);
    }
}
