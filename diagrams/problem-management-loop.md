# Problem management loop

```mermaid
flowchart TD
    A[Повторяющиеся инциденты] --> B[Группировка service + root cause]
    B --> C[Problem record]
    C --> D[Анализ постоянного решения]
    D --> E[Corrective action]
    E --> F[Контроль срока и статуса]
    F --> G[Проверка снижения повторяемости]
    G --> A
```
