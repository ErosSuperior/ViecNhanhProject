---
name: Việc Nhanh Development Plan
overview: Plan chi tiết xây dựng platform Việc Nhanh từ Requirements/Diagrams đến Full Features với Razor Pages ASP.NET Core, chia thành 8 phases nhỏ có thể track được.
todos:
  - id: phase0-requirements
    content: Create REQUIREMENTS.md with Functional/Non-Functional requirements
    status: completed
  - id: phase0-er-diagram
    content: Generate ER Diagram in Mermaid (40+ tables)
    status: completed
  - id: phase0-architecture
    content: Generate System Architecture Diagram
    status: completed
  - id: phase0-use-cases
    content: Generate Use Case Diagrams for 4 actors
    status: in_progress
  - id: phase0-sequences
    content: Generate Sequence Diagrams for key flows
    status: pending
  - id: phase0-components
    content: Generate Component Diagram
    status: pending
  - id: phase0-api-spec
    content: Create API Specification document
    status: pending
  - id: phase1-solution-setup
    content: Create Clean Architecture solution structure
    status: pending
    dependencies:
      - phase0-requirements
  - id: phase1-domain-entities
    content: Implement 25+ Domain entities
    status: pending
    dependencies:
      - phase1-solution-setup
  - id: phase1-value-objects
    content: Implement Value Objects (Address, CCCDInfo, Location, Money)
    status: pending
    dependencies:
      - phase1-solution-setup
  - id: phase1-enums
    content: Implement 15+ Enum types
    status: pending
    dependencies:
      - phase1-solution-setup
  - id: phase2-dbcontext
    content: Configure EF Core DbContext with 40+ DbSets
    status: pending
    dependencies:
      - phase1-domain-entities
  - id: phase2-configurations
    content: Create 25+ Entity Configurations
    status: pending
    dependencies:
      - phase2-dbcontext
  - id: phase2-migrations
    content: Create EF migrations from exedatabase.sql
    status: pending
    dependencies:
      - phase2-configurations
  - id: phase2-seed-data
    content: Implement seed data (categories, skills, templates, plans)
    status: pending
    dependencies:
      - phase2-migrations
  - id: phase3-repository-interfaces
    content: Define 20+ Repository interfaces in Application layer
    status: pending
    dependencies:
      - phase2-dbcontext
  - id: phase3-repositories
    content: Implement Repositories with spatial queries
    status: pending
    dependencies:
      - phase3-repository-interfaces
  - id: phase3-security-services
    content: Implement JWT, Password, OTP, RefreshToken services
    status: pending
    dependencies:
      - phase2-dbcontext
  - id: phase3-business-services
    content: Implement CCCD, Location, Notification, TrustScore services
    status: pending
    dependencies:
      - phase3-repositories
  - id: phase3-external-services
    content: Implement FileStorage, Email, SMS, Push, Payment services
    status: pending
    dependencies:
      - phase2-dbcontext
  - id: phase4-auth-features
    content: Implement Auth features (Register, Login, Verify, Reset)
    status: pending
    dependencies:
      - phase3-security-services
  - id: phase4-job-features
    content: Implement Job features (Create, Search, Nearby, Flash)
    status: pending
    dependencies:
      - phase3-repositories
  - id: phase4-application-features
    content: Implement Application features (Apply, Accept, Reject, Complete)
    status: pending
    dependencies:
      - phase4-job-features
  - id: phase4-review-features
    content: Implement Review features
    status: pending
    dependencies:
      - phase4-application-features
  - id: phase4-verification-features
    content: Implement Verification features (CCCD, Business)
    status: pending
    dependencies:
      - phase3-business-services
  - id: phase4-subscription-features
    content: Implement Subscription features (Plans, Subscribe, Limits)
    status: pending
    dependencies:
      - phase3-external-services
  - id: phase5-api-infrastructure
    content: Configure JWT auth, Swagger, CORS, Rate limiting in Program.cs
    status: pending
    dependencies:
      - phase4-auth-features
  - id: phase5-controllers
    content: Implement 11 API Controllers with 60+ endpoints
    status: pending
    dependencies:
      - phase5-api-infrastructure
  - id: phase5-middleware
    content: Implement Exception, Logging, RateLimit middleware
    status: pending
    dependencies:
      - phase5-api-infrastructure
  - id: phase5-filters
    content: Implement Authorization filters and attributes
    status: pending
    dependencies:
      - phase5-api-infrastructure
  - id: phase6-razor-structure
    content: Setup Razor Pages folder structure and wwwroot
    status: pending
    dependencies:
      - phase5-controllers
  - id: phase6-shared-layout
    content: Create shared Layout, Navbar, Footer, View Components
    status: pending
    dependencies:
      - phase6-razor-structure
  - id: phase6-auth-pages
    content: Implement Auth pages (Register, Login, Verify)
    status: pending
    dependencies:
      - phase6-shared-layout
  - id: phase6-job-seeker-pages
    content: Implement Job Seeker pages (Search, Profile, Applications)
    status: pending
    dependencies:
      - phase6-auth-pages
  - id: phase6-employer-pages
    content: Implement Employer pages (Dashboard, Jobs, Applications, Billing)
    status: pending
    dependencies:
      - phase6-auth-pages
  - id: phase6-staff-pages
    content: Implement Staff pages (Verifications, Reports, Moderation)
    status: pending
    dependencies:
      - phase6-auth-pages
  - id: phase6-admin-pages
    content: Implement Admin pages (Users, Plans, Audit Logs)
    status: pending
    dependencies:
      - phase6-auth-pages
  - id: phase7-location-search
    content: Implement Location-based search with Map integration
    status: pending
    dependencies:
      - phase6-job-seeker-pages
  - id: phase7-flash-jobs
    content: Implement Flash Job system with notifications
    status: pending
    dependencies:
      - phase6-employer-pages
  - id: phase7-trust-score
    content: Implement Trust Score calculation background service
    status: pending
    dependencies:
      - phase4-review-features
  - id: phase7-realtime-notifications
    content: Implement SignalR real-time notifications
    status: pending
    dependencies:
      - phase6-shared-layout
  - id: phase7-payment-integration
    content: Integrate VNPay, Momo, ZaloPay payment gateways
    status: pending
    dependencies:
      - phase6-employer-pages
  - id: phase7-analytics
    content: Implement Analytics dashboard for Employer and Admin
    status: pending
    dependencies:
      - phase6-admin-pages
  - id: phase8-unit-tests
    content: Write unit tests (70%+ coverage)
    status: pending
    dependencies:
      - phase5-controllers
  - id: phase8-integration-tests
    content: Write integration tests for API and database
    status: pending
    dependencies:
      - phase8-unit-tests
  - id: phase8-performance
    content: Add Redis caching and optimize queries
    status: pending
    dependencies:
      - phase7-analytics
  - id: phase8-security
    content: Security hardening and penetration testing
    status: pending
    dependencies:
      - phase7-analytics
  - id: phase8-docker
    content: Create Dockerfile and docker-compose
    status: pending
    dependencies:
      - phase8-performance
  - id: phase8-cicd
    content: Setup CI/CD pipeline with GitHub Actions
    status: pending
    dependencies:
      - phase8-docker
  - id: phase8-deployment
    content: Deploy to production (Azure/AWS)
    status: pending
    dependencies:
      - phase8-cicd
      - phase8-integration-tests
