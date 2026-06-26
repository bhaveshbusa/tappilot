namespace TapPilot.Contracts.Events;

public sealed record ApplicationSubmitted
{
    public Guid ApplicationId { get; init; }

    public Guid CorrelationId { get; init; }

    public string CompanyName { get; init; } = string.Empty;

    public string CompanyNumber { get; init; } = string.Empty;

    public decimal MonthlyRevenue { get; init; }

    public decimal RequestedCreditLimit { get; init; }

    public int CompanyAgeMonths { get; init; }

    public DateTime SubmittedAt { get; init; }
}
