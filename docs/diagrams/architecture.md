# VIỆC NHANH - SYSTEM ARCHITECTURE DIAGRAM

This document visualizes the overall system architecture following Clean Architecture principles with ASP.NET Core.

---

## High-Level Architecture

```mermaid
graph TB
    subgraph external [External Actors]
        JobSeeker[Job Seeker Browser]
        Employer[Employer Browser]
        Staff[Staff Browser]
        Admin[Admin Browser]
        Mobile[Mobile Devices]
    end
    
    subgraph cdn [Content Delivery]
        CDN[CDN / Static Assets]
        CloudStorage[Azure Blob / S3]
    end
    
    subgraph loadbalancer [Load Balancing]
        LB[Load Balancer]
    end
    
    subgraph app1 [Application Server 1]
        API1[ASP.NET Core API]
        Razor1[Razor Pages]
    end
    
    subgraph app2 [Application Server 2]
        API2[ASP.NET Core API]
        Razor2[Razor Pages]
    end
    
    subgraph cache [Caching Layer]
        Redis[(Redis Cache)]
    end
    
    subgraph database [Data Layer]
        MySQL[(MySQL 8.0)]
        ReadReplica[(MySQL Read Replica)]
    end
    
    subgraph queue [Background Jobs]
        Hangfire[Hangfire Server]
        JobQueue[Job Queue]
    end
    
    subgraph external_services [External Services]
        Email[SendGrid Email]
        SMS[Twilio / VNPT SMS]
        Push[Firebase FCM]
        Maps[Google Maps API]
        VNPay[VNPay Gateway]
        Momo[Momo Gateway]
        ZaloPay[ZaloPay Gateway]
    end
    
    subgraph monitoring [Monitoring & Logging]
        AppInsights[Application Insights]
        Logs[Centralized Logging]
    end
    
    JobSeeker --> CDN
    Employer --> CDN
    Staff --> CDN
    Admin --> CDN
    Mobile --> CDN
    
    JobSeeker --> LB
    Employer --> LB
    Staff --> LB
    Admin --> LB
    Mobile --> LB
    
    LB --> API1
    LB --> Razor1
    LB --> API2
    LB --> Razor2
    
    API1 --> Redis
    API2 --> Redis
    Razor1 --> Redis
    Razor2 --> Redis
    
    API1 --> MySQL
    API2 --> MySQL
    API1 --> ReadReplica
    API2 --> ReadReplica
    
    API1 --> JobQueue
    API2 --> JobQueue
    Hangfire --> JobQueue
    Hangfire --> MySQL
    
    API1 --> CloudStorage
    API2 --> CloudStorage
    
    API1 --> Email
    API1 --> SMS
    API1 --> Push
    API1 --> Maps
    API1 --> VNPay
    API1 --> Momo
    API1 --> ZaloPay
    
    API2 --> Email
    API2 --> SMS
    API2 --> Push
    API2 --> Maps
    API2 --> VNPay
    API2 --> Momo
    API2 --> ZaloPay
    
    API1 --> AppInsights
    API2 --> AppInsights
    API1 --> Logs
    API2 --> Logs
    Hangfire --> Logs
```

---

## Clean Architecture Layers

```mermaid
graph TB
    subgraph presentation [Presentation Layer ViecNhanh.API]
        Controllers[API Controllers]
        RazorPages[Razor Pages]
        Middleware[Middleware Pipeline]
        Filters[Filters & Attributes]
        SignalR[SignalR Hubs]
    end
    
    subgraph application [Application Layer ViecNhanh.Application]
        direction TB
        Features[Features CQRS]
        Commands[Commands]
        Queries[Queries]
        Handlers[Handlers]
        DTOs[DTOs]
        Validators[FluentValidation]
        Interfaces[Repository Interfaces]
    end
    
    subgraph domain [Domain Layer ViecNhanh.Domain]
        direction TB
        Entities[Domain Entities]
        ValueObjects[Value Objects]
        Enums[Enumerations]
        DomainEvents[Domain Events]
        Specifications[Specifications]
    end
    
    subgraph infrastructure [Infrastructure Layer ViecNhanh.Infrastructure]
        direction TB
        DbContext[EF Core DbContext]
        Repositories[Repositories]
        SecurityServices[Security Services]
        ExternalServices[External Services]
        BackgroundJobs[Background Jobs]
    end
    
    subgraph data [Data & External]
        MySQL[(MySQL Database)]
        Redis[(Redis)]
        ThirdParty[3rd Party APIs]
        FileStorage[Cloud Storage]
    end
    
    Controllers --> Features
    RazorPages --> Features
    SignalR --> Features
    
    Features --> Commands
    Features --> Queries
    Commands --> Handlers
    Queries --> Handlers
    Handlers --> Interfaces
    Handlers --> DTOs
    Validators --> DTOs
    
    Interfaces --> Entities
    DTOs --> Entities
    
    Entities --> ValueObjects
    Entities --> Enums
    
    Interfaces -.implements.-> Repositories
    Repositories --> DbContext
    Repositories --> Entities
    
    Handlers --> SecurityServices
    Handlers --> ExternalServices
    
    DbContext --> MySQL
    Repositories --> Redis
    ExternalServices --> ThirdParty
    ExternalServices --> FileStorage
    BackgroundJobs --> MySQL
```

