<div align="center">

# 🚀 QuickChat

### AI-Powered Real-Time Chat API

[![.NET Version](https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![AI](https://img.shields.io/badge/AI-Ollama-orange?style=for-the-badge&logo=ollama&logoColor=white)]()
[![Database](https://img.shields.io/badge/Database-SQL%20Server-blue?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)]()
[![SignalR](https://img.shields.io/badge/SignalR-Real--time-blueviolet?style=for-the-badge&logo=signalr&logoColor=white)]()
[![Redis](https://img.shields.io/badge/Redis-Caching-red?style=for-the-badge&logo=redis&logoColor=white)]()
[![Rate Limiting](https://img.shields.io/badge/Rate%20Limiting-Enabled-brightgreen?style=for-the-badge)]()
[![Security](https://img.shields.io/badge/Security-JWT%20%2B%20Identity-green?style=for-the-badge)]()

</div>

---

## 🌐 Local Development URLs

| Service | URL |
|:---|:---|
| **API and root information** | `http://localhost:5009/` |
| **API documentation (Development)** | `http://localhost:5009/scalar` |
| **Health check** | `http://localhost:5009/api/health` |
| **Chat client** | `http://localhost:5009/index.html` |

Register users through `POST /api/auth/register`, then obtain separate JWTs through `POST /api/auth/login`. No hosted demo or pre-seeded demo account is included in this repository.

---

## 📖 Table of Contents

<details>
<summary>Click to expand</summary>

1. [Why QuickChat?](#-why-quickchat)
2. [Local Development URLs](#-local-development-urls)
3. [Features](#-features)
4. [Architecture Overview](#-architecture-overview)
5. [Real-Time Communication](#-real-time-communication)
6. [Technology Stack](#-technology-stack)
7. [Performance Metrics](#-performance-metrics)
8. [What You'll Learn](#-what-youll-learn)
9. [Database Schema](#-database-schema)
10. [API Endpoints](#-api-endpoints)
11. [AI Integration](#-ai-integration)
12. [Security Features](#-security-features)
13. [Prerequisites](#-prerequisites)
14. [Implementation Guide](#-implementation-guide)
15. [Running the Project](#-running-the-project)
16. [Testing](#-testing)
17. [Deployment](#-deployment)
18. [Troubleshooting](#-troubleshooting)
19. [Contributing](#-contributing)
20. [Resources](#-resources--further-reading)
21. [FAQ](#-faq)
22. [License](#-license)

</details>

---

## 💡 Why QuickChat?

### The Problem

| Issue | Why It's a Problem |
|:---|:---|
| **Complex deployment** | Matrix/Element require extensive setup |
| **Expensive** | Slack charges $12+/user/month |
| **No AI integration** | Most chat apps lack smart replies |
| **Monolithic** | Hard to customize or extend |
| **Poor real-time implementation** | Many solutions use polling instead of WebSockets |
| **Privacy concerns** | Cloud-based AI sends data to third parties |

### QuickChat's Solution

| Problem | QuickChat's Answer |
|:---|:---|
| Complex deployment | Three application projects, two test projects, and one API startup project |
| Expensive | **Self-hosted and source-available**; add a license before redistribution |
| No AI | **Built-in smart replies** with Ollama |
| Monolithic | **Clean Architecture** - fully extendable |
| Poor real-time | **SignalR WebSockets** with automatic reconnect |
| Privacy concerns | **Local AI** - no data leaves your server |

### Who Should Use QuickChat?

| Audience | Use Case |
|:---|:---|
| **Developers** | Build AI-powered chat applications |
| **Startups** | Launch MVP with minimal cost |
| **Enterprises** | Internal communication with AI |
| **Students** | Learn modern .NET architecture |
| **AI Enthusiasts** | Experiment with LLM integration |
| **Contributors** | Help improve the source-visible project |

---

## ✨ Features

### Core Features

| Feature | Description | Status |
|:---|:---|:---|
| **User Authentication** | Secure JWT-based authentication with ASP.NET Core Identity | ✅ |
| **User Registration & Login** | Complete user management system | ✅ |
| **Real-time Messaging** | SignalR-powered instant messaging with WebSockets | ✅ |
| **Chat Rooms** | Join numeric SignalR rooms; Room 1 is created on first use | ✅ |
| **Message History** | Paginated message history with metadata | ✅ |
| **Online/Offline Status** | Real-time user presence tracking | ✅ |
| **@Mentions** | User notifications when mentioned | ✅ |
| **Room Auto-Creation** | Default room created on first use | ✅ |
| **Room Management** | Create, list, view, join, and leave rooms | ✅ |
| **Redis Cache Infrastructure** | Redis client and cache service are present, but application features do not consume the cache yet | 🚧 |
| **SQL Performance Indexes** | A migration defines indexes for message-history and membership query patterns; benchmark validation is still pending | 🚧 |
| **Rate Limiting** | Fixed-window request limits by client IP | ✅ |
| **Security Headers** | Dedicated response-security headers are not wired into the middleware pipeline yet | 🚧 |

### AI-Powered Features

| Feature | Description | Status |
|:---|:---|:---|
| **Smart Reply Suggestions** | AI-generated reply suggestions using local Ollama | ✅ |
| **Context-Aware Responses** | Intelligent replies based on conversation context | ✅ |
| **Local execution** | Ollama runs locally without a paid cloud API | ✅ |
| **Privacy-First** | No data leaves your server - 100% private | ✅ |
| **Local AI Provider** | Ollama using `llama3.2:3b` | ✅ |

### Security Features

| Feature | Description | Status |
|:---|:---|:---|
| **JWT Authentication** | Industry-standard token-based authentication | ✅ |
| **Multiple Claim Support** | Handles both NameIdentifier and Sub claims | ✅ |
| **Password Hashing** | Secure password storage with ASP.NET Core Identity | ✅ |
| **Protected endpoints** | `[Authorize]` on chat, room, message, and AI operations | ✅ |
| **Rate Limiting** | Global and AI endpoint fixed-window policies | ✅ |
| **Security Headers** | Not currently implemented in the active middleware pipeline | 🚧 |
| **Development CORS policy** | Permissive `AllowAll`; restrict before production | ⚠️ |

### Developer Experience

| Feature | Description | Status |
|:---|:---|:---|
| **Interactive API Docs** | Beautiful Scalar UI documentation | ✅ |
| **OpenAPI Specification** | Auto-generated OpenAPI/Swagger documentation | ✅ |
| **Comprehensive Testing** | Unit and integration tests | ✅ |
| **Application Logging** | `ILogger` console diagnostics | ✅ |
| **Health endpoints** | Basic status and database-connectivity checks | ✅ |
| **Debug Panel** | Built-in client-side debugging | ✅ |
| **Separated Frontend** | Clean HTML, CSS, JS separation | ✅ |
| **Development Secrets** | Database credentials and the JWT signing key are excluded from committed settings and supported through .NET User Secrets | ✅ |

---

## 🏗️ Architecture Overview

### High-Level Architecture

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph TB
    subgraph Client["CLIENTS"]
        A["<b>Browser chat client</b><br/>HTML · CSS · JavaScript"]
        B["<b>API tools</b><br/>Scalar · curl · Postman"]
    end

    subgraph Api["ASP.NET CORE API"]
        C["<b>REST controllers</b><br/>Auth · AI · Rooms · Messages · Health"]
        D["<b>ChatHub</b><br/>SignalR rooms · messages · mentions"]
        E["<b>JWT + Identity</b><br/>Authentication and users"]
    end

    subgraph Services["APPLICATION SERVICES"]
        F["<b>EF Core</b><br/>Identity and chat persistence"]
        G["<b>Ollama service</b><br/>Smart-reply generation"]
        H["<b>Redis Cache</b><br/>registered infrastructure; not yet consumed"]
        I["<b>Rate Limiting</b><br/>API protection"]
    end

    subgraph Data["EXTERNAL DEPENDENCIES"]
        J[("<b>SQL Server</b><br/>Users · rooms · messages")]
        K["<b>Ollama</b><br/>llama3.2:3b"]
        L["<b>Redis</b><br/>configured cache backend"]
    end

    A -->|WebSocket| D
    A -->|HTTP + JWT| C
    B -->|HTTP + JWT| C
    C --> E
    D --> E
    C --> F
    D --> F
    C --> G
    C --> I
    F --> J
    G --> K
    H -.->|configured backend| L

    classDef client fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef gateway fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef services fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef data fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc

    class A,B client
    class C,D,E gateway
    class F,G,H,I services
    class J,K,L data
```

### SignalR Real-Time Architecture

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph TD
    subgraph Clients["CONNECTED CLIENTS"]
        direction LR
        C1["<b>Alice</b><br/>connection A"]
        C2["<b>Bob</b><br/>connection B"]
    end

    subgraph Hub["SIGNALR HUB"]
        direction LR
        H1["<b>Connect</b><br/>resolve authenticated user"]
        H2["<b>JoinRoom</b><br/>add connection to group"]
        H3["<b>SendMessage</b><br/>validate · save · broadcast"]
    end

    subgraph Runtime["ROOM DELIVERY"]
        G1["<b>room-1 group</b><br/>active connections"]
        N1["<b>OthersInGroup</b><br/>deliver to other members"]
    end

    subgraph Storage["PERSISTENCE"]
        S1[("<b>UserRooms</b><br/>membership")]
        S2[("<b>Messages</b><br/>history")]
    end

    C1 --> H1
    C2 --> H1
    H1 --> H2
    H2 --> G1
    H2 --> S1
    C1 -->|message| H3
    H3 --> S2
    H3 --> N1
    N1 --> C2

    style Clients fill:#19324d,stroke:#38bdf8,stroke-width:2px,color:#f8fafc
    style Hub fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    style Runtime fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style Storage fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
```

### Real-Time Message Flow

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
sequenceDiagram
    autonumber
    participant UserA as 👤 User A<br/>(Alice)
    participant Hub as ⚡ ChatHub<br/>(SignalR)
    participant DB as 💾 SQL Server
    participant UserB as 👤 User B<br/>(Bob)

    UserA->>Hub: SendMessage(roomId, "Hello @Bob!")
    activate Hub

    Hub->>Hub: Validate User (JWT Claim)
    Hub->>Hub: Validate Room Membership
    Hub->>DB: Save Message
    activate DB
    DB-->>Hub: Message Saved
    deactivate DB

    Hub->>UserB: ReceiveMessage("Hello @Bob!")
    Note over UserB: 💬 Message appears<br/>instantly

    Hub->>UserA: Return messageData
    Note over UserA: 📤 Sender sees<br/>their own message

    Hub->>Hub: Process @Bob mention
    Hub->>UserB: Mentioned("Alice", "Hello @Bob!")
    Note over UserB: 🔔 You were mentioned<br/>by Alice

    deactivate Hub
```


### Request Flow

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
sequenceDiagram
    autonumber
    participant Client as 🌐 Client
    participant API as 🚀 QuickChat API
    participant Service as ⚙️ Controller / Hub
    participant DB as 💾 Database

    Client->>API: HTTP Request
    activate API
    API->>API: Validate JWT
    alt Token Valid
        API->>Service: Process Request
        activate Service
        Service->>DB: Query/Update Data
        activate DB
        DB-->>Service: Return Data
        deactivate DB
        Service-->>API: Return Result
        deactivate Service
        API-->>Client: ✅ JSON Response
    else Token Invalid
        API-->>Client: ❌ 401 Unauthorized
    end
    deactivate API
```

### CI/CD Pipeline

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
flowchart TD
    A["<b>Push or pull request</b><br/>main · develop"]
    B["<b>GitHub Actions</b><br/>Ubuntu runner + SQL Server 2022"]
    C["<b>Restore and build</b><br/>dotnet restore · dotnet build"]
    D["<b>Unit tests</b><br/>QuickChat.Tests.Unit"]
    E["<b>Integration tests</b><br/>QuickChat.Tests.Integration"]

    A --> B --> C
    C --> D
    C --> E

    style A fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    style B fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    style C fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style D fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style E fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
```

The workflow restores and builds the solution, runs unit tests, and runs integration tests against an ephemeral SQL Server service. Container-image automation will be added with the Dockerfile in a later phase.


---

## 🛠️ Technology Stack

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph TD
    subgraph Frontend["BROWSER CLIENT"]
        HTML["<b>HTML + CSS</b><br/>vanilla JavaScript"]
        SignalRClient["<b>SignalR client</b><br/>WebSocket transport"]
    end

    subgraph Backend["BACKEND"]
        DotNet["<b>.NET 10</b><br/>ASP.NET Core Web API"]
        SignalR["<b>SignalR</b><br/>real-time hub"]
        Identity["<b>Identity + JWT</b><br/>users and authentication"]
        RateLimiting["<b>Rate Limiting</b><br/>API protection"]
    end

    subgraph Database["DATA"]
        EF["<b>EF Core 10</b><br/>SQL Server provider"]
        SQL["<b>SQL Server</b><br/>persistent storage"]
        Redis["<b>Redis</b><br/>configured; not used by application features yet"]
    end

    subgraph AI["AI"]
        Ollama["<b>Ollama</b><br/>llama3.2:3b"]
    end

    subgraph DevOps["TEST AND AUTOMATION"]
        Tests["<b>xUnit</b><br/>unit + integration tests"]
        GitHub["<b>GitHub Actions</b><br/>build and test"]
    end

    HTML --> SignalRClient --> SignalR
    HTML --> DotNet
    DotNet --> SignalR
    DotNet --> Identity
    DotNet --> RateLimiting
    DotNet --> EF
    EF --> SQL
    DotNet --> Ollama
    GitHub --> Tests

    classDef frontend fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef backend fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef database fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef ai fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    classDef devops fill:#4a1d2b,stroke:#fb7185,stroke-width:2px,color:#f8fafc

    class HTML,SignalRClient frontend
    class DotNet,SignalR,Identity,RateLimiting backend
    class SQL,EF,Redis database
    class Ollama ai
    class Tests,GitHub devops
```

### Key Package Versions

| Component | Version in this repository |
|:---|:---|
| .NET target framework | `net10.0` |
| ASP.NET Core / EF Core packages | `10.0.9` |
| Scalar.AspNetCore | `2.16.11` |
| xUnit | `2.9.x` |
| Testcontainers.MsSql | `4.13.0` |
| Microsoft.Extensions.Caching.StackExchangeRedis | `10.0.11` |

---

## ⚡ Performance Metrics

### Load-Test Profile

The repository includes [`performance-tests/load-test.js`](performance-tests/load-test.js). It defines a k6 workload and acceptance thresholds; it does **not** contain committed benchmark results.

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
flowchart TD
    A["<b>Ramp up</b><br/>10 virtual users · 30 seconds"]
    B["<b>Sustain</b><br/>20 virtual users · 1 minute"]
    C["<b>Peak</b><br/>50 virtual users · 1 minute"]
    D["<b>Ramp down</b><br/>0 virtual users · 30 seconds"]
    E["<b>Acceptance thresholds</b><br/>p95 &lt; 500 ms · failures &lt; 1%"]

    A --> B --> C --> D --> E

    style A fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    style B fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style C fill:#4a3808,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    style D fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    style E fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
```

### Performance Optimization Techniques

| Technique | Implementation | Impact |
|:---|:---|:---|
| **Asynchronous I/O** | EF Core, SignalR, and Ollama calls use async APIs | Avoids blocking request threads |
| **Connection pooling** | SQL Server provider defaults | Reuses database connections |
| **JSON serialization** | ASP.NET Core defaults and `System.Text.Json` | Built-in JSON handling |
| **Targeted broadcast** | `Clients.OthersInGroup` | Avoids echoing a group event to the sender |
| **Redis caching infrastructure** | Distributed cache and an `ICacheService` implementation are present, but no application feature currently consumes them | No measured application impact yet |
| **SQL index migration** | Defines `(RoomId, SentAt)`, `(UserId, RoomId)`, and `(RoomId, UserId, SentAt)` indexes | Requires migration review and before/after measurements |
| **Rate limiting** | Fixed-window global and AI endpoint limits | Bounds request volume; no uptime claim is implied |

No benchmark results are committed. The README therefore does not claim percentage improvements from Redis or the new indexes.

---

## 🎓 What You'll Learn

### Learning Path

| Module | Topics Covered | Hours |
|:---|:---|:---|
| **Module 1: Core .NET 10 API** | RESTful API design, Dependency Injection, Middleware | 8 hrs |
| **Module 2: Authentication** | JWT, Multiple Claim Support, ASP.NET Core Identity | 6 hrs |
| **Module 3: Real-time Communication** | SignalR, WebSockets, Groups, Broadcasting | 5 hrs |
| **Module 4: AI Integration** | Local LLM integration, prompt design, Ollama | 4 hrs |
| **Module 5: Database Design** | EF Core, SQL Server, Migrations, Indexing | 5 hrs |
| **Module 6: Testing** | xUnit, Integration Tests, Mocking, Test Coverage | 4 hrs |
| **Module 7: Automation** | GitHub Actions build and test workflow | 3 hrs |
| **Module 8: Documentation** | OpenAPI, Scalar, README Writing | 3 hrs |
| **Module 9: Production Readiness** | Rate limiting plus planned caching and security hardening | 3 hrs |

The time required depends on your .NET, SQL Server, SignalR, and Ollama experience.

### Skill Progression

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph LR
    A["👶 Beginner"] --> B["📘 Basic .NET"]
    B --> C["🚀 QuickChat"]
    C --> D["🧠 Advanced .NET + AI"]
    D --> E["👨‍💻 Expert/Architect"]

    style A fill:#4a1d2b,stroke:#fb7185,stroke-width:2px,color:#f8fafc
    style B fill:#4a3808,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    style C fill:#1e3a5f,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    style D fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style E fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
```

### Skills You'll Master

| Skill Category | Specific Skills |
|:---|:---|
| **Backend Development** | ASP.NET Core controllers, dependency injection, layered projects |
| **Real-time Systems** | WebSockets, SignalR, Event-driven Design |
| **Security** | JWT Authentication, Multiple Claim Resolution, Identity |
| **AI/ML Integration** | LLM APIs, Prompt Engineering |
| **Database** | ORM, SQL, Performance Tuning, Caching |
| **Testing** | Unit, Integration, Mocking |
| **Automation** | GitHub Actions build and test workflow |
| **Production Readiness** | Implemented rate limiting; caching, security headers, deployment, and observability remain in progress |

---

## 🗄️ Database Schema

### Identity tables

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
erDiagram
    AspNetUsers {
        int Id PK
        string UserName
        string Email
        string DisplayName
        datetime CreatedAt
        bit IsOnline
    }

    AspNetRoles {
        int Id PK
        string Name
        string NormalizedName
    }

    AspNetUserRoles {
        int UserId PK
        int RoleId PK
    }

    AspNetUsers ||--o{ AspNetUserRoles : "has"
    AspNetRoles ||--o{ AspNetUserRoles : "has"
```

### Chat-domain tables

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
erDiagram
    AspNetUsers {
        int Id PK
        string UserName
        string DisplayName
    }

    Rooms {
        int Id PK
        string Name
        string Description
        datetime CreatedAt
        int CreatedByUserId FK
        bit IsPrivate
    }

    Messages {
        int Id PK
        string Content
        datetime SentAt
        int UserId FK
        int RoomId FK
        bit IsDeleted
    }

    UserRooms {
        int UserId PK
        int RoomId PK
        datetime JoinedAt
        datetime LastReadAt
    }

    AspNetUsers ||--o{ Rooms : "creates"
    AspNetUsers ||--o{ UserRooms : "joins"
    Rooms ||--o{ UserRooms : "has members"
    AspNetUsers ||--o{ Messages : "sends"
    Rooms ||--o{ Messages : "contains"
```

### Table Descriptions

| Table | Purpose | Key Fields |
|:---|:---|:---|
| **AspNetUsers** | User accounts | Id, UserName, Email, DisplayName, CreatedAt |
| **AspNetRoles** | User roles | Id, Name, NormalizedName |
| **AspNetUserRoles** | User-Role mapping | UserId, RoleId |
| **Rooms** | Chat rooms | Id, Name, CreatedByUserId, IsPrivate |
| **Messages** | Chat messages | Id, Content, SentAt, UserId, RoomId |
| **UserRooms** | User-Room membership | UserId, RoomId, JoinedAt, LastReadAt |

---

## 📡 API Endpoints

### Complete Endpoint Reference

<details>
<summary>Click to expand full API documentation</summary>

#### Authentication

| Method | Endpoint | Description | Auth | Request | Response |
|:---|:---|:---|:---:|:---|:---|
| `POST` | `/api/Auth/register` | Register new user | ❌ | `{ username, email, displayName, password }` | `{ message }` |
| `POST` | `/api/Auth/login` | Login and get token | ❌ | `{ username, password }` | `{ token }` |

#### Messages

| Method | Endpoint | Description | Auth | Request | Response |
|:---|:---|:---|:---:|:---|:---|
| `GET` | `/api/Messages/room/{roomId}` | Get paginated message history | ✅ | `roomId` (path), `page`, `pageSize` (query) | `{ data, pagination }` |

Message delivery is not an HTTP controller action. Authenticated clients connect to `/chathub` and invoke `SendMessage(roomId, content)`.

| SignalR method | Purpose | Result |
|:---|:---|:---|
| `JoinRoom(roomId)` | Join the connection to a room group | `JoinedRoom` event |
| `LeaveRoom(roomId)` | Leave the active room group | `LeftRoom` event |
| `SendMessage(roomId, content)` | Persist and broadcast a message | Saved message object |

#### Rooms

| Method | Endpoint | Description | Auth | Request | Response |
|:---|:---|:---|:---:|:---|:---|
| `GET` | `/api/Rooms` | Get all rooms the user is a member of | ✅ | - | `[ { id, name, description, isPrivate, createdAt, memberCount, createdByUser } ]` |
| `POST` | `/api/Rooms` | Create a new room | ✅ | `{ name, description, isPrivate }` | `{ id, name, description, isPrivate, createdAt, createdByUserId, memberCount }` |
| `GET` | `/api/Rooms/{id}` | Get a specific room by ID | ✅ | `id` (path) | `{ id, name, description, isPrivate, createdAt, memberCount, createdByUser, isMember }` |
| `POST` | `/api/Rooms/{roomId}/join` | Join a room | ✅ | `roomId` (path) | `{ message }` |
| `POST` | `/api/Rooms/{roomId}/leave` | Leave a room | ✅ | `roomId` (path) | `{ message }` |

#### AI

| Method | Endpoint | Description | Auth | Request | Response |
|:---|:---|:---|:---:|:---|:---|
| `POST` | `/api/Ai/smartreply` | Get smart reply | ✅ | `{ message }` | `{ reply }` |

#### Health

| Method | Endpoint | Description | Auth | Request | Response |
|:---|:---|:---|:---:|:---|:---|
| `GET` | `/api/health` | Basic health check | ❌ | - | `{ status, timestamp, version }` |
| `GET` | `/api/health/detailed` | Detailed health | ❌ | - | `{ status, timestamp, version, database }` |
| `GET` | `/` | API info | ❌ | - | `{ name, version, documentation, endpoints }` |

</details>

### Example Requests

```bash
# Register User
curl -X POST http://localhost:5009/api/Auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","email":"alice@example.com","displayName":"Alice","password":"Password123!"}'

# Login
curl -X POST http://localhost:5009/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","password":"Password123!"}'

# Create a Room
curl -X POST http://localhost:5009/api/Rooms \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{"name":"Gaming","description":"Video games discussion","isPrivate":false}'

# Get All Rooms
curl -X GET http://localhost:5009/api/Rooms \
  -H "Authorization: Bearer YOUR_TOKEN"

# Get Message History
curl -X GET "http://localhost:5009/api/Messages/room/1?page=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN"

# Get Smart Reply
curl -X POST http://localhost:5009/api/Ai/smartreply \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{"message":"Hello, how are you?"}'
```

---

## 🤖 AI Integration

### Smart Reply Flow

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph LR
    A["👤 User sends message"] --> B["⚙️ API processes request"]
    B --> C["🧠 AI Model generates response"]
    C --> D["💡 User receives suggestion"]

    style A fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    style B fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    style C fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    style D fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
```

### Current AI Configuration

The current implementation uses one local provider:

| Setting | Current value |
|:---|:---|
| Provider | Ollama |
| Ollama URL | `http://localhost:11434/api/generate` |
| Model | `llama3.2:3b` |
| HTTP timeout | 30 seconds |
| QuickChat route | `POST /api/ai/smartreply` (JWT required) |

These values are currently defined in `OllamaAiService`; provider selection through configuration is not implemented yet.

---

## 🔐 Security Features

### JWT Claim Resolution

QuickChat's authentication system is designed to handle **multiple JWT claim formats** for maximum compatibility:

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph TD
    subgraph Claims["SUPPORTED CLAIM INPUTS"]
        C1["<b>Numeric ID claims</b><br/>NameIdentifier · nameid · userId"]
        C2["<b>Username claims</b><br/>sub · name · unique_name"]
    end

    subgraph Resolution["RESOLUTION"]
        R1["Parse numeric database ID"]
        R2["Query AspNetUsers<br/>by username"]
    end

    C1 --> R1
    C2 --> R2
    R1 --> Success["✅ User Authenticated"]
    R2 --> Success

    style Success fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    style Claims fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    style Resolution fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
```

### Security Layers

```mermaid
%%{init: {"theme":"base","flowchart":{"htmlLabels":true,"nodeSpacing":42,"rankSpacing":52,"curve":"basis","padding":18},"sequence":{"diagramMarginX":40,"diagramMarginY":24,"actorMargin":52,"messageMargin":32},"themeVariables":{"background":"#0f172a","mainBkg":"#172554","primaryColor":"#1e3a5f","primaryTextColor":"#f8fafc","primaryBorderColor":"#60a5fa","secondaryColor":"#3b2452","tertiaryColor":"#183c2a","lineColor":"#94a3b8","textColor":"#f8fafc","fontFamily":"Inter,Segoe UI,sans-serif","fontSize":"17px","clusterBkg":"#111827","clusterBorder":"#475569","edgeLabelBackground":"#0f172a","actorBkg":"#1e293b","actorBorder":"#60a5fa","actorTextColor":"#f8fafc","signalColor":"#cbd5e1","signalTextColor":"#f8fafc","noteBkgColor":"#422006","noteBorderColor":"#fbbf24","noteTextColor":"#fef3c7"}}}%%
graph TD
    subgraph Transport["🔒 Transport Security"]
        T1["HTTPS redirection"]
        T2["SignalR access token handling"]
    end

    subgraph Auth["🔑 Authentication"]
        A1["JWT bearer validation"]
        A2["Multiple user-claim formats"]
        A3["ASP.NET Core Identity"]
        A4["Identity password hashing"]
    end

    subgraph AuthZ["🔐 Authorization"]
        Z1["Authorize protected controllers"]
        Z2["Authorize protected ChatHub"]
    end

    subgraph Request["🛡️ Request Security"]
        R1["Controller input checks"]
        R2["Environment-specific CORS policy"]
    end

    subgraph Monitor["📊 Monitoring"]
        M1["ILogger diagnostics"]
        M2["Basic health endpoint"]
        M3["Database health endpoint"]
    end

    Transport --> Auth --> AuthZ --> Request --> Monitor

    classDef transport fill:#19324d,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef auth fill:#3b2452,stroke:#c084fc,stroke-width:2px,color:#f8fafc
    classDef authz fill:#183c2a,stroke:#4ade80,stroke-width:2px,color:#f8fafc
    classDef request fill:#4a2b12,stroke:#fb923c,stroke-width:2px,color:#f8fafc
    classDef monitor fill:#4a1d2b,stroke:#fb7185,stroke-width:2px,color:#f8fafc

    class T1,T2 transport
    class A1,A2,A3,A4 auth
    class Z1,Z2 authz
    class R1,R2 request
    class M1,M2,M3 monitor
```

---

## 📋 Prerequisites

### Required Software

| Software | Version | Purpose | Install Link |
|:---|:---|:---|:---|
| .NET SDK | 10.0 | Build and run | [Download](https://dotnet.microsoft.com/download) |
| SQL Server | 2022+ | Database | [Download](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| Ollama | Latest | AI model | [Download](https://ollama.com) |
| Git | Latest | Version control | [Download](https://git-scm.com) |

### Optional Tools

| Tool | Purpose | Install Link |
|:---|:---|:---|
| Postman | API testing | [Download](https://postman.com) |
| VS Code | Code editor | [Download](https://code.visualstudio.com) |
| Visual Studio 2026 | Full IDE | [Download](https://visualstudio.microsoft.com) |
| Redis | Current stable release | Cache backend for the in-progress caching integration | [Download](https://redis.io/downloads/) |

---

## 🚀 Implementation Guide

### Step 1: Clone Repository

```bash
git clone https://github.com/kupiMZS/QuickChat.git
cd QuickChat
```

### Step 2: Restore Packages

```bash
dotnet restore
```

### Step 3: Configure Local Secrets

The committed `appsettings.json` intentionally leaves the SQL Server connection strings and JWT signing key empty. Configure development values with .NET User Secrets:

```bash
dotnet user-secrets set --project QuickChat.Api \
  "ConnectionStrings:DefaultConnection" \
  "Server=localhost;Database=QuickChatDb;User Id=sa;Password=YourPassword;Trusted_Connection=false;Encrypt=false;TrustServerCertificate=true;"

dotnet user-secrets set --project QuickChat.Api \
  "JwtSettings:SecretKey" \
  "ReplaceThisWithARandomSecretAtLeast32CharactersLong"
```

Integration tests configure their own database connection through the test environment. Never commit real credentials or signing keys.

### Step 4: Apply Migrations

```bash
# Install EF Core tools
dotnet tool install --global dotnet-ef

# Apply the migrations
dotnet ef database update --project QuickChat.Infrastructure --startup-project QuickChat.Api
```

The `AddPerformanceIndexes` migration defines three additional indexes, but it has not yet been accompanied by committed before/after query plans or benchmark results. Review redundant indexes before treating this work as complete.

The application currently calls `Database.EnsureCreated()` at startup. For a migration-driven production workflow, replace that behavior with an explicit, tested migration strategy; `EnsureCreated()` is not a substitute for applying migrations.

### Step 5: Set Up AI

```bash
# Install Ollama
curl -fsSL https://ollama.com/install.sh | sh

# Pull the model
ollama pull llama3.2:3b

# Start Ollama
ollama serve
```

### Step 6: Redis Status

The Redis client, `ICacheService`, and `CachedMessageService` are registered. Current controllers and `ChatHub` still query EF Core directly, and cache invalidation is not wired into message writes. Redis is therefore optional for the currently exposed application behavior and should not yet be presented as an active performance optimization.

---

## 🏃 Running the Project

### Development Mode

```bash
# Navigate to API project
cd QuickChat.Api

# Run the application
dotnet run

# Access API documentation
# Open http://localhost:5009/scalar
```

### Local HTTPS Profile

```bash
# Build the project in Release configuration
dotnet build -c Release

# Run with HTTPS
dotnet run --launch-profile https

# Access API documentation
# Open https://localhost:7092/scalar
```

---

## 🧪 Testing

### Run All Tests

```bash
dotnet test
```

### Tests Defined in Source

| Test Category | Number of Tests | Status |
|:---|---:|:---|
| Unit Tests | 15 | Run with `dotnet test` |
| Integration Tests | 22 | Require the integration-test environment |
| Total | 37 | Counted from active `[Fact]` attributes |

Integration tests require an explicit SQL Server connection. For local development:

```bash
export TEST_DB_CONNECTION='Server=localhost;Database=QuickChatTestDb_Integration;User Id=sa;Password=YOUR_PASSWORD;Trusted_Connection=false;Encrypt=false;TrustServerCertificate=true;Connect Timeout=5;'
dotnet test
```

Do not commit a real SQL Server password. CI supplies an isolated, ephemeral test connection through its environment.

---

## 🐳 Deployment Status

Deployment artifacts are not yet included. Add and test a `Dockerfile`, environment-specific secret management, restricted production origins, and a deployment workflow before documenting production commands.

---

## 🐛 Troubleshooting

### Common Issues and Solutions

| Issue | Cause | Solution |
|:---|:---|:---|
| **Messages not appearing** | JWT claim mismatch | Ensure token contains `NameIdentifier` or `Sub` claim |
| **SignalR connection fails** | CORS or network issue | Check CORS configuration and network connectivity |
| **"Room not found" error** | Database has no rooms | Room 1 is auto-created on first join |
| **401 Unauthorized** | Invalid or expired token | Get a fresh token via login endpoint |
| **Messages only appear for sender** | Using `Clients.Group` instead of `Clients.OthersInGroup` | Fixed in latest version |
| **JoinRoom hangs** | User not authenticated | Check JWT token validity |
| **Debug panel not showing** | Browser cache | Hard refresh (`Ctrl+F5`) |
| **Room creation returns 401** | Token expired or invalid | Get a fresh token |

### SignalR Debugging

```bash
# Enable SignalR server-side logging
"Logging": {
  "LogLevel": {
    "Microsoft.AspNetCore.SignalR": "Debug"
  }
}
```

---

## 🤝 Contributing

### Development Process

1. **Fork** the repository
2. **Clone** your fork (replace the owner): `git clone https://github.com/YOUR_USERNAME/QuickChat.git`
3. **Create a branch**: `git checkout -b feature/your-feature`
4. **Make changes** with tests
5. **Commit**: `git commit -m 'Add: your feature'`
6. **Push**: `git push origin feature/your-feature`
7. **Open Pull Request** to `main` branch

### Coding Standards

| Aspect | Standard |
|:---|:---|
| Language | C# with the .NET 10 SDK defaults |
| Formatting | Follow .NET default |
| Comments | XML documentation for public APIs |
| Tests | xUnit + FluentAssertions |
| Architecture | Layered API, Core, and Infrastructure projects |

---

## 📚 Resources & Further Reading

### Official Documentation

- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [SignalR Documentation](https://learn.microsoft.com/en-us/aspnet/core/signalr/)
- [EF Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Scalar Documentation](https://scalar.com/docs)
- [Ollama Documentation](https://ollama.com/docs)

## ❓ FAQ

<details>
<summary>Why did you choose .NET 10?</summary>
.NET 10 offers the latest features, best performance, and long-term support for enterprise applications.
</details>

<details>
<summary>Can I use this in production?</summary>
Treat the current repository as a development project. Rate limiting is implemented and non-development environments select a restricted CORS policy, but its origins are placeholders. Before production, replace those origins, add response-security headers, make rate-limit configuration authoritative, add deployment artifacts and observability, and validate the application and load-test thresholds in the target environment. Production secrets should come from a managed secret store; .NET User Secrets are for local development only.
</details>

<details>
<summary>How do I add a frontend?</summary>
Build a React, Angular, or Vue app that consumes the REST API and SignalR hub.
</details>

<details>
<summary>Can I use a different AI provider?</summary>
Yes! Implement the `IAiService` interface for any AI provider.
</details>

<details>
<summary>Is this project free to use?</summary>
Yes. QuickChat is distributed under the MIT License; see [`LICENSE`](LICENSE) for its terms.
</details>

<details>
<summary>Why aren't my messages appearing?</summary>
Check that your JWT token contains the correct claims. Use the updated `GetUserIdAsync()` method that supports multiple claim formats.
</details>

<details>
<summary>What's the difference between Clients.Group and Clients.OthersInGroup?</summary>
`Clients.Group` broadcasts to everyone including the sender. `Clients.OthersInGroup` excludes the sender, which is more efficient for real-time chat.
</details>

<details>
<summary>How do I create a room?</summary>
Send a `POST` request to `/api/Rooms` with `{ "name": "Room Name", "description": "Optional", "isPrivate": false }` and your JWT token.
</details>

<details>
<summary>How do I get message history?</summary>
Send a `GET` request to `/api/Messages/room/{roomId}?page=1&pageSize=10` with your JWT token.
</details>

---

## 📄 License

QuickChat is available under the [MIT License](LICENSE).

---

## 📞 Support & Resources

| Resource | Link |
|:---|:---|
| **Repository** | [kupiMZS/QuickChat](https://github.com/kupiMZS/QuickChat) |
| **Issues** | [GitHub Issues](https://github.com/kupiMZS/QuickChat/issues) |

---

<div align="center">

### ⭐ Show Your Support

If you found this project helpful, please give it a ⭐ on GitHub!

### Built with ASP.NET Core, SignalR, SQL Server, and Ollama

</div>
