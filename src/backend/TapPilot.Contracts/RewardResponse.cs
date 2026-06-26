namespace TapPilot.Contracts;

public sealed class RewardResponse
{
    public Guid Id { get; set; }

    public Guid TransactionId { get; set; }

    public Guid CustomerId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime PostedAt { get; set; }
}
