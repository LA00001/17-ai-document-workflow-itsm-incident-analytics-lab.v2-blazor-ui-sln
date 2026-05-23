# Defect examples

## DEF-001: SLA compliance shows wrong percentage

- Module: KPI calculation.
- Severity: High.
- Actual: SLA compliance is calculated from resolved incidents only.
- Expected: SLA compliance must use total incidents in selected period.
- Test data: incidents.csv.

## DEF-002: Closed incident without resolution is not highlighted

- Module: ITSM data quality.
- Severity: Medium.
- Actual: closed incident with empty resolution_summary is not shown in findings.
- Expected: the incident must be highlighted as data quality risk.

## DEF-003: Overdue actions filter ignores risk level

- Module: Corrective action audit.
- Severity: Medium.
- Actual: all overdue actions are shown without priority sorting.
- Expected: high-risk overdue actions must be shown first.
