namespace TapPilot.Contracts;

public sealed class CreateApplicationResponse
{
    public Guid ApplicationId { get; set; }

    public string Status { get; set; } = string.Empty;
}
