namespace ItsmIncidentAnalytics.UI.Models;

public class IncidentAction
{
    public string ActionId { get; set; } = string.Empty;
    public string IncidentId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
}