---

# Việc Nhanh - Chi Tiết Development Plan

Plan xây dựng platform **Việc Nhanh** với ASP.NET Core (Razor Pages), MySQL, Clean Architecture. Chia thành 8 phases từ Documentation đến Production.---

## Phase 0: Requirements & Technical Documentation

**Mục tiêu:** Tạo documentation đầy đủ với diagrams để làm foundation cho development.

### 0.1 Create Requirements Document

Tạo file `REQUIREMENTS.md` bao gồm:

- Functional Requirements (FR) - 30+ requirements chi tiết
- Non-Functional Requirements (NFR) - Performance, Security, Scalability
- User Stories cho từng actor (Job Seeker, Employer, Staff, Admin)
- Acceptance Criteria cho từng feature

### 0.2 Generate Database ER Diagram (Mermaid)

Tạo file `docs/diagrams/er-diagram.md` với Mermaid:

```mermaid
erDiagram
    users ||--o| job_seeker_profiles : has
    users ||--o| employer_profiles : has
    users ||--o| citizen_identities : has
    users ||--o{ applications : creates
    users ||--o{ jobs : posts
    jobs ||--o{ applications : receives
    jobs }o--|| job_categories : belongs_to
    applications ||--o| reviews : generates
```



- Full ER diagram với tất cả 40+ tables
- Relationships và cardinality
- Key attributes

