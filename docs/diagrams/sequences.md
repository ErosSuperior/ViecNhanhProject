# VIỆC NHANH - SEQUENCE DIAGRAMS

This document contains sequence diagrams for key user flows in the Việc Nhanh system.

---

## 1. Authentication Flow (Registration & Login)

```mermaid
sequenceDiagram
    participant User as User Browser
    participant UI as Razor Page
    participant API as API Controller
    participant Auth as AuthService
    participant Pwd as PasswordHasher
    participant OTP as OtpService
    participant Email as EmailService
    participant DB as Database
    
    Note over User,DB: Registration Flow
    
    User->>UI: Fill registration form
    User->>UI: Submit (email, password, role)
    UI->>API: POST /api/auth/register
    
    API->>API: Validate input
    API->>Auth: CheckEmailExists(email)
    Auth->>DB: SELECT users WHERE email=?
    DB-->>Auth: Not found
    
    API->>Pwd: HashPassword(password)
    Pwd-->>API: password_hash
    
    API->>DB: INSERT INTO users
    DB-->>API: user_id
    
    API->>OTP: GenerateOTP(user_id, email)
    OTP->>DB: INSERT INTO auth_otps
    OTP-->>API: otp_code
    
    API->>Email: SendVerificationEmail(email, otp_code)
    Email-->>API: Sent
    
    API-->>UI: 201 Created
    UI-->>User: "Check your email to verify"
    
    Note over User,DB: Email Verification
    
    User->>UI: Enter OTP code
    UI->>API: POST /api/auth/verify-email
    API->>OTP: VerifyOTP(email, code)
    OTP->>DB: SELECT * FROM auth_otps WHERE...
    DB-->>OTP: otp record
    OTP->>OTP: Check expiry, attempts
    OTP->>DB: UPDATE auth_otps SET consumed_at
    OTP->>DB: UPDATE users SET email_verified=1
    OTP-->>API: Success
    API-->>UI: 200 OK
    UI-->>User: "Email verified!"
    
    Note over User,DB: Login Flow
    
    User->>UI: Enter email & password
    UI->>API: POST /api/auth/login
    API->>DB: SELECT * FROM users WHERE email=?
    DB-->>API: user record
    API->>Pwd: VerifyPassword(input, hash)
    Pwd-->>API: Valid
    
    API->>Auth: GenerateJWT(user_id, role)
    Auth-->>API: access_token (1h)
    
    API->>Auth: GenerateRefreshToken()
    Auth->>DB: INSERT INTO auth_refresh_tokens
    Auth-->>API: refresh_token (7d)
    
    API->>DB: INSERT INTO auth_login_attempts (success=1)
    API->>DB: UPDATE users SET last_login_at
    
    API-->>UI: 200 OK {access_token, refresh_token}
    UI->>UI: Store tokens in httpOnly cookie
    UI-->>User: Redirect to dashboard
```

---

## 2. Job Application Flow (End-to-End)

