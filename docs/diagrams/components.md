# VIỆC NHANH - COMPONENT DIAGRAM

This document visualizes the component structure following Clean Architecture principles.

---

## Clean Architecture Layers Overview

```mermaid
graph TB
    subgraph API [ViecNhanh.API Presentation Layer]
        Controllers[Controllers]
        RazorPages[Razor Pages]
        Middleware[Middleware]
        Filters[Filters]
        SignalRHubs[SignalR Hubs]
    end
    
    subgraph Application [ViecNhanh.Application Use Case Layer]
        Features[Features CQRS]
        DTOs[DTOs]
        Interfaces[Interfaces]
        Validators[Validators]
        Exceptions[Exceptions]
    end
    
    subgraph Domain [ViecNhanh.Domain Business Logic Layer]
        Entities[Entities]
        ValueObjects[Value Objects]
        Enums[Enums]
        DomainInterfaces[Domain Interfaces]
    end
    
    subgraph Infrastructure [ViecNhanh.Infrastructure Technical Layer]
        Persistence[Persistence]
        Repositories[Repositories]
        Services[Services]
        ExternalAPIs[External APIs]
    end
    
    API --> Application
    Application --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
```

---

## Detailed Component Breakdown

### ViecNhanh.API Components

```mermaid
graph TB
    subgraph api_layer [ViecNhanh.API]
        direction TB
        
        subgraph controllers [Controllers]
            AuthController[AuthController]
            JobsController[JobsController]
            ApplicationsController[ApplicationsController]
            ReviewsController[ReviewsController]
            UsersController[UsersController]
            VerificationController[VerificationController]
            SubscriptionsController[SubscriptionsController]
            NotificationsController[NotificationsController]
            ReportsController[ReportsController]
            AdminController[AdminController]
            StaffController[StaffController]
        end
        
        subgraph razor [Razor Pages]
            AuthPages[Auth Pages]
            JobPages[Job Pages]
            ProfilePages[Profile Pages]
            EmployerPages[Employer Pages]
            StaffPages[Staff Pages]
            AdminPages[Admin Pages]
        end
        
        subgraph middleware [Middleware]
            ExceptionMiddleware[ExceptionMiddleware]
            LoggingMiddleware[LoggingMiddleware]
            RateLimitMiddleware[RateLimitMiddleware]
            AuthenticationMiddleware[AuthenticationMiddleware]
        end
        
        subgraph filters [Filters & Attributes]
            AuthorizeRoleAttribute[AuthorizeRoleAttribute]
            ValidateModelAttribute[ValidateModelAttribute]
            VerifiedOnlyAttribute[VerifiedOnlyAttribute]
        end
        
        subgraph signalr [SignalR Hubs]
            NotificationHub[NotificationHub]
        end
        
        subgraph config [Configuration]
            ProgramCS[Program.cs]
            Startup[Startup Configuration]
        end
    end
```

---

### ViecNhanh.Application Components

