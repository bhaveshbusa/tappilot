namespace TapPilot.CardService.Domain;

public sealed class Card
{
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid CustomerId { get; set; }

    public DateTime CreatedAt { get; set; }
}
