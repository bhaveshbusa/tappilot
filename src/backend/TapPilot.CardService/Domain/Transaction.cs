namespace TapPilot.CardService.Domain;

public sealed class Transaction
{
    public Guid Id { get; set; }

    public Guid CardId { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid CustomerId { get; set; }

    public string MerchantName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime CapturedAt { get; set; }
}
