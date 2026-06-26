using TapPilot.Contracts;

namespace TapPilot.DecisionEngineService.Domain;

public sealed class Decision
{
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid CorrelationId { get; set; }

    public ApplicationStatus Outcome { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
