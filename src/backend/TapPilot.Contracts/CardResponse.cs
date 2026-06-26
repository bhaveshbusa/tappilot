namespace TapPilot.Contracts;

public sealed class CardResponse
{
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid CustomerId { get; set; }

    public DateTime CreatedAt { get; set; }
}