```mermaid
graph TB
    subgraph application_layer [ViecNhanh.Application]
        direction TB
        
        subgraph features [Features CQRS]
            direction LR
            
            subgraph auth_feat [Auth]
                RegisterCommand[RegisterCommand]
                LoginQuery[LoginQuery]
                VerifyEmailCommand[VerifyEmailCommand]
                RefreshTokenCommand[RefreshTokenCommand]
                ResetPasswordCommand[ResetPasswordCommand]
            end
            
            subgraph job_feat [Jobs]
                CreateJobCommand[CreateJobCommand]
                SearchJobsQuery[SearchJobsQuery]
                GetNearbyJobsQuery[GetNearbyJobsQuery]
                CreateFlashJobCommand[CreateFlashJobCommand]
                CloseJobCommand[CloseJobCommand]
            end
            
            subgraph app_feat [Applications]
                ApplyToJobCommand[ApplyToJobCommand]
                AcceptApplicationCommand[AcceptApplicationCommand]
                RejectApplicationCommand[RejectApplicationCommand]
                CompleteApplicationCommand[CompleteApplicationCommand]
            end
            
            subgraph review_feat [Reviews]
                CreateReviewCommand[CreateReviewCommand]
                GetUserReviewsQuery[GetUserReviewsQuery]
                ReportReviewCommand[ReportReviewCommand]
            end
            
            subgraph verification_feat [Verification]
                SubmitCCCDCommand[SubmitCCCDCommand]
                VerifyIdentityCommand[VerifyIdentityCommand]
                SubmitBusinessDocsCommand[SubmitBusinessDocsCommand]
                VerifyEmployerCommand[VerifyEmployerCommand]
            end
            
            subgraph subscription_feat [Subscription]
                GetAvailablePlansQuery[GetAvailablePlansQuery]
                SubscribeCommand[SubscribeCommand]
                CheckFeatureLimitQuery[CheckFeatureLimitQuery]
                TrackUsageCommand[TrackUsageCommand]
            end
            
            subgraph notification_feat [Notification]
                SendNotificationCommand[SendNotificationCommand]
                GetUserNotificationsQuery[GetUserNotificationsQuery]
                MarkAsReadCommand[MarkAsReadCommand]
            end
            
            subgraph report_feat [Report]
                CreateReportCommand[CreateReportCommand]
                GetReportsQuery[GetReportsQuery]
                ResolveReportCommand[ResolveReportCommand]
            end
        end
        
        subgraph dtos [DTOs]
            RequestDTOs[Request DTOs]
            ResponseDTOs[Response DTOs]
            MappingProfiles[AutoMapper Profiles]
        end
        
        subgraph interfaces [Interfaces]
            direction TB
            
            subgraph repo_interfaces [Repository Interfaces]
                IUserRepository[IUserRepository]
                IJobRepository[IJobRepository]
                IApplicationRepository[IApplicationRepository]
                IReviewRepository[IReviewRepository]
                ITrustScoreRepository[ITrustScoreRepository]
                ISubscriptionRepository[ISubscriptionRepository]
            end
            
            subgraph service_interfaces [Service Interfaces]
                IJwtService[IJwtService]
                IPasswordHasher[IPasswordHasher]
                IOtpService[IOtpService]
                IEmailService[IEmailService]
                ISmsService[ISmsService]
                IFileStorageService[IFileStorageService]
                IPaymentGatewayService[IPaymentGatewayService]
            end
        end
        
        subgraph validators [Validators]
            RegisterValidator[RegisterValidator]
            CreateJobValidator[CreateJobValidator]
            ApplyValidator[ApplyValidator]
        end
        
        subgraph exceptions [Custom Exceptions]
            NotFoundException[NotFoundException]
            ValidationException[ValidationException]
            UnauthorizedException[UnauthorizedException]
            BusinessRuleException[BusinessRuleException]
        end
        
        subgraph behaviors [Pipeline Behaviors]
            LoggingBehavior[LoggingBehavior]
            ValidationBehavior[ValidationBehavior]
            PerformanceBehavior[PerformanceBehavior]
        end
    end
```

---

### ViecNhanh.Domain Components

```mermaid
graph TB
    subgraph domain_layer [ViecNhanh.Domain]
        direction TB
        
        subgraph entities [Entities]
            direction LR
            
            subgraph user_entities [User Entities]
                User[User]
                UserHandle[UserHandle]
                JobSeekerProfile[JobSeekerProfile]
                EmployerProfile[EmployerProfile]
            end
            
            subgraph verification_entities [Verification Entities]
                CitizenIdentity[CitizenIdentity]
                CitizenIdentityDocument[CitizenIdentityDocument]
                EmployerRepresentative[EmployerRepresentative]
                EmployerVerificationDocument[EmployerVerificationDocument]
            end
            
            subgraph job_entities [Job Entities]
                Job[Job]
                JobCategory[JobCategory]
                JobMedia[JobMedia]
                Application[Application]
            end
            
            subgraph rating_entities [Rating & Trust]
                Review[Review]
                TrustScoreCache[TrustScoreCache]
            end
            
            subgraph notification_entities [Notifications]
                Notification[Notification]
                NotificationTemplate[NotificationTemplate]
            end
            
            subgraph subscription_entities [Subscription & Billing]
                Plan[Plan]
                FeatureDefinition[FeatureDefinition]
                PlanFeature[PlanFeature]
                Subscription[Subscription]
                SubscriptionUsage[SubscriptionUsage]
                BillingOrder[BillingOrder]
                BillingPayment[BillingPayment]
                Coupon[Coupon]
            end
            
            subgraph security_entities [Security]
                AuthRefreshToken[AuthRefreshToken]
                AuthOtp[AuthOtp]
                AuthLoginAttempt[AuthLoginAttempt]
                DeviceToken[DeviceToken]
            end
            
            subgraph moderation_entities [Moderation]
                Report[Report]
                ReportEvidence[ReportEvidence]
                AuditLog[AuditLog]
            end
        end
        
        subgraph value_objects [Value Objects]
            Address[Address]
            CCCDInfo[CCCDInfo]
            Location[Location]
            Money[Money]
            PhoneNumber[PhoneNumber]
        end
        
        subgraph enums [Enumerations]
            UserRole[UserRole]
            UserStatus[UserStatus]
            JobStatus[JobStatus]
            JobType[JobType]
            ApplicationStatus[ApplicationStatus]
            VerificationStatus[VerificationStatus]
            TrustLevel[TrustLevel]
            ReportStatus[ReportStatus]
            PaymentProvider[PaymentProvider]
        end
        
        subgraph common [Common]
            BaseEntity[BaseEntity]
            IAggregateRoot[IAggregateRoot]
            IHasTimestamps[IHasTimestamps]
            ISoftDelete[ISoftDelete]
        end
        
        subgraph domain_interfaces [Domain Interfaces]
            IDomainEventHandler[IDomainEventHandler]
            ISpecification[ISpecification]
        end
    end
```

