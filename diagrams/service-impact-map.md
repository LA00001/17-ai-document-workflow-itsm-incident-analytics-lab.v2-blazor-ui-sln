# Service impact map

```mermaid
flowchart LR
    Mobile[Mobile Banking] --> Payments[Payments API]
    Payments --> Core[Core Banking]
    Payments --> Fraud[Anti-Fraud Service]
    Payments --> Card[Card Processing]
    CRM[CRM Integration] --> ClientOps[Обработка обращений]
    DWH[Reporting DWH] --> Reports[Управленческая / регуляторная отчётность]
```
