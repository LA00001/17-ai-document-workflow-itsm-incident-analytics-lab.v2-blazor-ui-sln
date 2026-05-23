-- Проверка качества заполнения ITSM-карточек.
SELECT
    incident_id,
    CASE
        WHEN root_cause_category IS NULL OR root_cause_category = '' THEN 'Не заполнена root cause'
        WHEN business_operation IS NULL OR business_operation = '' THEN 'Не указана бизнес-операция'
        WHEN owner_team IS NULL OR owner_team = '' THEN 'Не указана ответственная команда'
        WHEN status = 'Closed' AND (resolution_summary IS NULL OR resolution_summary = '') THEN 'Закрыт без описания решения'
        ELSE 'OK'
    END AS data_quality_finding
FROM itsm_incidents
WHERE
    root_cause_category IS NULL OR root_cause_category = ''
    OR business_operation IS NULL OR business_operation = ''
    OR owner_team IS NULL OR owner_team = ''
    OR (status = 'Closed' AND (resolution_summary IS NULL OR resolution_summary = ''));