### 0.3 Generate System Architecture Diagram

Tạo file `docs/diagrams/architecture.md`:

```mermaid
graph TB
    subgraph client [Client Layer]
        Browser[Web Browser]
        Mobile[Mobile Browser]
    end
    
    subgraph presentation [Presentation Layer]
        RazorPages[Razor Pages]
        API[REST API Controllers]
    end
    
    subgraph application [Application Layer]
        AuthFeature[Auth Features]
        JobFeature[Job Features]
        AppFeature[Application Features]
    end
    
    subgraph domain [Domain Layer]
        Entities[Domain Entities]
        ValueObjects[Value Objects]
    end
    
    subgraph infrastructure [Infrastructure Layer]
        DbContext[EF Core DbContext]
        Repositories[Repositories]
        Services[External Services]
    end
    
    subgraph data [Data Layer]
        MySQL[(MySQL Database)]
        Redis[(Redis Cache)]
    end
```



### 0.4 Generate Use Case Diagrams

Tạo file `docs/diagrams/use-cases.md` cho 4 actors:

- Job Seeker use cases (Apply, Search, Review, Verify)
- Employer use cases (Post Job, Manage Applications, Subscribe)
- Staff use cases (Verify Identity, Moderate Reports)
- Admin use cases (Manage System, View Analytics)

### 0.5 Generate Sequence Diagrams

Tạo file `docs/diagrams/sequences.md` cho key flows:

- **Authentication Flow** (Register → Verify Email → Login → JWT)
- **Job Application Flow** (Search → Apply → Accept/Reject → Complete → Review)
- **Flash Job Flow** (Post Flash Job → Notification → Quick Apply)
- **Verification Flow** (Submit CCCD → Staff Review → Approve/Reject)
- **Payment Flow** (Choose Plan → Create Order → Payment Gateway → Activate)

### 0.6 Generate Component Diagram

Tạo file `docs/diagrams/components.md`:

- ViecNhanh.API structure
- ViecNhanh.Application features breakdown
- ViecNhanh.Domain entities
- ViecNhanh.Infrastructure services

### 0.7 Create API Specification

Tạo file `docs/API_SPEC.md`:

- Endpoints list (50+ endpoints)
- Request/Response schemas
- Authentication requirements
- Rate limiting rules

**Deliverables:**

- `REQUIREMENTS.md`
- `docs/diagrams/` folder với 6 diagram files
- `docs/API_SPEC.md`

---

## Phase 1: Project Setup & Domain Layer

**Mục tiêu:** Setup solution structure và implement Domain entities (pure business logic).

### 1.1 Create Solution Structure

```bash
ViecNhanh/
├── ViecNhanh.Domain/
├── ViecNhanh.Application/
├── ViecNhanh.Infrastructure/
├── ViecNhanh.API/          # Razor Pages + API Controllers
└── ViecNhanh.Tests/
```



### 1.2 Implement Domain Entities

Trong [`ViecNhanh/ViecNhanh.Domain/Entities/`](ViecNhanh/ViecNhanh.Domain/Entities/):

- `User.cs` - Base user entity
- `JobSeekerProfile.cs`, `EmployerProfile.cs`
- `Job.cs` với positions tracking
- `Application.cs` với status workflow
- `Review.cs` với rating validation
- `TrustScoreCache.cs` (NEW)
- `Report.cs` với target types
- `Subscription.cs`, `BillingOrder.cs`
- Total: 25+ entity classes

