using TapPilot.Contracts;

namespace TapPilot.DecisionEngineService.Rules;

public static class UnderwritingRules
{
    public static ApplicationStatus Evaluate(
        decimal monthlyRevenue,
        decimal requestedCreditLimit,
        int companyAgeMonths,
        out string reason)
    {
        if (monthlyRevenue < 5000 || companyAgeMonths < 6)
        {
            reason = monthlyRevenue < 5000
                ? "Monthly revenue is below the minimum threshold of 5000."
                : "Company age is below the minimum threshold of 6 months.";
            return ApplicationStatus.Rejected;
        }

        var maxCreditLimit = monthlyRevenue * 0.25m;
        if (monthlyRevenue >= 20000
            && requestedCreditLimit <= maxCreditLimit
            && companyAgeMonths >= 18)
        {
            reason = "Application meets auto-approval criteria.";
            return ApplicationStatus.Approved;
        }

        reason = "Application requires manual review.";
        return ApplicationStatus.ManualReview;
    }
}