---

## Request Flow Architecture

```mermaid
sequenceDiagram
    participant Client as Client Browser
    participant LB as Load Balancer
    participant API as ASP.NET Core API
    participant Middleware as Middleware
    participant Controller as Controller
    participant Mediator as MediatR
    participant Handler as Command Handler
    participant Repo as Repository
    participant Cache as Redis
    participant DB as MySQL
    participant BgJob as Hangfire
    
    Client->>LB: HTTPS Request
    LB->>API: Forward Request
    
    API->>Middleware: Request Pipeline
    Middleware->>Middleware: Auth (JWT)
    Middleware->>Middleware: Rate Limiting
    Middleware->>Middleware: Logging
    
    Middleware->>Controller: Validated Request
    Controller->>Controller: Model Validation
    Controller->>Mediator: Send Command
    
    Mediator->>Handler: Execute Command
    
    Handler->>Cache: Check Cache
    alt Cache Hit
        Cache-->>Handler: Return Cached Data
    else Cache Miss
        Handler->>Repo: Query Data
        Repo->>DB: SQL Query
        DB-->>Repo: Result Set
        Repo-->>Handler: Domain Entities
        Handler->>Cache: Update Cache
    end
    
    Handler->>Repo: Save Changes
    Repo->>DB: Execute Transaction
    
    Handler->>BgJob: Enqueue Background Task
    
    Handler-->>Mediator: Command Result
    Mediator-->>Controller: Result DTO
    Controller-->>API: HTTP Response
    API-->>LB: Response
    LB-->>Client: JSON / HTML
    
    Note over BgJob: Process async in background
    BgJob->>DB: Update data
```

---

## Clean Architecture Dependency Rules

```mermaid
graph LR
    API[ViecNhanh.API]
    App[ViecNhanh.Application]
    Domain[ViecNhanh.Domain]
    Infra[ViecNhanh.Infrastructure]
    
    API -->|depends on| App
    API -->|depends on| Infra
    App -->|depends on| Domain
    Infra -->|depends on| App
    Infra -->|depends on| Domain
    
    Domain -.->|NO dependencies| External[External Libraries]
    
    style Domain fill:#90EE90
    style API fill:#87CEEB
    style App fill:#FFB6C1
    style Infra fill:#DDA0DD
```

**Key Rules:**
1. **Domain Layer** has ZERO external dependencies
2. **Application Layer** depends ONLY on Domain
3. **Infrastructure Layer** implements interfaces from Application
4. **API Layer** orchestrates, no business logic
5. All dependencies point INWARD toward Domain

---

## Technology Stack by Layer

```mermaid
graph TB
    subgraph layer1 [API Layer]
        tech1[ASP.NET Core 8<br/>Razor Pages<br/>SignalR<br/>Swagger]
    end
    
    subgraph layer2 [Application Layer]
        tech2[MediatR<br/>FluentValidation<br/>AutoMapper<br/>CQRS Pattern]
    end
    
    subgraph layer3 [Domain Layer]
        tech3[C# 12<br/>Pure Classes<br/>Business Rules<br/>No Dependencies]
    end
    
    subgraph layer4 [Infrastructure Layer]
        tech4[EF Core 8<br/>Dapper<br/>JWT<br/>BCrypt<br/>Hangfire]
    end
    
    subgraph external [External]
        tech5[MySQL 8.0<br/>Redis 7<br/>Azure Blob<br/>SendGrid<br/>Firebase]
    end
    
    layer1 --> layer2
    layer2 --> layer3
    layer4 --> layer2
    layer4 --> layer3
    layer4 --> external
```