### 1.3 Implement Value Objects

Trong [`ViecNhanh/ViecNhanh.Domain/ValueObjects/`](ViecNhanh/ViecNhanh.Domain/ValueObjects/):

- `Address.cs` - Structured address
- `CCCDInfo.cs` - CCCD information
- `Location.cs` - Lat/Lng wrapper
- `Money.cs` - Currency with amount

### 1.4 Implement Enums

Trong [`ViecNhanh/ViecNhanh.Domain/Enums/`](ViecNhanh/ViecNhanh.Domain/Enums/):

- `UserRole.cs` (JOB_SEEKER, EMPLOYER, STAFF, ADMIN)
- `JobStatus.cs`, `ApplicationStatus.cs`
- `VerificationStatus.cs`, `TrustLevel.cs`
- 15+ enum types

### 1.5 Create Base Classes

- `BaseEntity.cs` - Id, CreatedAt, UpdatedAt
- `IAggregateRoot.cs` - Marker interface

**Deliverables:**

- Clean Architecture solution structure
- 40+ domain classes (zero dependencies)

---

## Phase 2: Infrastructure - Database Layer

**Mục tiêu:** Setup EF Core, DbContext, migrations, và seed data.

### 2.1 Configure EF Core DbContext

Tạo [`ViecNhanh/ViecNhanh.Infrastructure/Persistence/AppDbContext.cs`](ViecNhanh/ViecNhanh.Infrastructure/Persistence/AppDbContext.cs):

- DbSet cho 40+ entities
- Configure relationships
- Configure indexes (spatial indexes cho location)
- Configure CHECK constraints
- Seed initial data

### 2.2 Entity Configurations

Trong [`ViecNhanh/ViecNhanh.Infrastructure/Persistence/Configurations/`](ViecNhanh/ViecNhanh.Infrastructure/Persistence/Configurations/):

- `UserConfiguration.cs` - Unique email/phone, indexes
- `JobConfiguration.cs` - Spatial index, constraints
- `EmployerProfileConfiguration.cs` - Business location
- 25+ configuration classes