```mermaid
sequenceDiagram
    participant JS as Job Seeker
    participant UI as Razor Page
    participant API as API Controller
    participant JobSvc as JobService
    participant AppSvc as ApplicationService
    participant NotifSvc as NotificationService
    participant DB as Database
    participant Queue as Hangfire Queue
    
    Note over JS,Queue: Search & View Job
    
    JS->>UI: Browse jobs page
    UI->>API: GET /api/jobs/nearby?lat=...&lng=...&radius=10
    API->>JobSvc: SearchNearbyJobs(lat, lng, radius)
    JobSvc->>DB: SELECT * FROM jobs WHERE ST_Distance_Sphere(...)
    DB-->>JobSvc: job list
    JobSvc-->>API: JobDto[]
    API-->>UI: 200 OK [jobs]
    UI-->>JS: Display job cards
    
    JS->>UI: Click job to view details
    UI->>API: GET /api/jobs/{id}
    API->>JobSvc: GetJobById(id)
    JobSvc->>DB: SELECT * FROM jobs WHERE id=?
    DB-->>JobSvc: job details
    JobSvc->>DB: SELECT * FROM employer_profiles...
    JobSvc-->>API: JobDetailsDto
    API-->>UI: 200 OK
    UI-->>JS: Show job details page
    
    Note over JS,Queue: Quick Apply
    
    JS->>UI: Click "Apply Now"
    UI->>API: POST /api/applications {job_id, seeker_note}
    API->>API: Validate: user is JOB_SEEKER
    API->>AppSvc: CheckAlreadyApplied(job_id, seeker_id)
    AppSvc->>DB: SELECT * FROM applications WHERE...
    DB-->>AppSvc: Not found
    
    API->>AppSvc: CreateApplication(job_id, seeker_id, note)
    AppSvc->>DB: SELECT * FROM job_seeker_profiles
    AppSvc->>DB: INSERT INTO applications (status=PENDING)
    DB-->>AppSvc: application_id
    
    AppSvc->>NotifSvc: NotifyEmployer(employer_id, seeker_name)
    NotifSvc->>Queue: Enqueue SendNotification
    
    AppSvc-->>API: ApplicationDto
    API-->>UI: 201 Created
    UI-->>JS: "Application submitted!"
    
    Note over JS,Queue: Employer Reviews Application
    
    Note right of Queue: Employer logs in
    
    JS->>UI: (Employer) View applicants
    UI->>API: GET /api/jobs/{id}/applications
    API->>AppSvc: GetApplicationsByJob(job_id)
    AppSvc->>DB: SELECT * FROM applications WHERE job_id=?
    DB-->>AppSvc: applications[]
    AppSvc-->>API: ApplicationDto[]
    API-->>UI: 200 OK
    UI-->>JS: Display applicant list
    
    JS->>UI: Click "Accept"
    UI->>API: PUT /api/applications/{id}/accept
    API->>AppSvc: AcceptApplication(id, employer_id)
    
    AppSvc->>DB: SELECT * FROM applications WHERE id=?
    AppSvc->>DB: SELECT * FROM jobs WHERE id=job_id
    AppSvc->>DB: UPDATE applications SET status=ACCEPTED
    AppSvc->>DB: UPDATE jobs SET positions_filled += 1
    
    AppSvc->>AppSvc: Check if positions_filled >= positions_available
    alt Job is full
        AppSvc->>DB: UPDATE jobs SET status=CLOSED
        AppSvc->>NotifSvc: NotifyEmployer(job_closed_full)
    end
    
    AppSvc->>NotifSvc: NotifyJobSeeker(application_accepted)
    NotifSvc->>Queue: Enqueue SMS + Email + Push
    
    AppSvc-->>API: ApplicationDto
    API-->>UI: 200 OK
    UI-->>JS: "Applicant accepted"
    
    Note over JS,Queue: Job Completion & Review
    
    Note right of Queue: After work is done
    
    JS->>UI: (Employer) Mark as completed
    UI->>API: PUT /api/applications/{id}/complete
    API->>AppSvc: CompleteApplication(id)
    AppSvc->>DB: UPDATE applications SET status=COMPLETED
    AppSvc->>NotifSvc: RequestReview(job_seeker_id, employer_id)
    AppSvc-->>API: 200 OK
    
    JS->>UI: (Job Seeker) Rate employer
    UI->>API: POST /api/reviews {rating, comment}
    API->>DB: INSERT INTO reviews
    API->>Queue: Enqueue RecalculateTrustScore(employer_id)
    API-->>UI: 201 Created
    UI-->>JS: "Review submitted"
```

---

## 3. Flash Job Flow (Urgent Posting & Notification)

