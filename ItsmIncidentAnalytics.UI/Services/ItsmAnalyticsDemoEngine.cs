using ItsmIncidentAnalytics.UI.Models;

namespace ItsmIncidentAnalytics.UI.Services;

public class ItsmAnalyticsDemoEngine
{
    public ItsmAnalyticsResult Run(string scenario)
    {
        var incidents = BuildIncidents();
        var actions = BuildActions();

        var resolvedIncidents = incidents
            .Where(x => x.ResolvedAt.HasValue)
            .ToList();

        var total = incidents.Count;
        var slaBreached = incidents.Count(x => x.SlaBreached);

        var serviceKpis = incidents
            .GroupBy(x => x.ItService)
            .Select(g => new ServiceKpi
            {
                ServiceName = g.Key,
                Incidents = g.Count(),
                SlaBreaches = g.Count(x => x.SlaBreached),
                CustomerImpact = g.Count(x => x.CustomerImpact),
                AverageMttrHours = Math.Round(g.Where(x => x.ResolvedAt.HasValue)
                    .Select(x => (x.ResolvedAt!.Value - x.OpenedAt).TotalHours)
                    .DefaultIfEmpty(0)
                    .Average(), 1)
            })
            .OrderByDescending(x => x.SlaBreaches)
            .ThenByDescending(x => x.CustomerImpact)
            .ToList();

        var repeatedGroups = incidents
            .GroupBy(x => new { x.ItService, x.RootCauseCategory })
            .Count(g => g.Count() > 1 && !string.IsNullOrWhiteSpace(g.Key.RootCauseCategory));

        return new ItsmAnalyticsResult
        {
            TotalIncidents = total,
            CriticalAndHighIncidents = incidents.Count(x => x.Severity is "Critical" or "High"),
            OpenIncidents = incidents.Count(x => x.Status != "Closed"),
            ClosedIncidents = incidents.Count(x => x.Status == "Closed"),
            SlaBreachedIncidents = slaBreached,
            CustomerImpactIncidents = incidents.Count(x => x.CustomerImpact),
            RepeatedIncidentGroups = repeatedGroups,
            AverageMttrHours = Math.Round(resolvedIncidents
                .Select(x => (x.ResolvedAt!.Value - x.OpenedAt).TotalHours)
                .DefaultIfEmpty(0)
                .Average(), 1),
            SlaCompliancePercent = Math.Round((double)(total - slaBreached) / total * 100, 1),
            ServiceKpis = serviceKpis,
            RootCauseKpis = BuildRootCauseKpis(incidents),
            DataQualityFindings = BuildDataQualityFindings(incidents),
            ActionAuditFindings = BuildActionAuditFindings(actions),
            Recommendations = BuildRecommendations(serviceKpis, scenario),
            MajorIncidentTimeline = BuildMajorIncidentTimeline()
        };
    }

    private static List<RootCauseKpi> BuildRootCauseKpis(List<IncidentRecord> incidents)
    {
        return incidents
            .GroupBy(x => string.IsNullOrWhiteSpace(x.RootCauseCategory) ? "Не заполнено" : x.RootCauseCategory)
            .Select(g => new RootCauseKpi
            {
                RootCause = g.Key,
                Incidents = g.Count(),
                SlaBreaches = g.Count(x => x.SlaBreached),
                Trend = g.Count(x => x.SlaBreached) >= 2 ? "Требует управленческого внимания" : "Контролируемый уровень"
            })
            .OrderByDescending(x => x.Incidents)
            .ToList();
    }

    private static List<DataQualityFinding> BuildDataQualityFindings(List<IncidentRecord> incidents)
    {
        var findings = new List<DataQualityFinding>();

        foreach (var incident in incidents)
        {
            if (string.IsNullOrWhiteSpace(incident.RootCauseCategory))
            {
                findings.Add(new DataQualityFinding
                {
                    IncidentId = incident.IncidentId,
                    Finding = "Не заполнена категория root cause",
                    Risk = "Сложно формировать RCA-тренды и problem backlog"
                });
            }

            if (string.IsNullOrWhiteSpace(incident.BusinessOperation))
            {
                findings.Add(new DataQualityFinding
                {
                    IncidentId = incident.IncidentId,
                    Finding = "Не указана бизнес-операция",
                    Risk = "Нельзя корректно оценить влияние на клиентский сервис"
                });
            }

            if (string.IsNullOrWhiteSpace(incident.OwnerTeam))
            {
                findings.Add(new DataQualityFinding
                {
                    IncidentId = incident.IncidentId,
                    Finding = "Не указана ответственная команда",
                    Risk = "Повышается риск просрочки мероприятий и повторения инцидента"
                });
            }

            if (incident.Status == "Closed" && string.IsNullOrWhiteSpace(incident.ResolutionSummary))
            {
                findings.Add(new DataQualityFinding
                {
                    IncidentId = incident.IncidentId,
                    Finding = "Инцидент закрыт без описания решения",
                    Risk = "Низкое качество базы знаний и пост-инцидентного анализа"
                });
            }
        }

        return findings;
    }

