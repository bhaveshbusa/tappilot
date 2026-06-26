namespace TapPilot.Contracts;

public sealed class ApplicationResponse
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string CompanyNumber { get; set; } = string.Empty;

    public decimal MonthlyRevenue { get; set; }

    public decimal RequestedCreditLimit { get; set; }

    public int CompanyAgeMonths { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
