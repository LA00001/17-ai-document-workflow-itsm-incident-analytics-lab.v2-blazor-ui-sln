# 17-ai-document-workflow-itsm-incident-analytics-lab

**ITSM Incident Analytics lab** под вакансию **«Аналитик в ITSM-системе»**.

Проект показывает прикладной сценарий анализа технологических инцидентов: KPI по SLA/MTTR, влияние на клиентский сервис, root cause trends, качество данных в ITSM, аудит корректирующих мероприятий, RCA, dashboard specification, SQL-отчётность и материалы для управленческих докладов.

## Для какой вакансии

Сбер / Сбер. IT — **Аналитик в ITSM-системе**.

Проект закрывает ключевые задачи вакансии:

- аналитика больших объёмов данных по инцидентам;
- статистические, оперативные и управленческие отчёты;
- расследование причин возникновения инцидентов;
- анализ влияния на IT-услуги и бизнес-операции;
- контроль корректности отражения инцидентов в ITSM;
- аудит выполнения мероприятий после разбора инцидентов;
- подготовка материалов для расширенных докладов, аудиторов и проверок;
- формирование требований к автоматизации;
- участие в тестировании доработок.

## Как запустить

Открыть solution в Visual Studio:

```text
17-ai-document-workflow-itsm-incident-analytics-lab.v1-blazor-ui-sln\ItsmIncidentAnalytics.UI\ItsmIncidentAnalytics.UI.sln
```

Запустить проект **ItsmIncidentAnalytics.UI**.

Ожидаемый локальный адрес при запуске из Visual Studio:

```text
https://localhost:61717
```

В UI нажать кнопку:

```text
Запустить ITSM-анализ инцидентов
```

## Что делает demo engine

После запуска сценария проект считает:

- общее количество инцидентов;
- количество Critical/High инцидентов;
- количество открытых и закрытых инцидентов;
- нарушения SLA;
- SLA compliance percent;
- средний MTTR;
- количество инцидентов с влиянием на клиентов;
- повторяющиеся группы инцидентов;
- KPI по IT-услугам;
- распределение по root cause;
- проблемы качества данных в ITSM;
- просроченные мероприятия после incident review;
- управленческие рекомендации.

## Структура

```text
ItsmIncidentAnalytics.UI/   Blazor Server UI + demo engine
data/                       CSV demo data
sql/                        PostgreSQL schema, seed and analytics queries
docs/                       business requirements, RCA, audit and report templates
diagrams/                   Mermaid diagrams for incident investigation and service impact
dashboard/                  dashboard specification
testing/                    test cases and defect examples
```

## Короткое описание

```text
ITSM Incident Analytics lab: Blazor UI для анализа технологических инцидентов, KPI по SLA/MTTR/impact/root cause, контроль качества данных ITSM, аудит мероприятий, SQL-отчётность, RCA, dashboard spec, management report и шаблоны материалов для расследования инцидентов.
```

## Как описывать рекрутеру

```text
Под вакансию аналитика в ITSM-системе сделал отдельный lab-проект: ITSM Incident Analytics. В нём смоделировал данные по технологическим инцидентам, IT-услугам, бизнес-операциям и мероприятиям после разбора инцидентов.

Проект через Blazor UI запускает аналитический сценарий: считает KPI по SLA, MTTR, критичности, root cause, affected services, impact на клиентский сервис, выявляет тренды, повторяющиеся инциденты, проблемы качества данных в ITSM и просроченные корректирующие мероприятия.

Также подготовил SQL-запросы, dashboard specification, RCA template, management report example, auditor request template, defect report examples и блок-схемы процесса расследования инцидента.
```

## Версия v2 fixed

Исправлена сборка Razor Pages: добавлен `Pages/_ViewImports.cshtml`, а модель страницы ошибки указана полностью как `ItsmIncidentAnalytics.UI.Pages.ErrorModel`. Это устраняет ошибку `CS0246: ErrorModel not found` при сборке в Visual Studio.



