-- Управленческий отчёт: проблемные зоны, где нужны действия.
WITH service_summary AS (
    SELECT
        it_service,
        COUNT(*) AS incidents,
        COUNT(*) FILTER (WHERE sla_breached) AS sla_breaches,
        COUNT(*) FILTER (WHERE customer_impact) AS customer_impact
    FROM itsm_incidents
    GROUP BY it_service
),
overdue_actions AS (
    SELECT
        i.it_service,
        COUNT(*) AS overdue_actions
    FROM incident_actions a
    JOIN itsm_incidents i ON i.incident_id = a.incident_id
    WHERE a.status <> 'Completed' AND a.due_date < CURRENT_DATE
    GROUP BY i.it_service
)
SELECT
    s.it_service,
    s.incidents,
    s.sla_breaches,
    s.customer_impact,
    COALESCE(o.overdue_actions, 0) AS overdue_actions,
    CASE
        WHEN s.sla_breaches > 0 AND COALESCE(o.overdue_actions, 0) > 0 THEN 'Высокий управленческий приоритет'
        WHEN s.sla_breaches > 0 THEN 'Контроль SLA'
        WHEN COALESCE(o.overdue_actions, 0) > 0 THEN 'Контроль мероприятий'
        ELSE 'Наблюдение'
    END AS management_status
FROM service_summary s
LEFT JOIN overdue_actions o ON o.it_service = s.it_service
ORDER BY s.sla_breaches DESC, overdue_actions DESC, s.incidents DESC;
