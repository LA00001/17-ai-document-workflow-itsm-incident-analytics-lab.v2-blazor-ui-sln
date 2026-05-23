-- 1. KPI по инцидентам: SLA, MTTR, customer impact.
SELECT
    COUNT(*) AS total_incidents,
    COUNT(*) FILTER (WHERE severity IN ('Critical', 'High')) AS critical_high_incidents,
    COUNT(*) FILTER (WHERE sla_breached) AS sla_breached_incidents,
    ROUND(100.0 * COUNT(*) FILTER (WHERE NOT sla_breached) / NULLIF(COUNT(*), 0), 2) AS sla_compliance_percent,
    ROUND(AVG(EXTRACT(EPOCH FROM (resolved_at - opened_at)) / 3600) FILTER (WHERE resolved_at IS NOT NULL), 2) AS avg_mttr_hours,
    COUNT(*) FILTER (WHERE customer_impact) AS customer_impact_incidents
FROM itsm_incidents;

-- 2. Топ IT-услуг по количеству инцидентов и нарушений SLA.
SELECT
    it_service,
    COUNT(*) AS incidents,
    COUNT(*) FILTER (WHERE sla_breached) AS sla_breaches,
    COUNT(*) FILTER (WHERE customer_impact) AS customer_impact,
    ROUND(AVG(EXTRACT(EPOCH FROM (resolved_at - opened_at)) / 3600) FILTER (WHERE resolved_at IS NOT NULL), 2) AS avg_mttr_hours
FROM itsm_incidents
GROUP BY it_service
ORDER BY sla_breaches DESC, customer_impact DESC, incidents DESC;

-- 3. Повторяющиеся инциденты: сервис + root cause.
SELECT
    it_service,
    root_cause_category,
    COUNT(*) AS incidents,
    COUNT(*) FILTER (WHERE sla_breached) AS sla_breaches
FROM itsm_incidents
WHERE root_cause_category IS NOT NULL
GROUP BY it_service, root_cause_category
HAVING COUNT(*) > 1
ORDER BY incidents DESC;
