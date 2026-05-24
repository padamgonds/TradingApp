# TradeDesk Application Flowchart

```mermaid
flowchart TD
    A[Visitor opens TradeDesk] --> B{Has account?}
    B -- No --> C[Register account]
    B -- Yes --> D[Login]
    C --> E[ASP.NET Core Identity creates user]
    D --> F[ASP.NET Core Identity validates credentials]
    E --> G[Authenticated session]
    F --> G

    G --> H{Requested area}
    H -- Trading pages --> I[Dashboard]
    H -- Admin pages --> J{User has Admin role?}
    J -- No --> K[Access denied or login redirect]
    J -- Yes --> L[Admin Users page]

    I --> M[View seeded equities]
    M --> N[Place order]
    N --> O{Order side}

    O -- Buy --> P[Create or update holding]
    O -- Sell --> Q{Enough shares?}
    Q -- No --> R[Show validation error]
    Q -- Yes --> S[Reduce holding quantity]

    P --> T[Create TradeOrder record]
    S --> T
    T --> U[Save through EF Core transaction]
    U --> V[SQLite app.db]
    V --> W[Portfolio page shows holdings]
    V --> X[Orders page shows history]

    L --> Y[View registered users and roles]

    Z[Application startup] --> ZA[Apply EF migrations]
    ZA --> ZB[Seed Admin and User roles]
    ZB --> ZC[Seed default admin account]
    ZC --> ZD[Seed equities]
```