---

### ViecNhanh.Infrastructure Components

```mermaid
graph TB
    subgraph infrastructure_layer [ViecNhanh.Infrastructure]
        direction TB
        
        subgraph persistence [Persistence]
            direction LR
            
            AppDbContext[AppDbContext]
            
            subgraph configurations [Entity Configurations]
                UserConfiguration[UserConfiguration]
                JobConfiguration[JobConfiguration]
                ApplicationConfiguration[ApplicationConfiguration]
                SubscriptionConfiguration[SubscriptionConfiguration]
            end
            
            subgraph seeds [Seed Data]
                JobCategoriesSeeder[JobCategoriesSeeder]
                SkillsSeeder[SkillsSeeder]
                NotificationTemplatesSeeder[NotificationTemplatesSeeder]
                FeatureDefinitionsSeeder[FeatureDefinitionsSeeder]
                PlansSeeder[PlansSeeder]
                AdminUserSeeder[AdminUserSeeder]
            end
        end
        
        subgraph repositories [Repositories]
            GenericRepository[GenericRepository T]
            UserRepository[UserRepository]
            JobRepository[JobRepository]
            ApplicationRepository[ApplicationRepository]
            ReviewRepository[ReviewRepository]
            TrustScoreRepository[TrustScoreRepository]
            SubscriptionRepository[SubscriptionRepository]
        end
        
        subgraph services [Services]
            direction LR
            
            subgraph security_services [Security Services]
                JwtService[JwtService]
                PasswordHasher[PasswordHasher]
                OtpService[OtpService]
                RefreshTokenService[RefreshTokenService]
            end
            
            subgraph business_services [Business Services]
                CCCDVerificationService[CCCDVerificationService]
                LocationService[LocationService]
                NotificationService[NotificationService]
                TrustScoreCalculationService[TrustScoreCalculationService]
                SubscriptionService[SubscriptionService]
            end
            
            subgraph external_services [External Services]
                FileStorageService[FileStorageService]
                EmailService[EmailService]
                SmsService[SmsService]
                PushNotificationService[PushNotificationService]
                PaymentGatewayService[PaymentGatewayService]
            end
        end
        
        subgraph background_jobs [Background Jobs]
            TrustScoreRecalculationJob[TrustScoreRecalculationJob]
            FlashJobExpiryJob[FlashJobExpiryJob]
            NotificationDispatchJob[NotificationDispatchJob]
            DataCleanupJob[DataCleanupJob]
        end
        
        subgraph di [Dependency Injection]
            DependencyInjection[DependencyInjection.cs]
            ServiceExtensions[Service Extensions]
        end
    end
```

---

## Component Dependencies

### API Layer Dependencies

```mermaid
graph LR
    Controllers --> MediatR[MediatR]
    Controllers --> Commands[Application Commands]
    Controllers --> Queries[Application Queries]
    RazorPages --> Commands
    RazorPages --> Queries
    Middleware --> IJwtService
    Filters --> IUserRepository
```

### Application Layer Dependencies