### 2.3 Create Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef migrations add AddTrustScoreSystem
dotnet ef migrations add AddNotificationTemplates
```



### 2.4 Seed Data

Tạo [`ViecNhanh/ViecNhanh.Infrastructure/Persistence/Seeds/`](ViecNhanh/ViecNhanh.Infrastructure/Persistence/Seeds/):

- `JobCategoriesSeeder.cs` - 20 categories
- `SkillsSeeder.cs` - 50+ skills
- `NotificationTemplatesSeeder.cs` - 29 templates
- `FeatureDefinitionsSeeder.cs` - 17 features
- `PlansSeeder.cs` - Free/Basic/Pro plans
- `AdminUserSeeder.cs` - Default admin account

### 2.5 Implement Triggers via EF Interceptors

- Role validation trigger
- Employer verified badge sync
- Auto-calculate trust score on review save

**Deliverables:**

- Functional database với schema từ [`exedatabase.sql`](exedatabase.sql)
- Migrations
- Seed data

---

## Phase 3: Infrastructure - Repositories & Services

**Mục tiêu:** Implement repositories và technical services.

### 3.1 Create Repository Interfaces

Trong [`ViecNhanh/ViecNhanh.Application/Interfaces/Repositories/`](ViecNhanh/ViecNhanh.Application/Interfaces/Repositories/):

- `IUserRepository.cs`
- `IJobRepository.cs` với location-based queries
- `IApplicationRepository.cs`
- `IReviewRepository.cs`
- `ITrustScoreRepository.cs`
- 20+ repository interfaces

### 3.2 Implement Repositories

Trong [`ViecNhanh/ViecNhanh.Infrastructure/Repositories/`](ViecNhanh/ViecNhanh.Infrastructure/Repositories/):

- Generic `Repository<T>` base class
- `JobRepository.cs` - Spatial queries: `FindNearbyJobs(lat, lng, radiusKm)`
- `TrustScoreRepository.cs` - Aggregation queries
- Dapper cho complex queries (performance)

### 3.3 Implement Security Services

- `JwtService.cs` - Generate/validate JWT tokens
- `PasswordHasher.cs` - BCrypt hashing
- `OtpService.cs` - Generate/verify OTP
- `RefreshTokenService.cs` - Token rotation

### 3.4 Implement Business Services

- `CCCDVerificationService.cs` - Hash CCCD, extract info
- `LocationService.cs` - Distance calculation, geocoding
- `NotificationService.cs` - Template rendering, multi-channel
- `TrustScoreCalculationService.cs` - Weighted score algorithm
- `SubscriptionService.cs` - Check limits, usage tracking

### 3.5 Implement External Services

- `FileStorageService.cs` - Upload images (S3/Azure Blob)
- `EmailService.cs` - SendGrid integration
- `SmsService.cs` - Twilio/VNPT SMS
- `PushNotificationService.cs` - Firebase FCM
- `PaymentGatewayService.cs` - VNPay/Momo/ZaloPay

**Deliverables:**

- 20+ repository implementations
- 15+ service implementations
- Dependency injection configuration

---

## Phase 4: Application Layer - Features & Use Cases

**Mục tiêu:** Implement business logic với CQRS pattern.

### 4.1 Auth Features

Trong [`ViecNhanh/ViecNhanh.Application/Features/Auth/`](ViecNhanh/ViecNhanh.Application/Features/Auth/):

- `Register/` - RegisterCommand, RegisterValidator, RegisterHandler
- `Login/` - LoginQuery, LoginHandler (returns JWT)
- `VerifyEmail/` - VerifyEmailCommand
- `RefreshToken/` - RefreshTokenCommand
- `ResetPassword/` - ResetPasswordCommand
- DTOs: `RegisterRequest`, `LoginResponse`, `TokenDto`

### 4.2 Job Features

Trong [`ViecNhanh/ViecNhanh.Application/Features/Jobs/`](ViecNhanh/ViecNhanh.Application/Features/Jobs/):

- `CreateJob/` - CreateJobCommand với validation
- `SearchJobs/` - SearchJobsQuery với location filter
- `GetNearbyJobs/` - Spatial query
- `CreateFlashJob/` - FlashJobCommand với notification trigger
- `CloseJob/` - Auto-close when positions filled
- `UpdateJob/`, `DeleteJob/`
- DTOs: `JobDto`, `SearchJobsRequest`, `FlashJobDto`

### 4.3 Application Features

Trong [`ViecNhanh/ViecNhanh.Application/Features/Applications/`](ViecNhanh/ViecNhanh.Application/Features/Applications/):

- `ApplyToJob/` - QuickApplyCommand (1-click)
- `AcceptApplication/` - AcceptCommand, increment positions_filled
- `RejectApplication/`, `CancelApplication/`
- `CompleteApplication/` - Trigger review request
- DTOs: `ApplicationDto`, `ApplyRequest`

### 4.4 Review Features

- `CreateReview/` - After job completion
- `GetUserReviews/` - Pagination
- `ReportReview/` - Report fake reviews

### 4.5 Verification Features

- `SubmitCCCD/` - Upload images, extract info, hash
- `VerifyIdentity/` (Staff only) - Approve/reject
- `SubmitBusinessDocuments/` (Employer)
- `VerifyEmployer/` (Staff only)

### 4.6 Trust Score Features

- `RecalculateTrustScore/` - Background job
- `GetTrustScore/` - Query cache

### 4.7 Subscription Features

- `GetAvailablePlans/`
- `Subscribe/` - Create order + payment
- `CheckFeatureLimit/` - Can post job?
- `TrackUsage/` - Increment usage counter

### 4.8 Notification Features

- `SendNotification/` - Render template + dispatch
- `GetUserNotifications/` - Pagination
- `MarkAsRead/`

### 4.9 Report Features

- `CreateReport/` - Report user/job/review
- `GetReports/` (Staff/Admin)
- `ResolveReport/` (Staff)

**Deliverables:**

- 50+ Commands/Queries với handlers
- 40+ DTOs
- FluentValidation validators
- MediatR pipeline behaviors (logging, validation)

---

## Phase 5: API Layer - Controllers & Middleware

**Mục tiêu:** Expose REST API với authentication/authorization.

### 5.1 Configure API Infrastructure

Trong [`ViecNhanh/ViecNhanh.API/Program.cs`](ViecNhanh/ViecNhanh.API/Program.cs):

- JWT authentication
- Swagger/OpenAPI
- CORS policy
- Rate limiting
- Response compression
- Health checks

### 5.2 Implement Controllers

Trong [`ViecNhanh/ViecNhanh.API/Controllers/`](ViecNhanh/ViecNhanh.API/Controllers/):

- `AuthController.cs` - POST /auth/register, /auth/login, /auth/refresh
- `JobsController.cs` - CRUD + GET /jobs/nearby, POST /jobs/flash
- `ApplicationsController.cs` - POST /applications, PUT /applications/{id}/accept
- `ReviewsController.cs` - POST /reviews, GET /reviews/user/{id}
- `UsersController.cs` - GET /users/me, PUT /users/me
- `VerificationController.cs` - POST /verification/cccd, POST /verification/business
- `SubscriptionsController.cs` - GET /plans, POST /subscriptions
- `NotificationsController.cs` - GET /notifications
- `ReportsController.cs` - POST /reports
- `AdminController.cs` - Admin endpoints
- `StaffController.cs` - Staff moderation endpoints

### 5.3 Implement Middleware

Trong [`ViecNhanh/ViecNhanh.API/Middlewares/`](ViecNhanh/ViecNhanh.API/Middlewares/):

- `ExceptionMiddleware.cs` - Global error handling
- `RequestLoggingMiddleware.cs` - Log requests
- `RateLimitingMiddleware.cs` - IP-based limiting

### 5.4 Implement Filters

- `AuthorizeRoleAttribute.cs` - [AuthorizeRole(UserRole.EMPLOYER)]
- `ValidateModelAttribute.cs` - Auto model validation
- `VerifiedOnlyAttribute.cs` - Require verified badge

### 5.5 Configure Swagger

- XML comments
- JWT bearer authentication UI
- Example requests/responses

**Deliverables:**

- 11 API controllers với 60+ endpoints
- Middleware pipeline
- API documentation (Swagger)

---

## Phase 6: Razor Pages Frontend

**Mục tiêu:** Build server-side rendered UI với Razor Pages.

### 6.1 Setup Razor Pages Structure

```javascript
ViecNhanh.API/
├── Pages/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _LoginPartial.cshtml
│   │   ├── _Navbar.cshtml
│   │   └── Components/
│   ├── Index.cshtml              # Landing page
│   ├── Auth/
│   ├── Jobs/
│   ├── Profile/
│   ├── Employer/
│   ├── Staff/
│   └── Admin/
└── wwwroot/
    ├── css/
    ├── js/
    └── img/