```mermaid
sequenceDiagram
    participant Emp as Employer
    participant UI as Razor Page
    participant API as API Controller
    participant SubSvc as SubscriptionService
    participant JobSvc as JobService
    participant NotifSvc as NotificationService
    participant DB as Database
    participant Queue as Hangfire Queue
    participant FCM as Firebase FCM
    
    Note over Emp,FCM: Create Flash Job
    
    Emp->>UI: Fill flash job form
    UI->>API: POST /api/jobs/flash
    API->>SubSvc: CheckFeatureLimit(employer_id, FLASH_JOBS_PER_MONTH)
    SubSvc->>DB: SELECT * FROM subscriptions WHERE user_id=?
    SubSvc->>DB: SELECT * FROM plan_features WHERE...
    SubSvc->>DB: SELECT * FROM subscription_usages WHERE...
    
    alt Limit reached
        SubSvc-->>API: LimitExceededException
        API-->>UI: 403 Forbidden "Upgrade plan"
        UI-->>Emp: "You need to upgrade"
    else Has quota
        SubSvc-->>API: OK
        
        API->>JobSvc: CreateFlashJob(data)
        JobSvc->>DB: INSERT INTO jobs (is_flash_job=1, flash_deadline_at)
        DB-->>JobSvc: job_id
        
        JobSvc->>SubSvc: TrackUsage(subscription_id, FLASH_JOBS)
        SubSvc->>DB: UPDATE subscription_usages SET used_count += 1
        
        JobSvc->>Queue: EnqueueMatchAndNotify(job_id)
        JobSvc-->>API: FlashJobDto
        API-->>UI: 201 Created
        UI-->>Emp: "Flash job posted!"
    end
    
    Note over Emp,FCM: Background Processing
    
    Queue->>NotifSvc: ProcessFlashJobNotifications(job_id)
    NotifSvc->>DB: SELECT * FROM jobs WHERE id=?
    NotifSvc->>DB: SELECT * FROM job_seeker_profiles WHERE ST_Distance_Sphere(...) <= 10km
    NotifSvc->>DB: SELECT * FROM job_seeker_skills WHERE...
    
    loop For each matched job seeker
        NotifSvc->>DB: SELECT * FROM device_tokens WHERE user_id=?
        NotifSvc->>DB: INSERT INTO notifications
        NotifSvc->>FCM: SendPushNotification(token, payload)
        FCM-->>NotifSvc: Success
    end
    
    NotifSvc-->>Queue: Completed
    
    Note over Emp,FCM: Auto-expiry Job
    
    Note right of Queue: Scheduled job runs every 10 min
    
    Queue->>JobSvc: ExpireFlashJobs()
    JobSvc->>DB: UPDATE jobs SET status=EXPIRED WHERE is_flash_job=1 AND flash_deadline_at < NOW()
    JobSvc->>NotifSvc: NotifyEmployers(expired_jobs)
```

---

## 4. CCCD Verification Flow

```mermaid
sequenceDiagram
    participant JS as Job Seeker
    participant UI as Razor Page
    participant API as API Controller
    participant CCCDSvc as CCCDVerificationService
    participant FileS

vc as FileStorageService
    participant DB as Database
    participant Staff as Staff Browser
    
    Note over JS,Staff: Job Seeker Submits CCCD
    
    JS->>UI: Upload CCCD documents
    UI->>UI: Validate: 4 images required
    UI->>API: POST /api/verification/cccd (multipart/form-data)
    
    API->>FileSvc: UploadFile(cccd_front)
    FileSvc->>FileSvc: Generate signed URL
    FileSvc-->>API: cccd_front_url
    
    API->>FileSvc: UploadFile(cccd_back)
    FileSvc-->>API: cccd_back_url
    
    API->>FileSvc: UploadFile(portrait)
    FileSvc-->>API: portrait_url
    
    API->>FileSvc: UploadFile(selfie)
    FileSvc-->>API: selfie_url
    
    API->>CCCDSvc: ExtractCCCDInfo(cccd_front_url)
    CCCDSvc->>CCCDSvc: OCR extraction (future: use AI)
    CCCDSvc-->>API: {full_name, dob, cccd_number}
    
    API->>CCCDSvc: HashCCCD(cccd_number)
    CCCDSvc-->>API: cccd_hash
    
    API->>CCCDSvc: MaskCCCD(cccd_number)
    CCCDSvc-->>API: ***1234
    
    API->>DB: INSERT INTO citizen_identities (status=PENDING)
    DB-->>API: identity_id
    
    API->>DB: INSERT INTO citizen_identity_documents (x4)
    
    API-->>UI: 201 Created
    UI-->>JS: "CCCD submitted for review"
    
    Note over JS,Staff: Staff Reviews Submission
    
    Staff->>UI: View CCCD queue
    UI->>API: GET /api/staff/verifications/identity
    API->>DB: SELECT * FROM citizen_identities WHERE status=PENDING
    DB-->>API: identity_list
    API-->>UI: 200 OK
    UI-->>Staff: Display queue
    
    Staff->>UI: Click to review
    UI->>API: GET /api/staff/verifications/identity/{id}
    API->>DB: SELECT * FROM citizen_identities WHERE id=?
    API->>DB: SELECT * FROM citizen_identity_documents WHERE...
    API->>FileSvc: GenerateSignedURLs(urls)
    API-->>UI: IdentityVerificationDto
    UI-->>Staff: Display images & info
    
    alt Approve
        Staff->>UI: Click "Approve"
        UI->>API: POST /api/staff/verifications/identity/{id}/approve
        API->>DB: UPDATE citizen_identities SET status=APPROVED, verified_by=staff_id
        API->>DB: UPDATE users SET verified_badge=1
        API->>DB: INSERT INTO audit_logs
        API->>DB: INSERT INTO notifications (identity_verified)
        API-->>UI: 200 OK
        UI-->>Staff: "Approved"
    else Reject
        Staff->>UI: Enter rejection reason
        UI->>API: POST /api/staff/verifications/identity/{id}/reject {reason}
        API->>DB: UPDATE citizen_identities SET status=REJECTED
        API->>DB: INSERT INTO audit_logs
        API->>DB: INSERT INTO notifications (identity_rejected)
        API-->>UI: 200 OK
        UI-->>Staff: "Rejected"
    end
```

