INSERT INTO itsm_incidents
(incident_id, opened_at, resolved_at, severity, status, it_service, business_operation, root_cause_category, impact_level, owner_team, sla_breached, customer_impact, resolution_summary)
VALUES
('INC-2026-001', '2026-05-05 09:12', '2026-05-05 11:20', 'Critical', 'Closed', 'Payments API', 'Платежи и переводы', 'Change/Deployment', 'High', 'Integration Platform', true, true, 'Переключение на резервный маршрут и откат конфигурации'),
('INC-2026-002', '2026-05-06 13:05', '2026-05-06 14:40', 'High', 'Closed', 'Mobile Banking', 'Авторизация клиента', 'Application', 'Medium', 'Mobile Backend', false, true, 'Перезапуск деградировавших экземпляров сервиса'),
('INC-2026-003', '2026-05-07 15:30', '2026-05-07 20:10', 'High', 'Closed', 'CRM Integration', 'Обработка обращений', 'Integration', 'Medium', 'CRM Integration', true, false, 'Исправлены таймауты интеграционного контура'),
('INC-2026-004', '2026-05-08 10:00', NULL, 'Medium', 'In Progress', 'Reporting DWH', 'Управленческая отчётность', 'Database', 'Low', 'DWH', false, false, NULL),
('INC-2026-005', '2026-05-09 08:22', '2026-05-09 09:10', 'Medium', 'Closed', 'Payments API', 'Платежи и переводы', 'Infrastructure', 'Medium', 'Platform Ops', false, true, 'Увеличен лимит ресурсов и перезапущены pods'),
('INC-2026-006', '2026-05-10 17:45', '2026-05-10 23:05', 'High', 'Closed', 'Card Processing', 'Карточные операции', 'Database', 'High', 'DBA', true, true, 'Оптимизирован тяжёлый запрос, перестроен индекс'),
('INC-2026-010', '2026-05-14 09:05', NULL, 'Medium', 'Open', 'CRM Integration', NULL, NULL, 'Medium', NULL, false, false, NULL);

INSERT INTO incident_actions
(action_id, incident_id, description, owner, due_date, completed_at, status, risk_level)
VALUES
('ACT-001', 'INC-2026-001', 'Добавить change conflict check перед релизом', 'Release Management', '2026-05-15', NULL, 'In Progress', 'High'),
('ACT-002', 'INC-2026-001', 'Обновить runbook переключения интеграционного маршрута', 'Integration Platform', '2026-05-12', '2026-05-11', 'Completed', 'Medium'),
('ACT-003', 'INC-2026-006', 'Проверить индексы и добавить мониторинг долгих запросов', 'DBA', '2026-05-18', NULL, 'Open', 'High'),
('ACT-004', 'INC-2026-008', 'Добавить alert на рост lag очереди сообщений', 'Monitoring Team', '2026-05-20', NULL, 'Open', 'High');
