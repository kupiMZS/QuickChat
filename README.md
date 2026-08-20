<div align="center">

# QuickChat

### Real-time chat with ASP.NET Core, SignalR, SQL Server, JWT, optional Redis, and optional local AI

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Azure](https://img.shields.io/badge/Azure-Live_Demo-0078D4?logo=microsoftazure&logoColor=white)](https://app-quickchat-kabbo-2026.azurewebsites.net/index.html?release=7.1)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## **[Open the live demo](https://app-quickchat-kabbo-2026.azurewebsites.net/index.html?release=7.1)**

</div>

---

## What is QuickChat?

QuickChat is a small but complete chat application. A visitor can create an account, sign in, join a numbered room, exchange messages with another user instantly, and reload earlier messages from SQL Server.

This README serves two audiences:

- **Recruiters and reviewers** can try the demo and understand the design quickly.
- **Beginners** can run the existing repository and learn how to rebuild its architecture from scratch.

This is a portfolio and learning project, not a replacement for a production service such as Slack.

## Try the live demo

1. Open **[QuickChat on Azure](https://app-quickchat-kabbo-2026.azurewebsites.net/index.html?release=7.1)**.
2. Select **Create account**.
3. Enter a username, display name, email, and password.
4. Join Room `1`.
5. Open the link in an incognito/private window.
6. Create a second account, join Room `1`, and chat between the two windows.

The browser obtains and stores the JWT automatically. Visitors never need to paste a token.

> The demo uses Azure's free F1 plan and an auto-pausing SQL database. The first request can be slow while they wake up. F1 can also stop temporarily after its daily CPU allowance is exhausted.

| Live component | Configuration |
|---|---|
| Hosting | Azure App Service Linux F1 |
| Database | Azure SQL Database free offer with AutoPause |
| Authentication | ASP.NET Core Identity + JWT |
| Real-time connection | SignalR with WebSockets |
| Cache | In-process memory cache |
| AI | Disabled in Azure; available locally with Ollama |
| Redis | Not deployed in Azure to avoid a paid resource |

Health: [liveness](https://app-quickchat-kabbo-2026.azurewebsites.net/health/live) · [readiness](https://app-quickchat-kabbo-2026.azurewebsites.net/health/ready) · [API status](https://app-quickchat-kabbo-2026.azurewebsites.net/api/health)

## Screenshots

### Interactive API documentation

![Scalar API documentation](docs/screenshots/scalar-api-overview.png)

### Registration endpoint

![Registration endpoint in Scalar](docs/screenshots/scalar-registration-endpoint.png)

### Real-time two-user conversation

![Alice receives Bob's message](docs/screenshots/alice-receives-bob-message.png)

![Bob receives Alice's message](docs/screenshots/bob-receives-alice-message.png)

### Persistent message history

![Message history and sending](docs/screenshots/message-history-and-send.png)

<details>
<summary>More chat screenshots</summary>

![Alice before joining](docs/screenshots/alice-before-joining-room.png)

![Alice joined a room](docs/screenshots/alice-joined-room.png)

![Alice sends messages](docs/screenshots/alice-sends-messages.png)

![Bob authenticated](docs/screenshots/bob-authenticated-client.png)

</details>

## Features

| Area | Implementation |
|---|---|
| Accounts | Registration and login with ASP.NET Core Identity |
| Security | Password hashing, signed JWTs, authorization, CORS, and rate limiting |
| Chat | SignalR rooms, join/leave events, messages, history, and mentions |
| Persistence | EF Core migrations and SQL Server |
| Reliability | Azure SQL retries and automatic SignalR reconnection |
| Caching | Selectable memory or Redis cache with database fallback |
| AI | Optional Ollama smart-reply suggestions for local development |
| Documentation | OpenAPI and Scalar in Development |
| Observability | Serilog, correlation IDs, OpenTelemetry, and health checks |
| Testing | Unit tests and SQL Server Testcontainers integration tests |
| Delivery | Docker, Compose, GitHub Actions, Bicep examples, and Azure |

## Architecture in plain language

The browser uses normal HTTP for registration, login, and API requests. It uses a persistent SignalR connection to receive chat messages immediately. SQL Server is the source of truth. A cache can accelerate reads, but clearing it never deletes chat data.

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
flowchart LR
    Browser[Browser client] -->|Register/Login over HTTP| API[ASP.NET Core API]
    Browser <-->|Real-time WebSocket| Hub[SignalR ChatHub]
    API --> Identity[Identity + JWT]
    API --> Services[Application services]
    Hub --> Services
    Services --> Cache{Memory or Redis}
    Services --> Database[(SQL Server)]
    API -. optional .-> Ollama[Local Ollama]

    classDef client fill:#164e63,stroke:#22d3ee,stroke-width:2px,color:#f8fafc
    classDef gateway fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef service fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef data fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    classDef optional fill:#3f3f46,stroke:#facc15,stroke-width:2px,color:#fefce8
    class Browser client
    class API,Hub gateway
    class Identity,Services service
    class Cache,Database data
    class Ollama optional
```

### Message flow

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
sequenceDiagram
    participant A as Alice
    participant H as SignalR ChatHub
    participant D as SQL Server
    participant B as Bob
    A->>H: SendMessage(roomId, text)
    H->>H: Validate JWT and membership
    H->>D: Save message
    D-->>H: Saved
    H-->>B: ReceiveMessage(message)
    H-->>A: Return saved message
```

## Detailed system architecture

The simple diagram above shows the main idea. The following diagrams describe the internal boundaries and runtime behavior in more detail.

### Layered application architecture

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
flowchart TB
    subgraph Clients[Client layer]
        Web[Browser chat UI]
        Tools[Scalar / curl / API client]
    end

    subgraph Api[QuickChat.Api]
        Static[Static files]
        Controllers[REST controllers]
        Hub[SignalR ChatHub]
        Middleware[Exception handling / correlation ID / rate limits]
        Auth[Identity and JWT configuration]
        Health[Health endpoints]
    end

    subgraph Core[QuickChat.Core]
        Entities[Domain entities]
        DTOs[DTOs and paged results]
        Interfaces[Service interfaces]
    end

    subgraph Infrastructure[QuickChat.Infrastructure]
        EF[EF Core AppDbContext]
        MessageService[Cached message service]
        Memory[Memory cache implementation]
        RedisService[Redis cache implementation]
        AIService[Ollama AI service]
        Migrations[Database migrations]
    end

    subgraph External[External systems]
        SQL[(SQL Server / Azure SQL)]
        Redis[(Redis)]
        Ollama[Ollama model server]
    end

    Web --> Static
    Web --> Controllers
    Web <--> Hub
    Tools --> Controllers
    Middleware --> Controllers
    Middleware --> Hub
    Controllers --> Auth
    Hub --> Auth
    Controllers --> Interfaces
    Hub --> Interfaces
    Entities --> EF
    Interfaces --> MessageService
    MessageService --> EF
    MessageService --> Memory
    MessageService --> RedisService
    Controllers --> AIService
    EF --> Migrations
    EF --> SQL
    RedisService --> Redis
    AIService --> Ollama
    Health --> SQL
    Health -. when configured .-> Redis
    Health -. when enabled .-> Ollama

    classDef client fill:#164e63,stroke:#22d3ee,stroke-width:2px,color:#f8fafc
    classDef api fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef core fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef infrastructure fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef external fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    class Web,Tools client
    class Static,Controllers,Hub,Middleware,Auth,Health api
    class Entities,DTOs,Interfaces core
    class EF,MessageService,Memory,RedisService,AIService,Migrations infrastructure
    class SQL,Redis,Ollama external
```

The arrows show runtime collaboration. The project references still point inward: API and Infrastructure can use Core, while Core does not know about ASP.NET Core, EF Core, Redis, or Ollama.

### Authentication and connection flow

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
sequenceDiagram
    autonumber
    actor User
    participant UI as Browser UI
    participant Auth as AuthController
    participant Identity as ASP.NET Identity
    participant DB as SQL Server
    participant Hub as SignalR ChatHub

    alt New visitor
        User->>UI: Complete registration form
        UI->>Auth: POST /api/Auth/register
        Auth->>Identity: CreateAsync(user, password)
        Identity->>DB: Store user and password hash
        DB-->>Identity: User created
        Identity-->>Auth: Success
        Auth-->>UI: Registration successful
    end

    UI->>Auth: POST /api/Auth/login
    Auth->>Identity: Find user and verify password
    Identity->>DB: Read Identity records
    DB-->>Identity: User and password hash
    Identity-->>Auth: Valid credentials
    Auth-->>UI: Signed JWT
    UI->>UI: Store JWT in sessionStorage
    UI->>Hub: Negotiate/connect with JWT
    Hub->>Hub: Validate signature, issuer, audience, and expiry
    Hub-->>UI: Authenticated SignalR connection
```

Passwords are never stored directly. Identity stores a salted password hash. The JWT is short-lived proof that login succeeded; it is not the user's password.

### Room join and message delivery

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
sequenceDiagram
    autonumber
    participant A as Alice's browser
    participant H as ChatHub
    participant DB as SQL Server
    participant C as Cache service
    participant B as Bob's browser

    A->>H: JoinRoom(1)
    H->>DB: Verify Alice belongs to Room 1
    DB-->>H: Membership valid
    H->>H: Add connection to group room-1
    H->>C: Request recent room history
    alt Cache hit
        C-->>H: Cached messages
    else Cache miss or unavailable
        C->>DB: Query indexed message history
        DB-->>C: Messages
        C-->>H: Messages
    end
    H-->>A: JoinedRoom + message history

    A->>H: SendMessage(1, "Hello")
    H->>DB: Validate membership and save message
    DB-->>H: Saved message with ID and timestamp
    H->>C: Invalidate Room 1 history version
    H-->>B: ReceiveMessage(saved message)
    H-->>A: Return saved message
```

Saving happens before broadcasting. This prevents clients from seeing a message that failed to persist.

### Cache read and invalidation behavior

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
flowchart TD
    Request[Request room history] --> Provider{Configured provider}
    Provider -->|Memory| MemoryCache[Process memory]
    Provider -->|Redis| RedisCache[Redis cache]
    MemoryCache --> Lookup{Versioned key exists?}
    RedisCache --> Lookup
    Lookup -->|Yes| ReturnCached[Return cached DTO page]
    Lookup -->|No| Query[(Query SQL Server)]
    Query --> Store[Store result under current room version]
    Store --> ReturnFresh[Return fresh DTO page]

    NewMessage[New message saved] --> Increment[Increment room cache version]
    Increment --> NewKey[Future reads use a new key]
    RedisFailure[Redis unavailable] --> Query

    classDef request fill:#164e63,stroke:#22d3ee,stroke-width:2px,color:#f8fafc
    classDef decision fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef cache fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef database fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    classDef success fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef warning fill:#422006,stroke:#fbbf24,stroke-width:2px,color:#fef3c7
    class Request,NewMessage request
    class Provider,Lookup decision
    class MemoryCache,RedisCache,Store,Increment,NewKey cache
    class Query database
    class ReturnCached,ReturnFresh success
    class RedisFailure warning
```

QuickChat does not scan Redis using wildcard `KEYS`. A room version changes after a write, making old entries unreachable and allowing them to expire normally. When Redis fails, SQL remains available as the source of truth.

## Database architecture

QuickChat uses one EF Core context for ASP.NET Identity tables and chat-domain tables. Integer user IDs allow Identity users to connect directly to rooms and messages.

### Chat-domain entity relationship diagram

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
erDiagram
    USER ||--o{ MESSAGE : sends
    USER ||--o{ USER_ROOM : joins
    USER ||--o{ ROOM : creates
    ROOM ||--o{ MESSAGE : contains
    ROOM ||--o{ USER_ROOM : has_members

    USER {
        int Id PK
        string UserName
        string Email
        string DisplayName
        string ProfilePictureUrl
        datetime CreatedAt
        datetime LastActiveAt
        bool IsOnline
    }

    ROOM {
        int Id PK
        string Name
        string Description
        datetime CreatedAt
        int CreatedByUserId FK
        bool IsPrivate
    }

    MESSAGE {
        int Id PK
        string Content
        datetime SentAt
        bool IsDeleted
        int UserId FK
        int RoomId FK
    }

    USER_ROOM {
        int UserId PK,FK
        int RoomId PK,FK
        datetime JoinedAt
        datetime LastReadAt
    }
```

`UserRoom` uses `(UserId, RoomId)` as a composite primary key. This naturally prevents the same user from joining the same room twice.

### Identity support tables

ASP.NET Core Identity creates additional tables for authentication and authorization:

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
erDiagram
    ASP_NET_USERS ||--o{ ASP_NET_USER_CLAIMS : has
    ASP_NET_USERS ||--o{ ASP_NET_USER_LOGINS : has
    ASP_NET_USERS ||--o{ ASP_NET_USER_TOKENS : has
    ASP_NET_USERS ||--o{ ASP_NET_USER_ROLES : assigned
    ASP_NET_ROLES ||--o{ ASP_NET_USER_ROLES : contains
    ASP_NET_ROLES ||--o{ ASP_NET_ROLE_CLAIMS : has

    ASP_NET_USERS {
        int Id PK
        string UserName
        string NormalizedUserName
        string Email
        string PasswordHash
        string SecurityStamp
        string DisplayName
    }
    ASP_NET_ROLES {
        int Id PK
        string Name
        string NormalizedName
        string Description
    }
    ASP_NET_USER_ROLES {
        int UserId PK,FK
        int RoleId PK,FK
    }
    ASP_NET_USER_CLAIMS {
        int Id PK
        int UserId FK
        string ClaimType
        string ClaimValue
    }
    ASP_NET_ROLE_CLAIMS {
        int Id PK
        int RoleId FK
        string ClaimType
        string ClaimValue
    }
    ASP_NET_USER_LOGINS {
        string LoginProvider PK
        string ProviderKey PK
        int UserId FK
    }
    ASP_NET_USER_TOKENS {
        int UserId PK,FK
        string LoginProvider PK
        string Name PK
        string Value
    }
```

Identity table names are shown conceptually; SQL Server uses names such as `AspNetUsers`, `AspNetRoles`, and `AspNetUserRoles`.

### Important database rules and indexes

| Rule/index | Reason |
|---|---|
| `UserRoom(UserId, RoomId)` composite key | Prevent duplicate membership and support membership lookup |
| `Message(RoomId, SentAt DESC)` | Load recent room history efficiently |
| `Message(RoomId, UserId, SentAt)` | Support room/user message query patterns |
| Restrict deleting users referenced by messages | Preserve message ownership and history |
| Cascade room deletion to messages and memberships | Remove dependent room data consistently |
| `IsDeleted` on messages | Supports soft deletion without losing the database record |

Reference: [AppDbContext.cs](QuickChat.Infrastructure/Data/AppDbContext.cs) and [EF migrations](QuickChat.Infrastructure/Migrations).

### Local and Azure deployment topology

```mermaid
%%{init: {"theme":"base","themeVariables":{"background":"transparent","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","secondaryTextColor":"#f8fafc","secondaryBorderColor":"#c084fc","tertiaryColor":"#183c2a","tertiaryTextColor":"#f8fafc","tertiaryBorderColor":"#4ade80","lineColor":"#94a3b8","textColor":"#f8fafc","mainBkg":"#1e293b","nodeBorder":"#60a5fa","clusterBkg":"#111827","clusterBorder":"#64748b","titleColor":"#f8fafc","edgeLabelBackground":"#334155","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#64748b","signalTextColor":"#e2e8f0","labelBoxBkgColor":"#1e293b","labelBoxBorderColor":"#60a5fa","labelTextColor":"#f8fafc","loopTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7","activationBkgColor":"#164e63","activationBorderColor":"#22d3ee","relationColor":"#94a3b8","relationLabelBackground":"#334155","relationLabelColor":"#f8fafc"}}}%%
flowchart LR
    subgraph Local[Local development]
        LocalBrowser[Browser]
        LocalApi[.NET API or API container]
        LocalSql[(SQL Server container)]
        LocalRedis[(Redis container)]
        LocalOllama[Ollama + llama3.2:3b]
        LocalBrowser <--> LocalApi
        LocalApi --> LocalSql
        LocalApi --> LocalRedis
        LocalApi --> LocalOllama
    end

    subgraph Azure[Free CV demo]
        PublicBrowser[Public browser]
        F1[Azure App Service F1]
        AzureSql[(Azure SQL free offer)]
        MemoryCache[In-process memory cache]
        PublicBrowser <-->|HTTPS + WebSocket| F1
        F1 --> AzureSql
        F1 --> MemoryCache
    end

    GitHub[GitHub repository] -->|local publish + ZIP deploy| F1

    classDef local fill:#164e63,stroke:#22d3ee,stroke-width:2px,color:#f8fafc
    classDef azure fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef data fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    classDef cache fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef source fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    class LocalBrowser,LocalApi local
    class PublicBrowser,F1 azure
    class LocalSql,AzureSql data
    class LocalRedis,MemoryCache cache
    class LocalOllama,GitHub source
```

Redis and Ollama are intentionally absent from the free Azure topology. Redis would be a separate billed service, and the local Ollama model cannot be reached from Azure App Service.

## Repository layout

```text
QuickChat/
├── QuickChat.Api/                 API, SignalR, middleware, and browser UI
├── QuickChat.Core/                Entities, DTOs, and interfaces
├── QuickChat.Infrastructure/      EF Core, migrations, cache, and Ollama
├── QuickChat.Tests.Unit/          Fast isolated tests
├── QuickChat.Tests.Integration/   API tests with a SQL container
├── docs/screenshots/              README images
├── infrastructure/                Free Azure App Service deployment
├── performance-tests/             k6 load-test definition
├── Dockerfile
├── docker-compose.yml
└── QuickChat.slnx
```

Dependency direction:

```text
API → Infrastructure → Core
API ─────────────────→ Core
```

`Core` does not depend on the web or database projects, keeping the domain independent from implementation details.

---

# Run the existing project

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://docs.docker.com/get-docker/) with Docker Compose
- Git
- Optional: [Ollama](https://ollama.com/) and [k6](https://grafana.com/docs/k6/latest/set-up/install-k6/)

```bash
dotnet --version
docker --version
docker compose version
git --version
```

If `docker compose` is unavailable but `docker-compose` exists, use the legacy command instead.

## Option A: Run everything with Docker Compose

```bash
git clone https://github.com/kupiMZS/QuickChat.git
cd QuickChat
```

Create `.env` in the repository root:

```dotenv
SQL_SA_PASSWORD=Choose-A-Strong-Local-Password1
JWT_SECRET=replace-this-with-a-long-random-development-secret
API_HOST_PORT=5009
SQL_HOST_PORT=14330
REDIS_HOST_PORT=6380
OLLAMA_HOST_PORT=11435
```

Generate a JWT secret with `openssl rand -base64 48`. Never commit `.env`.

```bash
docker compose up --build -d
docker compose exec ollama ollama pull llama3.2:3b
docker compose ps
curl http://localhost:5009/health/live
```

Open:

- Chat: <http://localhost:5009/index.html>
- Scalar documentation: <http://localhost:5009/scalar>
- Health: <http://localhost:5009/health>

Stop without deleting persistent volumes:

```bash
docker compose down
```

## Option B: Run .NET locally and SQL in Docker

```bash
docker compose up -d sqlserver
```

Store secrets outside tracked files:

```bash
dotnet user-secrets set \
  "ConnectionStrings:DefaultConnection" \
  "Server=localhost,14330;Database=QuickChatDb;User Id=sa;Password=YOUR_LOCAL_SQL_PASSWORD;Encrypt=false;TrustServerCertificate=true;" \
  --project QuickChat.Api

dotnet user-secrets set \
  "JwtSettings:SecretKey" \
  "YOUR_LONG_RANDOM_JWT_SECRET" \
  --project QuickChat.Api
```

Start with the simplest configuration:

```bash
ASPNETCORE_ENVIRONMENT=Development \
CacheSettings__Provider=Memory \
AiSettings__Enabled=false \
dotnet run --project QuickChat.Api
```

EF Core applies migrations at startup. Open <http://localhost:5009/index.html> after the API begins listening.

## Enable local AI suggestions

Ollama generates optional reply suggestions. It never sends a message automatically.

```bash
ollama pull llama3.2:3b
curl http://127.0.0.1:11434/api/tags

ASPNETCORE_ENVIRONMENT=Development \
CacheSettings__Provider=Memory \
AiSettings__Enabled=true \
AiSettings__BaseUrl=http://127.0.0.1:11434 \
dotnet run --project QuickChat.Api
```

After another user sends a message, select **Suggest** to generate editable replies.

## Tests

```bash
dotnet test QuickChat.Tests.Unit/QuickChat.Tests.Unit.csproj
dotnet test QuickChat.Tests.Integration/QuickChat.Tests.Integration.csproj
dotnet test QuickChat.slnx
```

Integration tests require Docker because Testcontainers creates a disposable SQL Server.

---

# Build the system from scratch

Follow these stages in order. Confirm each stage works before adding the next.

## 1. Create the solution

```bash
mkdir QuickChat && cd QuickChat
dotnet new sln -n QuickChat --format slnx
dotnet new webapi -n QuickChat.Api --framework net10.0
dotnet new classlib -n QuickChat.Core --framework net10.0
dotnet new classlib -n QuickChat.Infrastructure --framework net10.0
dotnet new xunit -n QuickChat.Tests.Unit --framework net10.0
dotnet new xunit -n QuickChat.Tests.Integration --framework net10.0

dotnet sln QuickChat.slnx add QuickChat.Api/QuickChat.Api.csproj
dotnet sln QuickChat.slnx add QuickChat.Core/QuickChat.Core.csproj
dotnet sln QuickChat.slnx add QuickChat.Infrastructure/QuickChat.Infrastructure.csproj
dotnet sln QuickChat.slnx add QuickChat.Tests.Unit/QuickChat.Tests.Unit.csproj
dotnet sln QuickChat.slnx add QuickChat.Tests.Integration/QuickChat.Tests.Integration.csproj

dotnet add QuickChat.Infrastructure/QuickChat.Infrastructure.csproj reference QuickChat.Core/QuickChat.Core.csproj
dotnet add QuickChat.Api/QuickChat.Api.csproj reference QuickChat.Core/QuickChat.Core.csproj
dotnet add QuickChat.Api/QuickChat.Api.csproj reference QuickChat.Infrastructure/QuickChat.Infrastructure.csproj
dotnet add QuickChat.Tests.Unit/QuickChat.Tests.Unit.csproj reference QuickChat.Core/QuickChat.Core.csproj
dotnet add QuickChat.Tests.Integration/QuickChat.Tests.Integration.csproj reference QuickChat.Api/QuickChat.Api.csproj
```

Why three application projects?

- `Core` describes the domain without knowing storage or HTTP.
- `Infrastructure` implements database, cache, and AI integrations.
- `Api` handles HTTP, authentication, SignalR, middleware, and startup.

## 2. Model and migrate the database

Create these entities in `QuickChat.Core/Entities`:

- `User`: Identity user plus `DisplayName`
- `Role`: Identity role
- `Room`: name and creation time
- `UserRoom`: user-to-room membership
- `Message`: sender, room, content, and timestamp

Relationships:

```text
User 1 ── many Message
Room 1 ── many Message
User many ── many Room through UserRoom
```

Use the [existing entities](QuickChat.Core/Entities) as reference. Create an `AppDbContext` that inherits from `IdentityDbContext<User, Role, int>`. Configure the `UserRoom` composite key, relationships, lengths, delete behavior, and message-history indexes.

Reference: [AppDbContext.cs](QuickChat.Infrastructure/Data/AppDbContext.cs).

```bash
dotnet add QuickChat.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add QuickChat.Infrastructure package Microsoft.EntityFrameworkCore.Tools
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate \
  --project QuickChat.Infrastructure \
  --startup-project QuickChat.Api
```

## 3. Add Identity and JWT

Configure Identity with EF stores, then add JWT bearer authentication:

```bash
dotnet add QuickChat.Api package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add QuickChat.Api package Microsoft.AspNetCore.Identity.EntityFrameworkCore
```

Implement:

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/Auth/register` | Validate and create a user |
| POST | `/api/Auth/login` | Verify password and issue JWT |

Include username, email, numeric user ID, and display name in the token. Never commit its signing key. Reference: [AuthController.cs](QuickChat.Api/Controllers/AuthController.cs).

## 4. Build rooms and message history

Create protected controllers for rooms and messages. Keep database work behind interfaces such as `IMessageService`, and return DTOs instead of EF entities.

Use cursor pagination based on `(SentAt, Id)` for stable history while new messages arrive.

References: [RoomsController](QuickChat.Api/Controllers/RoomsController.cs), [MessagesController](QuickChat.Api/Controllers/MessagesController.cs), and [message service interface](QuickChat.Core/Interfaces/IMessageService.cs).

## 5. Add SignalR

Map the hub:

```csharp
app.MapHub<ChatHub>("/chathub");
```

Implement this order:

1. Resolve the authenticated user from JWT claims.
2. Validate room membership.
3. Add/remove connections from SignalR groups.
4. Validate and save messages.
5. Invalidate cached room history.
6. Broadcast to other room members.

Reference: [ChatHub.cs](QuickChat.Api/Hubs/ChatHub.cs).

## 6. Create the browser client

Under `QuickChat.Api/wwwroot`, create:

- `index.html` for login/register and chat layout;
- `css/chat.css` for responsive presentation;
- `js/chat.js` for authentication, session storage, SignalR, rooms, and messages.

Flow:

```text
Register/Login → receive JWT → connect to ChatHub → join room → chat
```

Use SignalR's `accessTokenFactory`. Keep the token in `sessionStorage`, never source code. Reference: [wwwroot](QuickChat.Api/wwwroot).

## 7. Add memory and Redis caching

Define `ICacheService` in Core. Implement memory cache for one process and Redis for distributed instances. Cache history reads only; SQL remains authoritative. Invalidate the room-history version after saving a message and fall back to SQL if Redis fails.

```text
CacheSettings__Provider=Memory
```

or:

```text
CacheSettings__Provider=Redis
ConnectionStrings__RedisConnection=localhost:6379
```

Reference: [Infrastructure services](QuickChat.Infrastructure/Services).

## 8. Add optional Ollama replies

Implement `IAiService` with `HttpClient` calling Ollama's `/api/generate`. Keep AI optional so chat works without it. The UI should suggest replies only after an incoming message and must never send them automatically.

References: [OllamaAiService](QuickChat.Infrastructure/Services/OllamaAiService.cs) and [AiController](QuickChat.Api/Controllers/AiController.cs).

## 9. Add production safeguards

Before deployment, add:

- global exception middleware;
- rate limiting and environment-specific CORS;
- HTTPS-only hosting;
- Serilog and correlation IDs;
- OpenTelemetry;
- liveness and dependency health checks;
- transient SQL retries.

QuickChat retries SQL error `40613`, which occurs while an auto-paused Azure database wakes. References: [Program.cs](QuickChat.Api/Program.cs) and [DependencyInjection.cs](QuickChat.Infrastructure/DependencyInjection.cs).

## 10. Test and containerize

Use unit tests for entity rules. Use integration tests for authentication, controllers, migrations, authorization, errors, and health. Testcontainers supplies a real disposable SQL Server.

Use a multi-stage Dockerfile: restore, build, publish, then copy only output into an ASP.NET runtime image. Compose supplies SQL, Redis, Ollama, and volumes. GitHub Actions formats, builds, tests, scans, and publishes the image.

References: [Dockerfile](Dockerfile), [Compose](docker-compose.yml), and [CI workflow](.github/workflows/ci-cd.yml).

---

# API reference

Scalar provides the complete interactive contract at `/scalar` in Development.

| Method | Route | Auth | Purpose |
|---|---|---:|---|
| POST | `/api/Auth/register` | No | Create an account |
| POST | `/api/Auth/login` | No | Obtain a JWT |
| GET | `/api/Rooms` | Yes | List rooms |
| POST | `/api/Rooms` | Yes | Create a room |
| POST | `/api/Rooms/{roomId}/join` | Yes | Join a room |
| GET | `/api/Messages/room/{roomId}` | Yes | Get paginated history |
| POST | `/api/Ai/smartreply` | Yes | Generate local AI suggestions |
| GET | `/api/Ai/status` | Yes | Check AI availability |
| GET | `/health/live` | No | Process liveness |
| GET | `/health/ready` | No | Dependency readiness |
| GET | `/api/health` | No | Simple status JSON |

SignalR endpoint: `/chathub`.

## Configuration

Double underscores in environment variables represent nested JSON keys.

| Setting | Meaning |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection |
| `ConnectionStrings__RedisConnection` | Redis connection when selected |
| `JwtSettings__SecretKey` | Token signing secret |
| `JwtSettings__Issuer` / `Audience` | Token issuer and audience |
| `CacheSettings__Provider` | `Memory` or `Redis` |
| `AiSettings__Enabled` | Enables Ollama integration |
| `AiSettings__BaseUrl` | Ollama server URL |

## Design decisions

### Why SignalR?

It delivers events over a persistent connection. Polling adds latency and repeated HTTP requests.

### Why SQL Server?

Users, memberships, rooms, and messages are relational. SQL Server works naturally with Identity and EF migrations and provides durable storage.

### Why memory and Redis?

Memory cache is free and simple for one instance. Redis shares cache across multiple instances but adds infrastructure and cost. Both implement the same interface.

### Why optional Ollama?

Normal chat must not depend on AI. Ollama supports private local experimentation, while the Azure F1 demo stays small and inexpensive.

### Why startup migrations?

They simplify this learning deployment. SQL retries handle free-database wake-up. A larger production system would normally run migrations as a separate controlled job.

## Performance and limitations

The repository contains a [k6 load-test profile](performance-tests/load-test.js), but no committed benchmark results. This README therefore makes no unsupported improvement claims.

Implemented optimizations include async I/O, SQL indexes, cursor pagination, connection pooling, targeted SignalR broadcasts, versioned cache invalidation, and rate limiting.

Known limitations:

- Azure F1 has a daily CPU allowance and no Always On.
- The free SQL database may cause a slow cold start.
- Memory cache clears when the worker restarts.
- AI and Scalar are disabled in Production.
- The portfolio UI has no email verification or password recovery.

## Azure deployment notes

The live app uses a prebuilt ZIP, F1, Azure SQL's free offer with AutoPause, memory cache, AI disabled, HTTPS-only, and WebSockets.

The Azure automation now matches that topology. [main.bicep](infrastructure/main.bicep) creates or updates only:

- one Linux F1 App Service plan;
- one Linux web app running .NET 10;
- its production settings and Azure SQL connection string.

It deliberately does **not** create SQL, Redis, Key Vault, Application Insights, or a container registry. The existing free SQL database remains separate so redeploying the application cannot replace or delete its data.

### Deploy manually from a workstation

Before deployment, create the Azure SQL free-offer database separately and verify that it uses `UseFreeLimit=True` and `AutoPause`. Then export the secrets without placing them in shell history:

```bash
read -s -p "SQL admin password: " SQL_ADMIN_PASSWORD
echo
export SQL_ADMIN_PASSWORD

JWT_SECRET=$(openssl rand -base64 48)
export JWT_SECRET

./infrastructure/deploy.sh
```

The script checks that the existing database can be found before changing the app. Its defaults reproduce the public demo. Override a name when deploying a fork:

```bash
export RESOURCE_GROUP=rg-quickchat
export LOCATION=southeastasia
export APP_SERVICE_PLAN=plan-quickchat-free
export WEB_APP=your-globally-unique-app-name
export SQL_SERVER_NAME=your-existing-sql-server
export SQL_DATABASE_NAME=your-existing-free-database
./infrastructure/deploy.sh
```

The script publishes the application, applies Bicep, adds the web app's possible outbound IP addresses to the SQL firewall, performs ZIP deployment, and verifies `/health/live`.

### Deploy manually from GitHub Actions

The workflow is intentionally `workflow_dispatch` only—it never deploys or changes Azure merely because code was pushed.

In the GitHub repository, create a `production` environment and add these environment secrets:

| Secret | Purpose |
|---|---|
| `AZURE_CREDENTIALS` | JSON credentials consumed by `azure/login` |
| `SQL_ADMIN_PASSWORD` | Password for the existing SQL login |
| `JWT_SECRET` | Random JWT signing key of at least 32 characters |

Grant the Azure identity permission to update the target resource group and SQL firewall. Then open **Actions → Deploy free Azure demo → Run workflow**, review every resource name, and run it. The workflow publishes a ZIP, applies the same Bicep template, configures SQL firewall IPs, deploys, and checks liveness.

The default workflow inputs target this repository's current demo. Forks must change the globally unique web-app and SQL-server names.

### Cost boundary

The template requests the F1 App Service SKU and connects to an already existing database. It contains no paid Redis or B1 resources. Nevertheless, Azure availability and free-offer rules can change, so inspect the deployment preview and the portal's SKU before approving a run.

Azure budgets alert you but do not cap spending automatically.

## Troubleshooting

### `docker compose` says `unknown shorthand flag: d`

```bash
docker compose version
docker-compose version
```

Install the Compose plugin or use `docker-compose up -d` if the legacy command exists.

### `dotnet run` appears to hang

Servers keep running while waiting for requests. Use a second terminal:

```bash
curl http://localhost:5009/health/live
```

### A migration says a table already exists

The schema and migration history disagree. For disposable local work, create a new empty database. Never delete data you need.

### SignalR or AI returns `401`

Sign in again. The JWT may have expired or the development signing key may have changed.

### Azure returns `403`

```bash
az webapp show \
  --resource-group rg-quickchat \
  --name app-quickchat-kabbo-2026 \
  --query "{state:state,usage:usageState}" \
  --output table
```

`QuotaExceeded` means the F1 daily allowance is exhausted. It resets at midnight UTC.

### Azure returns `503` during a cold start

Check `/health/live` and then `/health/ready`. The worker or SQL database may still be waking up.

## Security checklist

- Never commit `.env`, passwords, signing keys, or Azure credentials.
- Use a different JWT key in every environment.
- Keep HTTPS-only enabled.
- Restrict SQL firewall rules.
- Treat budgets as alerts, not spending caps.
- Do not enter sensitive information into demo accounts.
- Rotate any secret accidentally displayed publicly.

## Contributing

```bash
dotnet format --verify-no-changes
dotnet build QuickChat.slnx --configuration Release
dotnet test QuickChat.slnx --configuration Release
```

Create a focused branch, test the change, and explain its purpose in the pull request.

## License

QuickChat is available under the [MIT License](LICENSE).

---

<div align="center">

Built to show how authentication, persistence, caching, real-time communication, optional AI, testing, and cloud deployment fit together in one understandable .NET system.

</div>
