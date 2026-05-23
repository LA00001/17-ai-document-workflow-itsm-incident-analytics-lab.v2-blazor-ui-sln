# Test cases

## TC-001: SLA KPI calculation

- Given: incident list with sla_breached true/false.
- When: user runs analytics scenario.
- Then: dashboard shows total SLA breached count and SLA compliance percent.

## TC-002: MTTR calculation

- Given: resolved incidents with opened_at and resolved_at.
- When: user runs analytics scenario.
- Then: average MTTR is calculated only for resolved incidents.

## TC-003: ITSM data quality findings

- Given: incident with empty root cause and owner team.
- When: user runs analytics scenario.
- Then: UI shows data quality finding for the incident.

## TC-004: Action audit

- Given: corrective action with due_date in the past and status not Completed.
- When: user runs analytics scenario.
- Then: action appears in overdue actions audit.

## TC-005: Management recommendations

- Given: service with high SLA breach/customer impact.
- When: user runs analytics scenario.
- Then: recommendations include management focus on problematic service.
