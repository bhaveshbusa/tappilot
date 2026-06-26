namespace TapPilot.Contracts.Events;

public sealed record ApplicationReferredForManualReview
{
    public Guid ApplicationId { get; init; }

    public Guid CorrelationId { get; init; }

    public string Reason { get; init; } = string.Empty;

    public DateTime DecidedAt { get; init; }
}