    private static List<ActionAuditFinding> BuildActionAuditFindings(List<IncidentAction> actions)
    {
        var today = new DateTime(2026, 5, 23);

        return actions
            .Where(x => x.Status != "Completed" && x.DueDate < today)
            .Select(x => new ActionAuditFinding
            {
                ActionId = x.ActionId,
                IncidentId = x.IncidentId,
                Finding = $"Мероприятие просрочено, срок: {x.DueDate:dd.MM.yyyy}",
                Owner = x.Owner,
                RiskLevel = x.RiskLevel
            })
            .OrderByDescending(x => x.RiskLevel)
            .ToList();
    }

    private static List<ManagementRecommendation> BuildRecommendations(List<ServiceKpi> serviceKpis, string scenario)
    {
        var topService = serviceKpis.FirstOrDefault()?.ServiceName ?? "ключевой сервис";

        return new List<ManagementRecommendation>
        {
            new()
            {
                Area = "Incident Management",
                Recommendation = $"Сфокусировать еженедельный разбор на сервисе {topService}: проверить повторяемость причин, качество фиксации RCA и полноту мероприятий.",
                ExpectedEffect = "Снижение повторных инцидентов и SLA breach по наиболее проблемному сервису"
            },
            new()
            {
                Area = "ITSM Data Quality",
                Recommendation = "Ввести обязательные поля: affected service, business operation, owner team, impact, root cause, resolution summary.",
                ExpectedEffect = "Повышение качества управленческой отчётности и готовности к аудитам"
            },
            new()
            {
                Area = "Problem Management",
                Recommendation = "Формировать problem backlog по группам повторяющихся инцидентов: сервис + root cause + бизнес-операция.",
                ExpectedEffect = "Переход от реактивного устранения к системному снижению причин инцидентов"
            },
            new()
            {
                Area = "Automation",
                Recommendation = "Автоматизировать отчёты по SLA, MTTR, просроченным мероприятиям и качеству заполнения ITSM-карточек.",
                ExpectedEffect = "Меньше ручной отчётности, быстрее подготовка материалов для руководства и проверяющих"
            }
        };
    }

    private static List<TimelineItem> BuildMajorIncidentTimeline()
    {
        return new List<TimelineItem>
        {
            new() { Time = "09:12", Event = "Зафиксирован рост ошибок", Comment = "Мониторинг выявил деградацию API платежного сервиса" },
            new() { Time = "09:18", Event = "Создан major incident", Comment = "Назначен incident manager, определены affected services" },
            new() { Time = "09:31", Event = "Подтверждено влияние на клиентов", Comment = "Часть операций недоступна в мобильном канале" },
            new() { Time = "10:05", Event = "Применён workaround", Comment = "Трафик переключён на резервный маршрут интеграции" },
            new() { Time = "11:20", Event = "Сервис восстановлен", Comment = "Ошибки вернулись к нормальному уровню, начат post-incident review" },
            new() { Time = "16:30", Event = "Сформирован RCA draft", Comment = "Предварительная причина: ошибка конфигурации после изменения" }
        };
    }