---

## 5. Subscription & Payment Flow

```mermaid
sequenceDiagram
    participant Emp as Employer
    participant UI as Razor Page
    participant API as API Controller
    participant SubSvc as SubscriptionService
    participant PaySvc as PaymentGatewayService
    participant DB as Database
    participant VNPay as VNPay Gateway
    
    Note over Emp,VNPay: View Plans
    
    Emp->>UI: Browse subscription plans
    UI->>API: GET /api/plans
    API->>DB: SELECT * FROM plans WHERE is_active=1
    API->>DB: SELECT * FROM plan_features WHERE...
    API-->>UI: PlanDto[]
    UI-->>Emp: Display plan comparison
    
    Note over Emp,VNPay: Subscribe
    
    Emp->>UI: Click "Subscribe to Pro"
    UI->>API: POST /api/subscriptions {plan_id, coupon_code?}
    
    API->>SubSvc: ValidateCoupon(coupon_code)
    SubSvc->>DB: SELECT * FROM coupons WHERE code=?
    SubSvc->>DB: Check redeemed_count < max_redemptions
    SubSvc-->>API: CouponDto (discount 20%)
    
    API->>SubSvc: CreateOrder(user_id, plan_id, coupon_id)
    SubSvc->>DB: SELECT * FROM plans WHERE id=?
    SubSvc->>SubSvc: Calculate: amount - discount
    SubSvc->>DB: INSERT INTO billing_orders (status=PENDING)
    DB-->>SubSvc: order_id
    SubSvc-->>API: OrderDto
    
    API->>PaySvc: InitiatePayment(order_id, amount, provider=VNPAY)
    PaySvc->>PaySvc: Generate payment_url with signature
    PaySvc-->>API: {payment_url, idempotency_key}
    
    API->>DB: INSERT INTO billing_payments (status=INIT)
    
    API-->>UI: 200 OK {payment_url}
    UI-->>Emp: Redirect to VNPay
    
    Note over Emp,VNPay: Payment Processing
    
    Emp->>VNPay: Enter payment info
    VNPay->>VNPay: Process payment
    VNPay->>API: IPN Callback POST /api/payments/vnpay/callback
    
    API->>PaySvc: VerifySignature(callback_data)
    PaySvc-->>API: Valid
    
    API->>DB: SELECT * FROM billing_orders WHERE order_code=?
    API->>DB: UPDATE billing_orders SET status=PAID
    API->>DB: UPDATE billing_payments SET status=SUCCEEDED, paid_at=NOW()
    
    API->>SubSvc: ActivateSubscription(order_id)
    SubSvc->>DB: INSERT INTO subscriptions (status=ACTIVE, start_at, end_at)
    SubSvc->>DB: UPDATE coupons SET redeemed_count += 1
    SubSvc->>DB: INSERT INTO coupon_redemptions
    SubSvc->>DB: INSERT INTO notifications (subscription_activated)
    SubSvc->>DB: INSERT INTO audit_logs
    
    SubSvc-->>API: SubscriptionDto
    API-->>VNPay: 200 OK
    
    VNPay-->>Emp: Redirect back to success page
    
    Emp->>UI: Return to platform
    UI->>API: GET /api/subscriptions/me
    API->>DB: SELECT * FROM subscriptions WHERE user_id=?
    API-->>UI: SubscriptionDto
    UI-->>Emp: "Pro plan activated!"
```

---

## 6. Real-time Notification Flow (SignalR)