```



### 6.2 Create Shared Layout & Components

- `_Layout.cshtml` - Bootstrap 5 layout
- `_Navbar.cshtml` - Responsive navbar với user menu
- `_Footer.cshtml`
- View Components:
- `JobCardComponent` - Display job card
- `NotificationBellComponent` - Real-time notifications
- `TrustScoreBadgeComponent` - Display trust level

### 6.3 Implement Auth Pages

- `Pages/Auth/Register.cshtml` - Registration form (Job Seeker / Employer)
- `Pages/Auth/Login.cshtml` - Login form
- `Pages/Auth/ForgotPassword.cshtml`
- `Pages/Auth/VerifyEmail.cshtml`
- Cookie authentication integration

### 6.4 Implement Job Seeker Pages

- `Pages/Jobs/Index.cshtml` - Search jobs với filters (location, category, salary)
- `Pages/Jobs/Details.cshtml` - Job details + Quick Apply button
- `Pages/Jobs/Nearby.cshtml` - Map view với nearby jobs
- `Pages/Profile/Index.cshtml` - View/edit profile
- `Pages/Profile/Skills.cshtml` - Manage skills
- `Pages/Profile/Availability.cshtml` - Set weekly schedule
- `Pages/Profile/Verification.cshtml` - Upload CCCD
- `Pages/Applications/MyApplications.cshtml` - Application history
- `Pages/Reviews/MyReviews.cshtml` - Reviews received

### 6.5 Implement Employer Pages

- `Pages/Employer/Dashboard.cshtml` - Overview stats
- `Pages/Employer/Jobs/Create.cshtml` - Post job form
- `Pages/Employer/Jobs/Manage.cshtml` - Manage posted jobs
- `Pages/Employer/Jobs/FlashJob.cshtml` - Create flash job
- `Pages/Employer/Applications.cshtml` - View applications, Accept/Reject
- `Pages/Employer/Profile.cshtml` - Business profile
- `Pages/Employer/Verification.cshtml` - Upload business documents
- `Pages/Employer/Subscription.cshtml` - View/upgrade plan
- `Pages/Employer/Billing.cshtml` - Payment history

### 6.6 Implement Staff Pages

- `Pages/Staff/Dashboard.cshtml` - Pending verifications count
- `Pages/Staff/Verifications/Identity.cshtml` - Verify CCCD submissions
- `Pages/Staff/Verifications/Business.cshtml` - Verify employer documents
- `Pages/Staff/Reports.cshtml` - View/resolve reports
- `Pages/Staff/Moderation.cshtml` - Flag suspicious jobs/users

### 6.7 Implement Admin Pages

- `Pages/Admin/Dashboard.cshtml` - System stats
- `Pages/Admin/Users.cshtml` - User management (suspend/delete)
- `Pages/Admin/Jobs.cshtml` - Job moderation
- `Pages/Admin/Plans.cshtml` - Manage subscription plans
- `Pages/Admin/Features.cshtml` - Manage feature definitions
- `Pages/Admin/Templates.cshtml` - Notification templates
- `Pages/Admin/AuditLogs.cshtml` - View audit logs

### 6.8 Implement Shared Features

- Client-side validation (jQuery Validation)
- AJAX forms với partial page updates
- Toast notifications (success/error messages)
- Modal dialogs (confirm actions)
- Loading spinners

**Deliverables:**

- 40+ Razor Pages
- Responsive UI (Bootstrap 5)
- Role-based access control
- Client-side validation

---

## Phase 7: Advanced Features Implementation

**Mục tiêu:** Implement các features phức tạp.

### 7.1 Location-Based Search với Map

- Integrate Google Maps API hoặc Leaflet.js
- Display jobs on map với markers
- Draw radius circle
- Real-time location from browser

### 7.2 Flash Job System

- Cron job để auto-expire flash jobs
- Push notification service integration
- Match flash jobs với nearby seekers
- Priority queue for notifications

### 7.3 Trust Score Calculation

- Background service (Hangfire)
- Recalculate nightly
- Algorithm:
  ```javascript
          score = (avg_rating * 0.4) 
    + (completion_rate * 0.3) 
    + (verified_badge * 0.2) 
    + (tenure_bonus * 0.1)
  ```




- Update trust_level based on score ranges

### 7.4 Real-time Notifications

- SignalR hub for real-time updates
- Browser push notifications (Web Push API)
- SMS notifications via VNPT/Twilio
- Email notifications via SendGrid

### 7.5 Payment Gateway Integration

- VNPay integration (IPN callback)
- Momo integration
- ZaloPay integration
- Order status tracking
- Auto-activate subscription on payment success

### 7.6 Subscription Limit Enforcement

- Middleware to check limits before actions
- Display usage stats on dashboard
- Warning when approaching limits
- Upgrade prompts

### 7.7 Report & Moderation System

- Auto-flag users/jobs with multiple reports
- Staff review queue
- Bulk actions
- Evidence gallery view

### 7.8 Analytics & Reporting

- Employer dashboard charts (views, applications, conversion)
- Admin analytics (user growth, revenue, top jobs)
- Export to CSV/Excel

**Deliverables:**

- Location-based search hoàn chỉnh
- Real-time notification system
- Payment integration
- Admin analytics dashboard

---

## Phase 8: Testing, Optimization & Deployment

**Mục tiêu:** Ensure quality và deploy lên production.

### 8.1 Unit Testing

Trong [`ViecNhanh/ViecNhanh.Tests/`](ViecNhanh/ViecNhanh.Tests/):

- Domain tests (entity validation, business rules)
- Application tests (command/query handlers)
- Service tests (mocking dependencies)
- Target: 70%+ code coverage

### 8.2 Integration Testing

- API endpoint tests với WebApplicationFactory
- Database integration tests
- Authentication flow tests
- Payment flow tests

### 8.3 Performance Optimization

- Add Redis caching:
- Cache job listings (5 min TTL)
- Cache user profiles
- Cache plan features (1 hour TTL)
- Database query optimization:
- Review slow query logs
- Add missing indexes
- Use Dapper for complex queries
- Enable response compression
- CDN for static assets

### 8.4 Security Hardening

- SQL injection prevention (EF parameterized queries)
- XSS prevention (Razor auto-escaping)
- CSRF tokens
- Rate limiting per user
- Security headers (CSP, X-Frame-Options)
- Penetration testing

### 8.5 Deployment Setup

- Dockerize application:
- `Dockerfile` cho API
- `docker-compose.yml` cho full stack (API + MySQL + Redis)
- CI/CD pipeline (GitHub Actions):
- Build → Test → Docker build → Deploy
- Environment configurations:
- Development, Staging, Production
- Health check endpoints

### 8.6 Production Deployment

- Setup Azure/AWS infrastructure:
- App Service / EC2 for API
- Azure Database for MySQL / RDS
- Azure Blob Storage / S3 for files
- Redis Cache
- SSL certificate
- Domain configuration
- Monitoring:
- Application Insights / CloudWatch
- Error tracking (Sentry)
- Uptime monitoring

### 8.7 Documentation

- API documentation (Swagger)
- Developer documentation
- User manual
- Admin guide
- Deployment guide

**Deliverables:**

- Tested application
- Production-ready deployment
- Monitoring & logging
- Complete documentation

---

## Technology Stack Summary

| Layer | Technologies ||-------|-------------|| **Frontend** | Razor Pages, Bootstrap 5, jQuery, SignalR || **Backend** | ASP.NET Core 8, C# 12, MediatR, FluentValidation || **Database** | MySQL 8.0+, EF Core, Dapper || **Cache** | Redis || **Authentication** | JWT, Cookie Authentication || **File Storage** | Azure Blob / AWS S3 || **Payments** | VNPay, Momo, ZaloPay || **Notifications** | SendGrid (Email), Twilio (SMS), Firebase (Push) || **Background Jobs** | Hangfire || **Testing** | xUnit, Moq, FluentAssertions || **Deployment** | Docker, GitHub Actions, Azure/AWS |---

## Estimated Timeline

| Phase | Duration | Dependencies ||-------|----------|--------------|| Phase 0: Requirements & Diagrams | 3-5 days | - || Phase 1: Domain Layer | 5-7 days | Phase 0 || Phase 2: Database Layer | 5-7 days | Phase 1 || Phase 3: Repositories & Services | 7-10 days | Phase 2 || Phase 4: Application Features | 10-14 days | Phase 3 || Phase 5: API Controllers | 7-10 days | Phase 4 || Phase 6: Razor Pages | 14-21 days | Phase 5 || Phase 7: Advanced Features | 10-14 days | Phase 6 || Phase 8: Testing & Deployment | 7-10 days | Phase 7 || **TOTAL** | **68-98 days** (~3-4 months) | |---

## Key Files Reference

- Database Schema: [`exedatabase.sql`](exedatabase.sql)
- Project Overview: [`README.md`](README.md)
- Seed Data: `seed_improvements.sql`

---

## Notes

- Phases 0-5 follow **API-First** approach