    private static List<IncidentRecord> BuildIncidents()
    {
        return new List<IncidentRecord>
        {
            new() { IncidentId = "INC-2026-001", OpenedAt = new DateTime(2026, 5, 5, 9, 12, 0), ResolvedAt = new DateTime(2026, 5, 5, 11, 20, 0), Severity = "Critical", Status = "Closed", ItService = "Payments API", BusinessOperation = "Платежи и переводы", RootCauseCategory = "Change/Deployment", ImpactLevel = "High", OwnerTeam = "Integration Platform", SlaBreached = true, CustomerImpact = true, ResolutionSummary = "Переключение на резервный маршрут и откат конфигурации" },
            new() { IncidentId = "INC-2026-002", OpenedAt = new DateTime(2026, 5, 6, 13, 5, 0), ResolvedAt = new DateTime(2026, 5, 6, 14, 40, 0), Severity = "High", Status = "Closed", ItService = "Mobile Banking", BusinessOperation = "Авторизация клиента", RootCauseCategory = "Application", ImpactLevel = "Medium", OwnerTeam = "Mobile Backend", SlaBreached = false, CustomerImpact = true, ResolutionSummary = "Перезапуск деградировавших экземпляров сервиса" },
            new() { IncidentId = "INC-2026-003", OpenedAt = new DateTime(2026, 5, 7, 15, 30, 0), ResolvedAt = new DateTime(2026, 5, 7, 20, 10, 0), Severity = "High", Status = "Closed", ItService = "CRM Integration", BusinessOperation = "Обработка обращений", RootCauseCategory = "Integration", ImpactLevel = "Medium", OwnerTeam = "CRM Integration", SlaBreached = true, CustomerImpact = false, ResolutionSummary = "Исправлены таймауты интеграционного контура" },
            new() { IncidentId = "INC-2026-004", OpenedAt = new DateTime(2026, 5, 8, 10, 0, 0), ResolvedAt = null, Severity = "Medium", Status = "In Progress", ItService = "Reporting DWH", BusinessOperation = "Управленческая отчётность", RootCauseCategory = "Database", ImpactLevel = "Low", OwnerTeam = "DWH", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "" },
            new() { IncidentId = "INC-2026-005", OpenedAt = new DateTime(2026, 5, 9, 8, 22, 0), ResolvedAt = new DateTime(2026, 5, 9, 9, 10, 0), Severity = "Medium", Status = "Closed", ItService = "Payments API", BusinessOperation = "Платежи и переводы", RootCauseCategory = "Infrastructure", ImpactLevel = "Medium", OwnerTeam = "Platform Ops", SlaBreached = false, CustomerImpact = true, ResolutionSummary = "Увеличен лимит ресурсов и перезапущены pods" },
            new() { IncidentId = "INC-2026-006", OpenedAt = new DateTime(2026, 5, 10, 17, 45, 0), ResolvedAt = new DateTime(2026, 5, 10, 23, 5, 0), Severity = "High", Status = "Closed", ItService = "Card Processing", BusinessOperation = "Карточные операции", RootCauseCategory = "Database", ImpactLevel = "High", OwnerTeam = "DBA", SlaBreached = true, CustomerImpact = true, ResolutionSummary = "Оптимизирован тяжёлый запрос, перестроен индекс" },
            new() { IncidentId = "INC-2026-007", OpenedAt = new DateTime(2026, 5, 11, 11, 14, 0), ResolvedAt = new DateTime(2026, 5, 11, 12, 0, 0), Severity = "Low", Status = "Closed", ItService = "Service Desk Portal", BusinessOperation = "Внутренние заявки", RootCauseCategory = "Application", ImpactLevel = "Low", OwnerTeam = "ITSM Tools", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "Исправлена ошибка отображения формы" },
            new() { IncidentId = "INC-2026-008", OpenedAt = new DateTime(2026, 5, 12, 19, 30, 0), ResolvedAt = new DateTime(2026, 5, 13, 4, 15, 0), Severity = "Critical", Status = "Closed", ItService = "Mobile Banking", BusinessOperation = "Платежи и переводы", RootCauseCategory = "Integration", ImpactLevel = "High", OwnerTeam = "Integration Platform", SlaBreached = true, CustomerImpact = true, ResolutionSummary = "Восстановлена очередь сообщений и увеличен consumer pool" },
            new() { IncidentId = "INC-2026-009", OpenedAt = new DateTime(2026, 5, 13, 12, 0, 0), ResolvedAt = new DateTime(2026, 5, 13, 13, 5, 0), Severity = "Medium", Status = "Closed", ItService = "Anti-Fraud Service", BusinessOperation = "Проверка операций", RootCauseCategory = "Application", ImpactLevel = "Medium", OwnerTeam = "Anti-Fraud", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "Исправлена конфигурация rules cache" },
            new() { IncidentId = "INC-2026-010", OpenedAt = new DateTime(2026, 5, 14, 9, 5, 0), ResolvedAt = null, Severity = "Medium", Status = "Open", ItService = "CRM Integration", BusinessOperation = "", RootCauseCategory = "", ImpactLevel = "Medium", OwnerTeam = "", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "" },
            new() { IncidentId = "INC-2026-011", OpenedAt = new DateTime(2026, 5, 15, 7, 50, 0), ResolvedAt = new DateTime(2026, 5, 15, 9, 45, 0), Severity = "High", Status = "Closed", ItService = "Payments API", BusinessOperation = "Платежи и переводы", RootCauseCategory = "Change/Deployment", ImpactLevel = "High", OwnerTeam = "Integration Platform", SlaBreached = false, CustomerImpact = true, ResolutionSummary = "Откат релиза и повторная проверка smoke tests" },
            new() { IncidentId = "INC-2026-012", OpenedAt = new DateTime(2026, 5, 16, 20, 10, 0), ResolvedAt = new DateTime(2026, 5, 17, 1, 30, 0), Severity = "High", Status = "Closed", ItService = "Reporting DWH", BusinessOperation = "Регуляторная отчётность", RootCauseCategory = "Database", ImpactLevel = "Medium", OwnerTeam = "DWH", SlaBreached = true, CustomerImpact = false, ResolutionSummary = "Восстановлен ETL job и исправлен data quality rule" },
            new() { IncidentId = "INC-2026-013", OpenedAt = new DateTime(2026, 5, 17, 10, 20, 0), ResolvedAt = new DateTime(2026, 5, 17, 11, 0, 0), Severity = "Low", Status = "Closed", ItService = "Service Desk Portal", BusinessOperation = "Внутренние заявки", RootCauseCategory = "Human/Process", ImpactLevel = "Low", OwnerTeam = "ITSM Tools", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "Обновлена инструкция для операторов" },
            new() { IncidentId = "INC-2026-014", OpenedAt = new DateTime(2026, 5, 18, 16, 10, 0), ResolvedAt = new DateTime(2026, 5, 18, 18, 50, 0), Severity = "Medium", Status = "Closed", ItService = "Anti-Fraud Service", BusinessOperation = "Проверка операций", RootCauseCategory = "Infrastructure", ImpactLevel = "Medium", OwnerTeam = "Platform Ops", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "Перенастроены лимиты CPU" },
            new() { IncidentId = "INC-2026-015", OpenedAt = new DateTime(2026, 5, 19, 6, 40, 0), ResolvedAt = new DateTime(2026, 5, 19, 8, 35, 0), Severity = "High", Status = "Closed", ItService = "Card Processing", BusinessOperation = "Карточные операции", RootCauseCategory = "Integration", ImpactLevel = "High", OwnerTeam = "Processing Integration", SlaBreached = false, CustomerImpact = true, ResolutionSummary = "Восстановлена связь с внешним шлюзом" },
            new() { IncidentId = "INC-2026-016", OpenedAt = new DateTime(2026, 5, 20, 12, 18, 0), ResolvedAt = null, Severity = "Medium", Status = "In Progress", ItService = "Mobile Banking", BusinessOperation = "Авторизация клиента", RootCauseCategory = "Application", ImpactLevel = "Medium", OwnerTeam = "Mobile Backend", SlaBreached = false, CustomerImpact = false, ResolutionSummary = "" }
        };
    }

