using TapPilot.Contracts;

namespace TapPilot.ApplicationService.Domain;

public sealed class Application
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string CompanyNumber { get; set; } = string.Empty;

    public decimal MonthlyRevenue { get; set; }

    public decimal RequestedCreditLimit { get; set; }

    public int CompanyAgeMonths { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
