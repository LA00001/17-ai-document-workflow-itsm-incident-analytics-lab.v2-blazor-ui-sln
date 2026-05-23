namespace ItsmIncidentAnalytics.UI.Models;

public class IncidentRecord
{
    public string IncidentId { get; set; } = string.Empty;
    public DateTime OpenedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ItService { get; set; } = string.Empty;
    public string BusinessOperation { get; set; } = string.Empty;
    public string RootCauseCategory { get; set; } = string.Empty;
    public string ImpactLevel { get; set; } = string.Empty;
    public string OwnerTeam { get; set; } = string.Empty;
    public bool SlaBreached { get; set; }
    public bool CustomerImpact { get; set; }
    public string ResolutionSummary { get; set; } = string.Empty;
}