    private static List<IncidentAction> BuildActions()
    {
        return new List<IncidentAction>
        {
            new() { ActionId = "ACT-001", IncidentId = "INC-2026-001", Description = "Добавить change conflict check перед релизом", Owner = "Release Management", DueDate = new DateTime(2026, 5, 15), CompletedAt = null, Status = "In Progress", RiskLevel = "High" },
            new() { ActionId = "ACT-002", IncidentId = "INC-2026-001", Description = "Обновить runbook переключения интеграционного маршрута", Owner = "Integration Platform", DueDate = new DateTime(2026, 5, 12), CompletedAt = new DateTime(2026, 5, 11), Status = "Completed", RiskLevel = "Medium" },
            new() { ActionId = "ACT-003", IncidentId = "INC-2026-006", Description = "Проверить индексы и добавить мониторинг долгих запросов", Owner = "DBA", DueDate = new DateTime(2026, 5, 18), CompletedAt = null, Status = "Open", RiskLevel = "High" },
            new() { ActionId = "ACT-004", IncidentId = "INC-2026-008", Description = "Добавить alert на рост lag очереди сообщений", Owner = "Monitoring Team", DueDate = new DateTime(2026, 5, 20), CompletedAt = null, Status = "Open", RiskLevel = "High" },
            new() { ActionId = "ACT-005", IncidentId = "INC-2026-012", Description = "Ввести контроль качества ETL-данных перед публикацией отчёта", Owner = "DWH", DueDate = new DateTime(2026, 5, 28), CompletedAt = null, Status = "Planned", RiskLevel = "Medium" }
        };
    }
}