---

## Security Architecture

```mermaid
graph TB
    subgraph internet [Internet]
        Attacker[Potential Attacker]
        LegitUser[Legitimate User]
    end
    
    subgraph waf [Web Application Firewall]
        WAF[Azure WAF / CloudFlare]
    end
    
    subgraph security [Security Layers]
        HTTPS[HTTPS TLS 1.3]
        RateLimit[Rate Limiting]
        CORS[CORS Policy]
        CSP[Content Security Policy]
    end
    
    subgraph auth [Authentication]
        JWT[JWT RS256]
        RefreshToken[Refresh Token Rotation]
        OTP[OTP 2FA]
    end
    
    subgraph encryption [Data Protection]
        PasswordHash[BCrypt Password Hash]
        DataEncryption[Field Encryption SHA-256]
        DBEncryption[DB Encryption at Rest]
    end
    
    subgraph monitoring [Threat Detection]
        LoginAttempts[Failed Login Tracking]
        AuditLogs[Audit Logging]
        Alerts[Security Alerts]
    end
    
    Attacker --> WAF
    LegitUser --> WAF
    
    WAF --> HTTPS
    HTTPS --> RateLimit
    RateLimit --> CORS
    CORS --> CSP
    
    CSP --> JWT
    JWT --> RefreshToken
    RefreshToken --> OTP
    
    OTP --> PasswordHash
    PasswordHash --> DataEncryption
    DataEncryption --> DBEncryption
    
    DBEncryption --> LoginAttempts
    LoginAttempts --> AuditLogs
    AuditLogs --> Alerts
```

---

## Data Flow Architecture

```mermaid
graph LR
    subgraph write [Write Operations]
        WriteAPI[Write API]
        WriteDB[(MySQL Primary)]
    end
    
    subgraph read [Read Operations]
        ReadAPI[Read API]
        RedisCache[(Redis Cache)]
        ReadReplica[(MySQL Replica)]
    end
    
    subgraph sync [Replication]
        Replication[Binary Log Replication]
    end
    
    Client1[Create/Update Client] --> WriteAPI
    WriteAPI --> WriteDB
    WriteAPI --> RedisCache
    
    Client2[Read Client] --> ReadAPI
    ReadAPI --> RedisCache
    
    RedisCache -.cache miss.-> ReadReplica
    
    WriteDB --> Replication
    Replication --> ReadReplica
    
    WriteDB -.invalidate cache.-> RedisCache
```

**Strategy:**
- **Writes:** Go to Primary MySQL, invalidate cache
- **Reads:** Check Redis first, fallback to Read Replica
- **Replication lag:** Acceptable for read queries (eventual consistency)

---

## Deployment Architecture (Azure)

```mermaid
graph TB
    subgraph azure [Azure Cloud]
        subgraph frontdoor [Azure Front Door]
            AFD[Front Door CDN + WAF]
        end
        
        subgraph appservices [App Services]
            AS1[App Service 1]
            AS2[App Service 2]
            AS3[App Service 3 - Hangfire]
        end
        
        subgraph data [Data Services]
            AzureMySQL[(Azure Database MySQL)]
            AzureRedis[(Azure Cache Redis)]
            AzureBlob[(Azure Blob Storage)]
        end
        
        subgraph monitoring_azure [Monitoring]
            AppInsights[Application Insights]
            LogAnalytics[Log Analytics]
        end
        
        subgraph keyvault [Secrets]
            KeyVault[Azure Key Vault]
        end
    end
    
    subgraph external_azure [External Services]
        SendGrid[SendGrid]
        Twilio[Twilio]
        Firebase[Firebase]
        VNPay[VNPay]
    end
    
    Internet --> AFD
    AFD --> AS1
    AFD --> AS2
    
    AS1 --> AzureRedis
    AS2 --> AzureRedis
    AS3 --> AzureRedis
    
    AS1 --> AzureMySQL
    AS2 --> AzureMySQL
    AS3 --> AzureMySQL
    
    AS1 --> AzureBlob
    AS2 --> AzureBlob
    
    AS1 --> KeyVault
    AS2 --> KeyVault
    AS3 --> KeyVault
    
    AS1 --> SendGrid
    AS1 --> Twilio
    AS1 --> Firebase
    AS1 --> VNPay
    
    AS1 --> AppInsights
    AS2 --> AppInsights
    AS3 --> AppInsights
    
    AppInsights --> LogAnalytics
```

