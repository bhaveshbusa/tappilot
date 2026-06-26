using System.ComponentModel.DataAnnotations;

namespace TapPilot.Contracts;

public sealed class CreateApplicationRequest
{
    [Required]
    [MaxLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string CompanyNumber { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal MonthlyRevenue { get; set; }

    [Range(0, double.MaxValue)]
    public decimal RequestedCreditLimit { get; set; }

    [Range(0, int.MaxValue)]
    public int CompanyAgeMonths { get; set; }
}