## ИСТОРИЯ
### 1 ai-operations-ui-demo.zip — простой Blazor UI
### 2 topic-knowledge-base-demo.zip — справочник тем 101–115
### 3 docx-generator-demo.zip — отдельная генерация DOCX
### 4 workflow-pipeline-demo.zip — конвейер в консольном варианте
### 5 generated-files-api-demo.zip — API для выдачи файлов
### 6 ai-document-workflow-demo.zip — главный полный MVP с UI + конвейером
### 7 ai-document-workflow-devops-lab.zip — расширенная версия MVP с DevOps-обвязкой: health-check endpoints, Docker, Jenkinsfile, GitHub Actions CI и примеры AI infrastructure lab
### 8 ai-infra-kafka-s3-vault-dropapp-lab.zip — отдельный инфраструктурный lab: ASP.NET Core API + Redpanda/Kafka-compatible broker + MinIO/S3-compatible storage + HashiCorp Vault + dropapp-style manifest
### 9 ai-document-workflow-kafka-s3-vault-lab.zip — связка логики AI Document Workflow из проекта 6 с инфраструктурой Kafka/S3/Vault
### 10 ai-document-workflow-devops-ops-lab.zip — DevOps/Ops версия под Jenkins, Ansible, Groovy, Kafka, S3, Vault, Istio, dropapp-style, ИФТ/ПСИ и production-сопровождение
### 11 ai-document-workflow-observability-support-lab.zip — observability/support версия под сопровождение ПО: Prometheus, Grafana, Alertmanager, /metrics, healthz/readyz, readiness-проверки Kafka/S3/Vault, dashboard panels, alert rules, incident snapshot и runbook для диагностики инцидентов
### 12 ai-document-workflow-postgresql-support-lab.zip — PostgreSQL/support версия под сопровождение БД: PostgreSQL 16, Adminer, SQL schema/seed scripts, диагностические SQL-запросы, JOIN/GROUP BY/CTE, индексы, VIEW, PL/pgSQL functions, document health, incident diagnostics, release health и API endpoints для проверки состояния данных
### 13 ai-document-workflow-mvp-postgresql-support-lab.zip — гибрид проекта 6 и 12: главный MVP с UI + document workflow pipeline, объединённый с PostgreSQL/support-слоем для сопровождения БД: Docker Compose, PostgreSQL 16, Adminer, SQL schema/seed scripts, индексы, VIEW, PL/pgSQL functions, diagnostic SQL queries, document health, incident diagnostics, release health, /healthz, /readyz, /metrics, Prometheus, Grafana и Alertmanager
### 14 ai-document-workflow-business-data-analytics-lab.zip — Аналитический Blazor UI lab под роль аналитика: Visual Studio solution, запуск сценария анализа городских обращений, KPI по SLA/категориям/районам, BPMN/UML, business requirements, ТЗ, API/OpenAPI, SQL, Python ETL, dashboard spec и ML data preparation.
### 15-mortgage-vba-excel-sql-dashboard-lab.v2-blazor-ui-sln.zip — Excel/VBA/SQL lab под автоматизацию ипотечной отчётности: Visual Studio solution, Blazor UI для запуска сценария, ипотечный калькулятор, импорт CSV/SQL-выгрузок, VBA-модули, расчёт платежей/PTI/LTV, dashboard, data quality checks и регулярные отчёты.
### 16-ai-document-workflow-itil-change-management-lab.v1-html-ui-sln — ITIL/ITSM Change Management lab под инженера внедрения: Visual Studio solution, HTML UI с кнопкой формирования календаря изменений, ЗНИ/RFC, оценка рисков, поиск конфликтов, CAB checklist, планы внедрения и отката, связь с incident/problem management, KPI и SQL-отчётность.
### 17-ai-document-workflow-itsm-incident-analytics-lab.v2-blazor-ui-sln — ITSM Incident Analytics lab под роль аналитика в ITSM-системе: Blazor UI для анализа технологических инцидентов, KPI по SLA/MTTR/impact/root cause, контроль качества данных ITSM, аудит мероприятий, SQL-отчётность, RCA, dashboard spec и management report.

## License

Copyright (c) 2026 Андрей / LA00001

All rights reserved.

This repository is provided for portfolio and demonstration purposes only.
Copying, redistribution, modification, sublicensing, commercial use, or publication
of the source code is not permitted without prior written permission from the author.

---

Авторское право (c) 2026 Андрей / LA00001

Все права защищены.

Данный репозиторий предоставлен только для демонстрации в портфолио.
Копирование, распространение, изменение, сублицензирование, коммерческое использование
или публикация исходного кода не допускаются без предварительного письменного разрешения автора.


