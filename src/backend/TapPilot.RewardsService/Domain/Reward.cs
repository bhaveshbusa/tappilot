namespace TapPilot.RewardsService.Domain;

public sealed class Reward
{
    public Guid Id { get; set; }

    public Guid TransactionId { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid CustomerId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime PostedAt { get; set; }
}
