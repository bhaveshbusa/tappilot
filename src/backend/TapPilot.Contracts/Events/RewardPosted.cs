namespace TapPilot.Contracts.Events;

public sealed record RewardPosted
{
    public Guid RewardId { get; init; }

    public Guid TransactionId { get; init; }

    public Guid ApplicationId { get; init; }

    public Guid CustomerId { get; init; }

    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public Guid CorrelationId { get; init; }

    public DateTime PostedAt { get; init; }
}
