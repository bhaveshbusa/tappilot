namespace TapPilot.Contracts.Events;

public sealed record CardCreated
{
    public Guid CardId { get; init; }

    public Guid ApplicationId { get; init; }

    public Guid CustomerId { get; init; }

    public Guid CorrelationId { get; init; }

    public DateTime CreatedAt { get; init; }
}
