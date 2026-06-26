namespace TapPilot.Contracts;

public sealed class SimulateTransactionResponse
{
    public Guid TransactionId { get; set; }

    public Guid CardId { get; set; }

    public string MerchantName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime CapturedAt { get; set; }
}
