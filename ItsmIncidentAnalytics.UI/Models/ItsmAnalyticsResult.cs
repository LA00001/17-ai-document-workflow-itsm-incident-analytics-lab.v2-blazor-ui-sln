namespace ItsmIncidentAnalytics.UI.Models;

public class ItsmAnalyticsResult
{
    public int TotalIncidents { get; set; }
    public int CriticalAndHighIncidents { get; set; }
    public int OpenIncidents { get; set; }
    public int ClosedIncidents { get; set; }
    public int SlaBreachedIncidents { get; set; }
    public int CustomerImpactIncidents { get; set; }
    public int RepeatedIncidentGroups { get; set; }
    public double AverageMttrHours { get; set; }
    public double SlaCompliancePercent { get; set; }

    public List<ServiceKpi> ServiceKpis { get; set; } = new();
    public List<RootCauseKpi> RootCauseKpis { get; set; } = new();
    public List<DataQualityFinding> DataQualityFindings { get; set; } = new();
    public List<ActionAuditFinding> ActionAuditFindings { get; set; } = new();
    public List<ManagementRecommendation> Recommendations { get; set; } = new();
    public List<TimelineItem> MajorIncidentTimeline { get; set; } = new();
}

public class ServiceKpi
{
    public string ServiceName { get; set; } = string.Empty;
    public int Incidents { get; set; }
    public int SlaBreaches { get; set; }
    public int CustomerImpact { get; set; }
    public double AverageMttrHours { get; set; }
}

public class RootCauseKpi
{
    public string RootCause { get; set; } = string.Empty;
    public int Incidents { get; set; }
    public int SlaBreaches { get; set; }
    public string Trend { get; set; } = string.Empty;
}

public class DataQualityFinding
{
    public string IncidentId { get; set; } = string.Empty;
    public string Finding { get; set; } = string.Empty;
    public string Risk { get; set; } = string.Empty;
}

public class ActionAuditFinding
{
    public string ActionId { get; set; } = string.Empty;
    public string IncidentId { get; set; } = string.Empty;
    public string Finding { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
}

public class ManagementRecommendation
{
    public string Area { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public string ExpectedEffect { get; set; } = string.Empty;
}

public class TimelineItem
{
    public string Time { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
}
