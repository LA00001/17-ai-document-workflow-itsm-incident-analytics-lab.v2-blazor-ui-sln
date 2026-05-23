# Incident investigation flow

```mermaid
flowchart TD
    A[Инцидент в ITSM] --> B{Критичность?}
    B -->|Critical / High| C[Major Incident Process]
    B -->|Medium / Low| D[Standard Incident Process]
    C --> E[Оценка влияния на IT-услуги]
    D --> E
    E --> F[Оценка влияния на бизнес-операции]
    F --> G[Сбор timeline и технических фактов]
    G --> H[RCA / Root cause]
    H --> I[Corrective actions]
    I --> J[Аудит выполнения мероприятий]
    J --> K[Управленческий отчёт]
```