```mermaid
graph LR
    Commands --> Handlers[Command Handlers]
    Queries --> Handlers
    Handlers --> IRepositories[Repository Interfaces]
    Handlers --> IServices[Service Interfaces]
    Handlers --> DomainEntities[Domain Entities]
    Validators --> FluentValidation
    Behaviors --> MediatR
```

### Infrastructure Layer Dependencies

```mermaid
graph LR
    Repositories --> EFCore[EF Core]
    Repositories --> Dapper
    Repositories --> DomainEntities
    Services --> ExternalAPIs[External APIs]
    AppDbContext --> MySQL[(MySQL)]
    BackgroundJobs --> Hangfire
```

---

## Cross-Cutting Concerns

```mermaid
graph TB
    subgraph cross_cutting [Cross-Cutting Concerns]
        direction LR
        
        Logging[Logging Serilog]
        Caching[Caching Redis]
        ErrorHandling[Error Handling]
        Validation[Validation]
        Authorization[Authorization]
        RateLimiting[Rate Limiting]
    end
    
    API --> Logging
    API --> Caching
    API --> ErrorHandling
    Application --> Validation
    Application --> Authorization
    Infrastructure --> Caching
```

---

## Package Dependencies by Layer

### ViecNhanh.API
- Microsoft.AspNetCore.App (8.0)
- Swashbuckle.AspNetCore
- Microsoft.AspNetCore.SignalR
- MediatR.Extensions.Microsoft.DependencyInjection

### ViecNhanh.Application
- MediatR
- FluentValidation
- AutoMapper
- **Reference:** ViecNhanh.Domain

### ViecNhanh.Domain
- **NO external dependencies** (pure C#)

### ViecNhanh.Infrastructure
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Tools
- Pomelo.EntityFrameworkCore.MySql
- Dapper
- Hangfire
- StackExchange.Redis
- Azure.Storage.Blobs (or AWSSDK.S3)
- SendGrid
- Twilio
- FirebaseAdmin
- **Reference:** ViecNhanh.Application, ViecNhanh.Domain

---

## Testing Components

```mermaid
graph TB
    subgraph tests [ViecNhanh.Tests]
        direction TB
        
        subgraph unit_tests [Unit Tests]
            DomainTests[Domain Tests]
            ApplicationTests[Application Tests]
            ServiceTests[Service Tests]
        end
        
        subgraph integration_tests [Integration Tests]
            APITests[API Tests]
            DatabaseTests[Database Tests]
            ExternalServiceTests[External Service Tests]
        end
        
        subgraph test_utilities [Test Utilities]
            TestFixtures[Test Fixtures]
            MockFactories[Mock Factories]
            InMemoryDbContext[InMemory DbContext]
        end
    end
    
    unit_tests --> xUnit
    unit_tests --> Moq
    unit_tests --> FluentAssertions
    integration_tests --> WebApplicationFactory
    integration_tests --> Testcontainers
```

---

## Component Communication Patterns

### Request/Response (Synchronous)

```mermaid
sequenceDiagram
    participant Controller
    participant Mediator
    participant Handler
    participant Repository
    
    Controller->>Mediator: Send(Command)
    Mediator->>Handler: Handle(Command)
    Handler->>Repository: GetAsync(id)
    Repository-->>Handler: Entity
    Handler-->>Mediator: Result
    Mediator-->>Controller: Response
```

### Event-Driven (Asynchronous)

```mermaid
sequenceDiagram
    participant Service
    participant Queue
    participant BackgroundJob
    participant ExternalAPI
    
    Service->>Queue: Enqueue(Job)
    Queue->>BackgroundJob: Process(Job)
    BackgroundJob->>ExternalAPI: Call API
    ExternalAPI-->>BackgroundJob: Response
    BackgroundJob-->>Queue: Complete
```

---

## Summary

| Layer | Total Components | Key Responsibility |
|-------|-----------------|-------------------|
| **API** | 40+ | HTTP endpoints, UI, orchestration |
| **Application** | 60+ | Business workflows, CQRS |
| **Domain** | 50+ | Business rules, entities |
| **Infrastructure** | 40+ | Technical implementation |

**Total Components:** 190+

**Key Principles:**
1. Dependency Inversion (depend on abstractions)
2. Single Responsibility (one component, one job)
3. Separation of Concerns (clear layer boundaries)
4. Testability (easy to mock dependencies)
5. Maintainability (clear structure)

---

**Document Version:** 1.0  
**Last Updated:** January 5, 2026