```mermaid
sequenceDiagram
    participant Client as Client Browser
    participant SignalR as SignalR Hub
    participant API as API Controller
    participant NotifSvc as NotificationService
    participant Redis as Redis PubSub
    participant DB as Database
    participant BgJob as Background Job
    
    Note over Client,BgJob: Establish Connection
    
    Client->>SignalR: Connect /hubs/notifications
    SignalR->>SignalR: Authenticate JWT
    SignalR->>Redis: Subscribe to user:{user_id}
    SignalR-->>Client: Connection established
    
    Note over Client,BgJob: Send Notification
    
    BgJob->>NotifSvc: SendNotification(user_id, template_key, vars)
    NotifSvc->>DB: SELECT * FROM notification_templates
    NotifSvc->>NotifSvc: Render template variables
    NotifSvc->>DB: INSERT INTO notifications
    
    NotifSvc->>Redis: PUBLISH user:{user_id} {notification_data}
    
    Redis->>SignalR: Message received
    SignalR->>Client: ReceiveNotification(notification)
    Client->>Client: Display toast notification
    Client->>Client: Update notification bell badge
    
    Note over Client,BgJob: Mark as Read
    
    Client->>API: PUT /api/notifications/{id}/read
    API->>DB: UPDATE notifications SET is_read=1, read_at=NOW()
    API-->>Client: 200 OK
    
    Client->>SignalR: NotificationRead(id)
    SignalR->>Client: UpdateBadgeCount(count)
```

---

## 7. Trust Score Recalculation (Background Job)

```mermaid
sequenceDiagram
    participant Cron as Hangfire Scheduler
    participant Job as TrustScoreJob
    participant Calc as TrustScoreCalculationService
    participant DB as Database
    
    Note over Cron,DB: Nightly Recalculation (2 AM)
    
    Cron->>Job: Execute RecalculateAllTrustScores()
    Job->>DB: SELECT id FROM users WHERE role IN (JOB_SEEKER, EMPLOYER)
    DB-->>Job: user_ids[]
    
    loop For each user_id
        Job->>Calc: RecalculateTrustScore(user_id)
        
        Calc->>DB: SELECT AVG(rating) FROM reviews WHERE to_user_id=?
        DB-->>Calc: average_rating: 4.5
        
        Calc->>DB: SELECT COUNT FROM applications WHERE seeker_id=? AND status=COMPLETED
        DB-->>Calc: completed_jobs: 15
        
        Calc->>DB: SELECT COUNT FROM applications WHERE ... status=CANCELLED
        DB-->>Calc: cancelled_jobs: 2
        
        Calc->>DB: SELECT COUNT FROM applications WHERE ... status=NO_SHOW
        DB-->>Calc: no_show_count: 0
        
        Calc->>DB: SELECT verified_badge FROM users WHERE id=?
        DB-->>Calc: verified_badge: 1
        
        Calc->>Calc: Calculate score
        Note right of Calc: score = (4.5/5 * 0.4) + (15/17 * 0.3) + (1 * 0.2) + (0.1)
        Note right of Calc: score = 0.36 + 0.265 + 0.2 + 0.1 = 0.925 * 100 = 92.5
        
        Calc->>Calc: Determine trust_level
        Note right of Calc: 92.5 → EXCELLENT
        
        Calc->>DB: UPDATE trust_score_cache SET trust_score=92.5, trust_level=EXCELLENT
        
        Calc-->>Job: Success
    end
    
    Job-->>Cron: Completed (1250 users processed)
```

---

## Summary of Key Flows

| Flow | Actors Involved | Complexity | Critical Path |
|------|----------------|------------|---------------|
| **Authentication** | User, API, Database | Medium | Yes |
| **Job Application** | Job Seeker, Employer, API | High | Yes |
| **Flash Job** | Employer, Background Jobs, FCM | High | Yes |
| **CCCD Verification** | Job Seeker, Staff, File Storage | High | Medium |
| **Subscription & Payment** | Employer, Payment Gateway | High | Medium |
| **Real-time Notifications** | All Users, SignalR, Redis | Medium | Low |
| **Trust Score Calculation** | Background Job, Database | Medium | Low |

---

## Performance Considerations

### Database Queries
- Use indexes for all foreign keys
- Spatial indexes for location queries
- Pagination for list endpoints

### Caching Strategy
- Redis cache for:
  - User profiles (TTL 1h)
  - Job listings (TTL 5min)
  - Plan features (TTL 1h)
  - Trust score (TTL 24h)

### Async Processing
- Background jobs for:
  - Email/SMS notifications
  - Trust score recalculation
  - Flash job matching
  - Data cleanup

### Rate Limiting
- Login: 5 attempts / 15 minutes
- API calls: 100 requests / minute
- Flash job posts: Check subscription limit

---

**Document Version:** 1.0  
**Last Updated:** January 5, 2026

