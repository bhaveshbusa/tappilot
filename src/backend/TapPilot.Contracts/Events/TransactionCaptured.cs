namespace TapPilot.Contracts.Events;

public sealed record TransactionCaptured
{
    public Guid TransactionId { get; init; }

    public Guid CardId { get; init; }

    public Guid ApplicationId { get; init; }

    public Guid CustomerId { get; init; }

    public string MerchantName { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public Guid CorrelationId { get; init; }

    public DateTime CapturedAt { get; init; }
}
