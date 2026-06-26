using System.ComponentModel.DataAnnotations;

namespace TapPilot.Contracts;

public sealed class SimulateTransactionRequest
{
    [Required]
    [MaxLength(200)]
    public string MerchantName { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = string.Empty;
}