---

## Scaling Strategy

```mermaid
graph TB
    subgraph horizontal [Horizontal Scaling]
        direction LR
        Instance1[App Instance 1]
        Instance2[App Instance 2]
        Instance3[App Instance N]
    end
    
    subgraph stateless [Stateless Design]
        NoSession[No In-Memory Session]
        RedisSession[Session in Redis]
        JWTStateless[JWT Stateless Auth]
    end
    
    subgraph autoscale [Auto-Scaling Rules]
        CPURule[CPU > 70% → Scale Out]
        MemRule[Memory > 80% → Scale Out]
        RequestRule[Requests > 1000/min → Scale Out]
    end
    
    subgraph database_scale [Database Scaling]
        Sharding[Future: Sharding by Region]
        ReadReplicas[Multiple Read Replicas]
        ConnectionPool[Connection Pooling]
    end
    
    horizontal --> stateless
    stateless --> autoscale
    autoscale --> database_scale
```

---

## Background Job Architecture

```mermaid
graph LR
    subgraph api [API Server]
        Controller[Controller]
    end
    
    subgraph queue [Job Queue]
        HangfireQueue[Hangfire Queue]
    end
    
    subgraph workers [Hangfire Workers]
        Worker1[Worker 1]
        Worker2[Worker 2]
    end
    
    subgraph jobs [Job Types]
        TrustScore[Recalculate Trust Score]
        SendEmail[Send Email Batch]
        SendSMS[Send SMS]
        FlashJobExpiry[Expire Flash Jobs]
        CleanupOldData[Cleanup Old Data]
    end
    
    Controller --> HangfireQueue
    
    HangfireQueue --> Worker1
    HangfireQueue --> Worker2
    
    Worker1 --> TrustScore
    Worker1 --> SendEmail
    Worker2 --> SendSMS
    Worker2 --> FlashJobExpiry
    Worker2 --> CleanupOldData
```

**Background Jobs:**
- **Trust Score Recalculation:** Nightly at 2 AM
- **Email Notifications:** Every 5 minutes, batch 100
- **SMS Notifications:** Real-time queue
- **Flash Job Expiry:** Every 10 minutes
- **Data Cleanup:** Weekly on Sunday 3 AM

---

## API Gateway Pattern (Future Enhancement)

```mermaid
graph TB
    Client[Clients]
    
    subgraph gateway [API Gateway Future]
        APIGateway[API Gateway<br/>Ocelot / YARP]
    end
    
    subgraph microservices [Potential Microservices]
        AuthService[Auth Service]
        JobService[Job Service]
        NotificationService[Notification Service]
        PaymentService[Payment Service]
    end
    
    Client --> APIGateway
    
    APIGateway --> AuthService
    APIGateway --> JobService
    APIGateway --> NotificationService
    APIGateway --> PaymentService
```

**Note:** Current architecture is **Monolithic** for MVP. Microservices migration planned for Phase 2 if scale requires.

---

## Summary

| Aspect | Technology / Pattern |
|--------|---------------------|
| **Architecture Style** | Clean Architecture, Monolithic (initially) |
| **Backend Framework** | ASP.NET Core 8, C# 12 |
| **Frontend** | Razor Pages, Bootstrap 5, jQuery, SignalR |
| **Database** | MySQL 8.0 with Read Replicas |
| **Caching** | Redis 7 (distributed cache) |
| **Background Jobs** | Hangfire |
| **Authentication** | JWT RS256 + Refresh Token Rotation |
| **File Storage** | Azure Blob Storage / AWS S3 |
| **CDN** | Azure Front Door / CloudFlare |
| **Monitoring** | Application Insights / CloudWatch |
| **Deployment** | Docker, Azure App Service / AWS ECS |
| **CI/CD** | GitHub Actions |
| **Scalability** | Horizontal (Stateless), Auto-scaling |

---

**Next Steps:**
1. Implement Domain Layer (pure C# classes)
2. Implement Application Layer (CQRS with MediatR)
3. Implement Infrastructure Layer (EF Core, services)
4. Implement API Layer (controllers, Razor Pages)
5. Setup CI/CD pipeline
6. Deploy to Azure/AWS

**Document Version:** 1.0  
**Last Updated:** January 5, 2026

