# VIỆC NHANH - REQUIREMENTS SPECIFICATION

**Version:** 1.0  
**Date:** January 5, 2026  
**Status:** Draft

---

## 1. EXECUTIVE SUMMARY

Việc Nhanh là nền tảng kết nối việc làm part-time/ngắn hạn cho thị trường Việt Nam, tập trung vào tốc độ kết nối, xác minh danh tính, và tuyển dụng theo vị trí địa lý. Platform giải quyết vấn đề tuyển dụng chậm, lừa đảo, và quy trình phức tạp trong lĩnh vực việc làm ngắn hạn.

**Core Value Proposition:**
- Kết nối việc làm trong vòng 24h
- Xác minh pháp lý cho cả Job Seeker và Employer
- Tuyển dụng dựa trên vị trí địa lý (location-based)
- Ứng tuyển 1-click không cần CV

---

## 2. FUNCTIONAL REQUIREMENTS

### 2.1 User Management & Authentication

#### FR-AUTH-001: User Registration
**Priority:** HIGH  
**Description:** System phải cho phép users đăng ký với 2 vai trò: Job Seeker và Employer.

**Acceptance Criteria:**
- User có thể đăng ký bằng email hoặc phone number
- Password phải có tối thiểu 8 ký tự, bao gồm chữ hoa, chữ thường, số
- System gửi OTP qua email/SMS để verify
- Role được chọn ngay lúc đăng ký (JOB_SEEKER hoặc EMPLOYER)
- Tạo unique handle (username) tự động hoặc cho phép custom

#### FR-AUTH-002: User Login
**Priority:** HIGH  
**Description:** Users có thể đăng nhập bằng email/phone và password.

**Acceptance Criteria:**
- Support login bằng email hoặc phone number
- Return JWT access token (expires 1h) và refresh token (expires 7 days)
- Implement token rotation cho refresh token
- Log login attempts (IP, timestamp, success/fail)
- Rate limiting: Max 5 failed attempts trong 15 phút

#### FR-AUTH-003: Password Reset
**Priority:** MEDIUM  
**Description:** Users có thể reset password qua email/SMS OTP.

**Acceptance Criteria:**
- Send OTP code (6 digits) với expiry 10 phút
- Max 3 OTP requests trong 1 giờ
- OTP chỉ dùng được 1 lần
- Password mới phải khác password cũ

#### FR-AUTH-004: Email/Phone Verification
**Priority:** HIGH  
**Description:** Verify ownership của email và phone number.

**Acceptance Criteria:**
- Send OTP ngay sau registration
- Cho phép resend OTP (cooldown 60s)
- Mark user.email_verified hoặc user.phone_verified = true
- Unverified users có restrictions (không thể apply/post job)

### 2.2 Job Seeker Features

#### FR-JS-001: Create/Update Profile
**Priority:** HIGH  
**Description:** Job Seeker có thể tạo và cập nhật profile cá nhân.

**Acceptance Criteria:**
- Fields: display_name, avatar, bio, education_summary
- Set base_location (lat/lng) từ address hoặc current location
- Set preferred_radius_km (default 5km, max 50km)
- Upload avatar (max 5MB, formats: jpg, png, webp)

#### FR-JS-002: Manage Skills
**Priority:** MEDIUM  
**Description:** Job Seeker có thể add/remove skills với level rating.

**Acceptance Criteria:**
- Select skills từ predefined list (50+ skills)
- Set skill level 1-5 (Optional, Beginner, Intermediate, Advanced, Expert)
- Maximum 20 skills per user
- Display skills on profile và trong applications

#### FR-JS-003: Set Availability Schedule
**Priority:** MEDIUM  
**Description:** Set lịch rảnh theo tuần (recurring weekly schedule).

**Acceptance Criteria:**
- Set time slots cho từng ngày (0=Sunday đến 6=Saturday)
- Multiple time slots per day (VD: 8AM-12PM và 2PM-6PM)
- Start time phải < end time
- Can enable/disable specific time slots

#### FR-JS-004: Search Jobs
**Priority:** HIGH  
**Description:** Tìm kiếm việc làm với filters và sorting.

**Acceptance Criteria:**
- Search by: keyword, category, location (radius), salary range
- Sort by: distance, date posted, salary, employer rating
- Pagination: 20 jobs per page
- Display distance từ user location
- Highlight flash jobs và verified employers

#### FR-JS-005: View Job Details
**Priority:** HIGH  
**Description:** Xem chi tiết tin tuyển dụng.

**Acceptance Criteria:**
- Display: title, description, salary, location, shift time
- Show employer info: business name, rating, verified badge
- Show required skills match với user skills
- Display positions available vs filled
- Show application deadline (cho flash jobs)

#### FR-JS-006: Quick Apply to Job
**Priority:** HIGH  
**Description:** Ứng tuyển 1-click sử dụng profile hiện tại.

**Acceptance Criteria:**
- Button "Apply Now" (disable nếu đã apply)
- Optional: Add short note (max 500 chars)
- Auto-attach user profile snapshot (name, phone)
- Create application with status PENDING
- Send notification cho employer
- Prevent duplicate applications (unique constraint)

#### FR-JS-007: View My Applications
**Priority:** HIGH  
**Description:** Xem danh sách applications đã submit.

**Acceptance Criteria:**
- List applications với status: PENDING, ACCEPTED, REJECTED, CANCELLED, COMPLETED
- Filter by status và date range
- Show job info và employer response time
- Allow cancel application (nếu status = PENDING)

#### FR-JS-008: Submit CCCD for Verification
**Priority:** HIGH  
**Description:** Upload CCCD để xác minh danh tính.

**Acceptance Criteria:**
- Upload 4 images: CCCD front, CCCD back, portrait, live selfie
- Extract info: full_name, date_of_birth, gender, CCCD number
- Hash CCCD number với SHA-256 + salt
- Store masked CCCD (***1234)
- Status: PENDING → Staff review → APPROVED/REJECTED
- Approved users get verified_badge

#### FR-JS-009: Rate Employer After Job Completion
**Priority:** MEDIUM  
**Description:** Đánh giá employer sau khi hoàn thành công việc.

**Acceptance Criteria:**
- Only available khi application status = COMPLETED
- Rating: 1-5 stars (required)
- Comment: max 1000 chars (optional)
- One review per job application
- Review public, hiển thị trên employer profile

### 2.3 Employer Features

#### FR-EMP-001: Create/Update Business Profile
**Priority:** HIGH  
**Description:** Employer tạo profile doanh nghiệp.

**Acceptance Criteria:**
- Select legal type: INDIVIDUAL, HOUSEHOLD_BUSINESS, COMPANY
- Fields: business_name, business_type, business_phone, business_email
- Set business_location (lat/lng) từ address
- Upload business documents (optional for verification)

#### FR-EMP-002: Post Job
**Priority:** HIGH  
**Description:** Đăng tin tuyển dụng mới.

**Acceptance Criteria:**
- Fields: title (max 180), description (rich text), category
- Job type: HOURLY hoặc SHIFT
- Salary: min/max range in VND
- Shift time: start/end datetime (cho SHIFT jobs)
- Location: address + lat/lng (default = business location)
- Positions available: số lượng cần tuyển (min 1)
- Required skills: select multiple
- Upload images/videos (max 5 media files)
- Auto-set employer_verified flag từ user.verified_badge
- Default status: OPEN, expires_at: +30 days

#### FR-EMP-003: Post Flash Job
**Priority:** HIGH  
**Description:** Đăng tin tuyển gấp với ưu tiên cao.

**Acceptance Criteria:**
- Same fields như regular job
- Set is_flash_job = true
- Set flash_deadline_at (2-24 hours from now)
- Require active subscription với FLASH_JOBS_PER_MONTH > 0
- Check usage limit trước khi post
- Auto-send push notifications cho nearby job seekers
- Priority display trong search results
- Auto-close khi expired

#### FR-EMP-004: Manage Posted Jobs
**Priority:** HIGH  
**Description:** Xem và quản lý các tin đã đăng.

**Acceptance Criteria:**
- List all jobs với status: OPEN, CLOSED, EXPIRED, BLOCKED
- Show stats: views, applications, positions filled
- Actions: Edit, Close, Delete (soft delete)
- Auto-close job khi positions_filled >= positions_available
- Can reopen closed job (if not expired và có subscription limit)

#### FR-EMP-005: View Applications for Job
**Priority:** HIGH  
**Description:** Xem danh sách ứng viên cho từng job.

**Acceptance Criteria:**
- List applications với job seeker info: name, phone, skills, rating
- Sort by: date applied, rating, skill match
- Filter by status
- Show skill match percentage
- Quick actions: Accept, Reject

#### FR-EMP-006: Accept/Reject Application
**Priority:** HIGH  
**Description:** Chấp nhận hoặc từ chối ứng viên.

**Acceptance Criteria:**
- Accept: Change status PENDING → ACCEPTED
- Accept: Increment job.positions_filled
- Accept: Send notification + SMS cho job seeker với employer contact
- Accept: Auto-close job nếu positions filled = positions available
- Reject: Change status PENDING → REJECTED
- Reject: Optional rejection note (max 500 chars)
- Reject: Send notification cho job seeker
- Cannot accept more than positions_available

#### FR-EMP-007: Mark Application as Completed
**Priority:** MEDIUM  
**Description:** Đánh dấu công việc đã hoàn thành.

**Acceptance Criteria:**
- Change status ACCEPTED → COMPLETED
- Set completed_at timestamp
- Trigger review request notification cho cả 2 bên
- Update trust score metrics

#### FR-EMP-008: Submit Business Verification Documents
**Priority:** MEDIUM  
**Description:** Upload giấy tờ pháp lý để verify doanh nghiệp.

**Acceptance Criteria:**
- Upload documents: Business License, Tax Certificate, Storefront Photo, Owner Selfie
- Add representative info: full_name, position, phone, CCCD (hashed)
- Status: UNVERIFIED → PENDING → APPROVED/REJECTED
- Approved: Set verified_badge = true
- Approved: All posted jobs get employer_verified = true

#### FR-EMP-009: Subscribe to Plan
**Priority:** MEDIUM  
**Description:** Đăng ký gói dịch vụ cao cấp.

**Acceptance Criteria:**
- View available plans: Free, Basic, Pro
- Compare features: post_jobs_per_month, flash_jobs, priority_listing
- Select plan → Create billing order
- Redirect to payment gateway (VNPay/Momo/ZaloPay)
- Auto-activate subscription on payment success
- Set subscription start_at, end_at based on billing period

#### FR-EMP-010: View Subscription Usage
**Priority:** LOW  
**Description:** Xem usage stats của subscription hiện tại.

**Acceptance Criteria:**
- Display: plan name, period (start → end), auto_renew status
- Usage stats: jobs posted this month, flash jobs used, remaining quota
- Warning khi approaching limit (>80%)
- Upgrade button nếu limit reached

### 2.4 Staff Features

#### FR-STAFF-001: View Pending Verifications
**Priority:** HIGH  
**Description:** Staff xem danh sách pending verifications.

**Acceptance Criteria:**
- Separate queues: Identity (CCCD) và Business verifications
- Sort by: submitted date (oldest first)
- Filter by: verification_status
- Show count badges (Pending: 15)

#### FR-STAFF-002: Verify CCCD Submission
**Priority:** HIGH  
**Description:** Staff duyệt CCCD submissions.

**Acceptance Criteria:**
- View uploaded images: front, back, portrait, selfie
- View extracted info: full_name, DOB, CCCD masked
- Actions: Approve or Reject
- Reject: Require reason (max 500 chars)
- Approve: Set citizen_identities.verification_status = APPROVED
- Approve: Set users.verified_badge = true
- Log action in audit_logs

#### FR-STAFF-003: Verify Business Submission
**Priority:** HIGH  
**Description:** Staff duyệt business verification documents.

**Acceptance Criteria:**
- View business info: legal type, business name, tax code, documents
- View representative info và CCCD
- Verify documents authenticity
- Actions: Approve or Reject
- Approve: Set employer_profiles.verified_badge = true
- Approve: Sync to users.verified_badge
- Reject: Require reason
- Log action in audit_logs

#### FR-STAFF-004: View Reports Queue
**Priority:** HIGH  
**Description:** Staff xem reports từ users.

**Acceptance Criteria:**
- List reports with target_type: USER, JOB, APPLICATION, REVIEW
- Sort by: date (newest first), category
- Filter by: status (OPEN, IN_REVIEW, RESOLVED), category
- Show reporter info, target info, description, evidence URLs

#### FR-STAFF-005: Resolve Report
**Priority:** HIGH  
**Description:** Staff xử lý report.

**Acceptance Criteria:**
- Review report details và evidence
- Actions: Resolve (valid) or Reject (invalid)
- Resolve: Add resolution note (max 500 chars)
- Resolve: Optional actions: warn user, suspend user, block job, remove content
- Reject: Add reason
- Send notification cho reporter
- Log action in audit_logs

#### FR-STAFF-006: Flag Suspicious Content
**Priority:** MEDIUM  
**Description:** Staff flag users/jobs nghi ngờ gian lận.

**Acceptance Criteria:**
- Mark job as is_scam_suspected = true
- Set job.moderation_status = UNDER_REVIEW
- Mark user in trust_score_cache as is_flagged = true
- Lower trust_score by 20 points
- Notify admin for review
- Add note explaining reason

### 2.5 Admin Features

#### FR-ADMIN-001: View System Dashboard
**Priority:** MEDIUM  
**Description:** Admin dashboard với key metrics.

**Acceptance Criteria:**
- User stats: total users, new users this month, by role
- Job stats: active jobs, applications, completion rate
- Revenue stats: subscriptions, orders, revenue this month
- Charts: user growth, revenue trend (6 months)
- Alerts: pending verifications, unresolved reports

#### FR-ADMIN-002: Manage Users
**Priority:** HIGH  
**Description:** Admin quản lý users.

**Acceptance Criteria:**
- List all users với filters: role, status, verified_badge
- Search by: email, phone, name, handle
- View user details: profile, trust score, activity history
- Actions: Suspend, Reactivate, Delete (soft)
- Suspend: Require reason, set status = SUSPENDED
- All actions logged in audit_logs

#### FR-ADMIN-003: Manage Jobs
**Priority:** MEDIUM  
**Description:** Admin moderate jobs.

**Acceptance Criteria:**
- List all jobs với filters: status, moderation_status, scam_suspected
- Search by: title, employer, location
- View job details + application stats
- Actions: Block job, Remove job, Flag as scam
- Block: Set status = BLOCKED, notify employer
- Log all actions

#### FR-ADMIN-004: Manage Subscription Plans
**Priority:** MEDIUM  
**Description:** Admin tạo/sửa subscription plans.

**Acceptance Criteria:**
- List plans: code, name, price, billing period, target role
- Create new plan: name, description, price, period (DAY/WEEK/MONTH/YEAR)
- Edit plan features: set feature values (INT/BOOL/STRING)
- Activate/deactivate plan
- Cannot delete plan có active subscriptions

#### FR-ADMIN-005: Manage Feature Definitions
**Priority:** LOW  
**Description:** Admin define features cho subscription system.

**Acceptance Criteria:**
- List features: feature_key, name, value_type, default_value
- Create feature: unique key, name, description, type (BOOL/INT/STRING)
- Edit feature metadata
- Deactivate feature
- Cannot delete feature đang được dùng trong plan_features

#### FR-ADMIN-006: Manage Notification Templates
**Priority:** LOW  
**Description:** Admin tạo/sửa notification templates.

**Acceptance Criteria:**
- List templates: template_key, title, type, channels
- Create template: unique key, title/body templates, type, channels
- Use variables: {{job_title}}, {{location}}, {{salary}}, {{user_name}}
- Test template rendering with sample data
- Activate/deactivate template

#### FR-ADMIN-007: View Audit Logs
**Priority:** MEDIUM  
**Description:** Admin xem audit logs cho compliance.

**Acceptance Criteria:**
- List all logged actions: actor, action, entity_type, entity_id, timestamp
- Filter by: actor, date range, entity_type, action
- Search by entity_id
- Export logs to CSV
- Display metadata JSON (formatted)
- Cannot edit or delete logs

### 2.6 Review & Rating System

#### FR-REV-001: Create Review
**Priority:** MEDIUM  
**Description:** Users có thể review nhau sau job completion.

**Acceptance Criteria:**
- Only after application status = COMPLETED
- Rating: 1-5 stars (required)
- Comment: max 1000 chars (optional)
- Unique: One review per job per user pair
- Cannot review self
- Both sides can review: Job Seeker → Employer và Employer → Job Seeker

#### FR-REV-002: View Reviews
**Priority:** MEDIUM  
**Description:** Display reviews trên user profile.

**Acceptance Criteria:**
- Show average rating và total review count
- List individual reviews: rating, comment, reviewer name, date
- Pagination: 10 reviews per page
- Sort by: date (newest first)

#### FR-REV-003: Report Review
**Priority:** LOW  
**Description:** Report fake/spam reviews.

**Acceptance Criteria:**
- Button "Report" trên mỗi review
- Select category: FAKE_REVIEW, HARASSMENT, SPAM
- Add description (max 1000 chars)
- Upload evidence (optional)
- Create report với target_type = REVIEW
- Staff will review

### 2.7 Trust Score System

#### FR-TRUST-001: Calculate Trust Score
**Priority:** LOW  
**Description:** Background service tính trust score.

**Acceptance Criteria:**
- Triggers: new review, application completed/no_show, verified badge changed
- Algorithm: weighted average
  - Average rating: 40%
  - Completion rate: 30%
  - Verified badge: 20%
  - Account tenure: 10%
- Score range: 0-100
- Trust levels: LOW (0-40), NEUTRAL (41-60), GOOD (61-80), EXCELLENT (81-100)
- Update trust_score_cache table
- Recalculate nightly for all active users

#### FR-TRUST-002: Display Trust Score
**Priority:** LOW  
**Description:** Show trust score và level trên profile.

**Acceptance Criteria:**
- Display: trust_level badge với color coding
- Show numeric score (ex: 75/100)
- Show breakdown: reviews (4.5★), completed jobs (15)
- Verified badge prominently displayed
- Low trust users show warning

### 2.8 Notification System

#### FR-NOTIF-001: Send Notifications
**Priority:** HIGH  
**Description:** System gửi notifications qua multiple channels.

**Acceptance Criteria:**
- Channels: IN_APP, PUSH, EMAIL, SMS
- Use templates từ notification_templates
- Render variables: {{job_title}}, {{location}}, etc.
- Queue-based: async processing
- Retry failed notifications (max 3 retries)
- Log all notification attempts

#### FR-NOTIF-002: View Notifications
**Priority:** HIGH  
**Description:** Users xem in-app notifications.

**Acceptance Criteria:**
- Notification bell icon với unread count badge
- Dropdown list: latest 10 notifications
- Mark as read on click
- Link to relevant page (job, application, etc.)
- Pagination: 20 per page on dedicated page
- Filter by: read/unread, type

#### FR-NOTIF-003: Push Notifications
**Priority:** MEDIUM  
**Description:** Browser push notifications.

**Acceptance Criteria:**
- Request permission on login
- Store device token (FCM)
- Send via Firebase Cloud Messaging
- Click notification → navigate to relevant page
- Support IOS, ANDROID, WEB platforms

### 2.9 Search & Discovery

#### FR-SEARCH-001: Location-Based Search
**Priority:** HIGH  
**Description:** Tìm jobs gần vị trí hiện tại.

**Acceptance Criteria:**
- Use browser geolocation API
- Query jobs trong radius (5-50km)
- Use MySQL spatial index: ST_Distance_Sphere
- Sort by distance (nearest first)
- Display distance on job cards
- Map view với job markers

#### FR-SEARCH-002: Filter Jobs
**Priority:** HIGH  
**Description:** Advanced filtering.

**Acceptance Criteria:**
- Filters: category, salary range, job type (HOURLY/SHIFT), flash jobs only
- Verified employers only toggle
- Date posted: today, this week, this month
- Multiple filters combinable
- Show active filter tags (removable)
- Filter count: "Showing 25 of 150 jobs"

#### FR-SEARCH-003: Save Search
**Priority:** LOW  
**Description:** Save search criteria for reuse.

**Acceptance Criteria:**
- Button "Save Search"
- Name saved search
- Max 5 saved searches per user
- Quick access from sidebar
- Edit/delete saved searches
- Optional: Email alerts for new matches

### 2.10 Payment & Billing

#### FR-PAY-001: Create Order
**Priority:** MEDIUM  
**Description:** Tạo order khi subscribe plan.

**Acceptance Criteria:**
- Calculate amount: plan price - discount (nếu có coupon)
- Generate unique order_code
- Set status = PENDING
- Store user_id, plan_id, amounts
- Return order details

#### FR-PAY-002: Process Payment
**Priority:** MEDIUM  
**Description:** Integrate payment gateways.

**Acceptance Criteria:**
- Support: VNPay, Momo, ZaloPay
- Redirect to payment gateway với order info
- Handle IPN callback (verify signature)
- Update order status: PENDING → PAID/FAILED
- Idempotency: use unique idempotency_key
- Store raw_payload_json for debugging

#### FR-PAY-003: Activate Subscription
**Priority:** MEDIUM  
**Description:** Auto-activate sau payment success.

**Acceptance Criteria:**
- Create subscription record: user_id, plan_id
- Calculate start_at (now), end_at (now + billing period)
- Set status = ACTIVE
- Initialize usage counters
- Send confirmation email + notification
- Issue invoice (optional)

#### FR-PAY-004: Apply Coupon
**Priority:** LOW  
**Description:** Apply discount coupon.

**Acceptance Criteria:**
- Validate coupon: code exists, is_active, not expired
- Check max_redemptions limit
- Check user hasn't used coupon (unique per user)
- Calculate discount: PERCENT or AMOUNT
- Apply discount to order
- Increment redeemed_count
- Create coupon_redemptions record

---

## 3. NON-FUNCTIONAL REQUIREMENTS

### 3.1 Performance

#### NFR-PERF-001: Response Time
**Priority:** HIGH  
**Requirement:** 95% of API requests phải respond trong < 500ms (measured at server).

**Measurement:**
- Use Application Insights/CloudWatch
- Monitor P95, P99 latency
- Alert nếu P95 > 1s

#### NFR-PERF-002: Database Query Performance
**Priority:** HIGH  
**Requirement:** Database queries < 100ms average.

**Implementation:**
- Proper indexes trên all foreign keys
- Spatial index cho location queries
- Use Dapper cho complex queries
- Enable query logging để identify slow queries

#### NFR-PERF-003: Concurrent Users
**Priority:** MEDIUM  
**Requirement:** Support 1000 concurrent users.

**Implementation:**
- Load testing với 1000 virtual users
- Horizontal scaling với load balancer
- Connection pooling

#### NFR-PERF-004: Search Performance
**Priority:** HIGH  
**Requirement:** Location-based search < 200ms cho radius 10km.

**Implementation:**
- MySQL spatial index
- Cache popular searches (Redis, TTL 5 min)
- Pagination (limit 20 results)

### 3.2 Security

#### NFR-SEC-001: Authentication
**Priority:** HIGH  
**Requirement:** Secure authentication với JWT.

**Implementation:**
- JWT với RS256 algorithm
- Access token expiry: 1 hour
- Refresh token expiry: 7 days, rotation on use
- Store refresh token hash only
- Revoke tokens on logout

#### NFR-SEC-002: Password Security
**Priority:** HIGH  
**Requirement:** Passwords encrypted với industry standard.

**Implementation:**
- BCrypt với cost factor 12
- Salt auto-generated per password
- Never log or display passwords
- Enforce strong password policy

#### NFR-SEC-003: Data Encryption
**Priority:** HIGH  
**Requirement:** Sensitive data encrypted at rest và in transit.

**Implementation:**
- HTTPS only (TLS 1.2+)
- Hash CCCD numbers, tax codes với SHA-256 + salt
- Store masked versions only (***1234)
- Encrypt database backups

#### NFR-SEC-004: SQL Injection Prevention
**Priority:** HIGH  
**Requirement:** No SQL injection vulnerabilities.

**Implementation:**
- Use EF Core parameterized queries
- Validate all inputs
- Use prepared statements cho raw SQL (Dapper)

#### NFR-SEC-005: XSS Prevention
**Priority:** HIGH  
**Requirement:** Prevent Cross-Site Scripting attacks.

**Implementation:**
- Razor auto-escapes output
- Content Security Policy headers
- Validate và sanitize user inputs
- Encode output when rendering

#### NFR-SEC-006: CSRF Protection
**Priority:** HIGH  
**Requirement:** Prevent Cross-Site Request Forgery.

**Implementation:**
- Anti-forgery tokens cho all POST/PUT/DELETE
- Validate tokens server-side
- SameSite cookie attribute

#### NFR-SEC-007: Rate Limiting
**Priority:** MEDIUM  
**Requirement:** Prevent abuse via rate limiting.

**Implementation:**
- IP-based: 100 requests/minute per IP
- User-based: 1000 requests/hour per user
- Endpoint-specific: Login 5 attempts/15 min
- Return 429 Too Many Requests

### 3.3 Scalability

#### NFR-SCALE-001: Horizontal Scaling
**Priority:** MEDIUM  
**Requirement:** Application phải scale horizontally.

**Implementation:**
- Stateless API design
- Session data in Redis (not in-memory)
- Load balancer (Azure LB / AWS ALB)
- Auto-scaling based on CPU/Memory

#### NFR-SCALE-002: Database Scalability
**Priority:** MEDIUM  
**Requirement:** Database handle growth đến 1M users.

**Implementation:**
- Proper indexes
- Partitioning cho large tables (audit_logs)
- Read replicas cho read-heavy workloads
- Connection pooling

#### NFR-SCALE-003: File Storage Scalability
**Priority:** MEDIUM  
**Requirement:** Support millions of uploaded files.

**Implementation:**
- Use cloud storage (Azure Blob / S3)
- CDN cho static assets
- Generate signed URLs (expiry 1 hour)
- Compress images on upload

### 3.4 Availability & Reliability

#### NFR-AVAIL-001: Uptime
**Priority:** HIGH  
**Requirement:** 99.5% uptime (< 3.65 hours downtime/month).

**Measurement:**
- Uptime monitoring (Pingdom, UptimeRobot)
- Health check endpoint: GET /health
- Alert on downtime

#### NFR-AVAIL-002: Backup & Recovery
**Priority:** HIGH  
**Requirement:** Daily backups với point-in-time recovery.

**Implementation:**
- Automated daily backups (retained 30 days)
- Transaction logs backup (every 15 min)
- Test restore monthly
- RTO: 1 hour, RPO: 15 minutes

#### NFR-AVAIL-003: Graceful Degradation
**Priority:** MEDIUM  
**Requirement:** System continues functioning với reduced features khi services down.

**Implementation:**
- Fallback values khi cache unavailable
- Queue notifications nếu email service down
- Display cached data nếu DB slow

### 3.5 Usability

#### NFR-USE-001: Response Time (User Perspective)
**Priority:** HIGH  
**Requirement:** Pages load < 2 seconds.

**Implementation:**
- Lazy loading images
- Minify CSS/JS
- Response compression (gzip)
- CDN for static assets

#### NFR-USE-002: Mobile Responsive
**Priority:** HIGH  
**Requirement:** UI responsive trên mobile, tablet, desktop.

**Implementation:**
- Bootstrap 5 responsive grid
- Test trên iOS Safari, Android Chrome
- Touch-friendly UI elements (min 44x44px)
- Mobile-first design approach

#### NFR-USE-003: Accessibility
**Priority:** MEDIUM  
**Requirement:** WCAG 2.1 Level AA compliance.

**Implementation:**
- Semantic HTML
- ARIA labels
- Keyboard navigation
- Alt text cho images
- Contrast ratio >= 4.5:1

#### NFR-USE-004: Browser Compatibility
**Priority:** MEDIUM  
**Requirement:** Support modern browsers.

**Supported:**
- Chrome 100+
- Firefox 100+
- Safari 15+
- Edge 100+

### 3.6 Maintainability

#### NFR-MAINT-001: Code Quality
**Priority:** MEDIUM  
**Requirement:** Clean, maintainable code.

**Implementation:**
- Follow Clean Architecture principles
- SOLID principles
- Unit test coverage >= 70%
- Code reviews required
- Consistent naming conventions

#### NFR-MAINT-002: Documentation
**Priority:** MEDIUM  
**Requirement:** Comprehensive documentation.

**Deliverables:**
- API documentation (Swagger)
- Architecture diagrams
- Database schema documentation
- Developer setup guide
- Deployment runbook

#### NFR-MAINT-003: Logging
**Priority:** HIGH  
**Requirement:** Comprehensive logging for debugging.

**Implementation:**
- Structured logging (JSON format)
- Log levels: DEBUG, INFO, WARN, ERROR
- Correlation IDs per request
- Centralized log aggregation (ELK/CloudWatch)
- Retention: 90 days

#### NFR-MAINT-004: Monitoring
**Priority:** HIGH  
**Requirement:** Real-time monitoring và alerting.

**Implementation:**
- Application Insights / CloudWatch
- Metrics: request rate, error rate, latency, CPU, memory
- Alerts: error rate > 5%, latency P95 > 1s
- Dashboard với key metrics

### 3.7 Legal & Compliance

#### NFR-LEGAL-001: Data Privacy (GDPR-like)
**Priority:** HIGH  
**Requirement:** Protect user privacy.

**Implementation:**
- Collect minimum necessary data
- Privacy policy page
- User consent for data processing
- Right to delete account (GDPR Article 17)
- Data export capability

#### NFR-LEGAL-002: Audit Trail
**Priority:** HIGH  
**Requirement:** Log critical operations for compliance.

**Logged Operations:**
- User registration, login, password change
- Verification approvals/rejections
- User suspension/deletion
- Payment transactions
- Report resolutions

#### NFR-LEGAL-003: Terms of Service
**Priority:** MEDIUM  
**Requirement:** Legal protection cho platform.

**Deliverables:**
- Terms of Service page
- Accept ToS during registration
- Store acceptance timestamp

---

## 4. USER STORIES

### 4.1 Job Seeker Stories

**US-JS-001:** As a job seeker, I want to quickly find part-time jobs near me so that I can work close to home.

**US-JS-002:** As a job seeker, I want to apply to jobs with one click so that I don't waste time creating CVs.

**US-JS-003:** As a job seeker, I want to verify my identity so that employers trust me.

**US-JS-004:** As a job seeker, I want to see my skill match percentage for each job so that I know my chances.

**US-JS-005:** As a job seeker, I want to receive notifications for flash jobs near me so that I don't miss urgent opportunities.

**US-JS-006:** As a job seeker, I want to rate employers after completing work so that other seekers can benefit from my experience.

**US-JS-007:** As a job seeker, I want to see employer ratings and verified badges so that I can avoid scams.

**US-JS-008:** As a job seeker, I want to track my application status so that I know when to follow up.

### 4.2 Employer Stories

**US-EMP-001:** As an employer, I want to post jobs quickly without complex forms so that I can get applicants fast.

**US-EMP-002:** As an employer, I want to post flash jobs for urgent needs so that I can fill positions within hours.

**US-EMP-003:** As an employer, I want to verify my business so that job seekers trust my job postings.

**US-EMP-004:** As an employer, I want to see applicants' verified status and ratings so that I can hire trustworthy people.

**US-EMP-005:** As an employer, I want to accept multiple applicants for one job so that I can hire several people at once.

**US-EMP-006:** As an employer, I want my job to auto-close when filled so that I don't get unnecessary applications.

**US-EMP-007:** As an employer, I want to upgrade my plan so that I can post more jobs and flash jobs.

**US-EMP-008:** As an employer, I want to see analytics on my job postings so that I can improve my hiring.

### 4.3 Staff Stories

**US-STAFF-001:** As staff, I want to review CCCD submissions efficiently so that I can verify many users per day.

**US-STAFF-002:** As staff, I want to flag suspicious jobs so that I can protect job seekers from scams.

**US-STAFF-003:** As staff, I want to resolve user reports quickly so that I can maintain platform quality.

**US-STAFF-004:** As staff, I want to see a queue of pending tasks so that I can prioritize my work.

### 4.4 Admin Stories

**US-ADMIN-001:** As admin, I want to view system health metrics so that I can ensure platform stability.

**US-ADMIN-002:** As admin, I want to suspend malicious users so that I can protect the community.

**US-ADMIN-003:** As admin, I want to create subscription plans so that I can monetize the platform.

**US-ADMIN-004:** As admin, I want to customize notification templates so that I can improve user engagement.

**US-ADMIN-005:** As admin, I want to view audit logs so that I can investigate issues and ensure compliance.

---

## 5. SYSTEM CONSTRAINTS

### 5.1 Technical Constraints

- **Platform:** ASP.NET Core 8.0+
- **Database:** MySQL 8.0.16+ (for CHECK constraints và spatial features)
- **Language:** C# 12
- **Hosting:** Azure App Service hoặc AWS EC2
- **Browser:** Modern browsers only (no IE support)

### 5.2 Business Constraints

- **Geography:** Vietnam only (initially)
- **Language:** Vietnamese (primary), English (future)
- **Currency:** VND only
- **Payment Gateways:** VNPay, Momo, ZaloPay (Vietnam-based)

### 5.3 Resource Constraints

- **Development Team:** 1-2 developers
- **Budget:** Limited (use open-source tools)
- **Timeline:** 3-4 months MVP

---

## 6. ASSUMPTIONS & DEPENDENCIES

### 6.1 Assumptions

- Users have smartphones với GPS capability
- Users have valid email addresses hoặc phone numbers
- Employers have legitimate business registration
- Users consent to location tracking

### 6.2 Dependencies

**External Services:**
- **Email:** SendGrid API
- **SMS:** Twilio hoặc VNPT SMS Gateway
- **Push Notifications:** Firebase Cloud Messaging
- **Maps:** Google Maps API hoặc OpenStreetMap
- **Payment:** VNPay, Momo, ZaloPay APIs
- **File Storage:** Azure Blob Storage hoặc AWS S3

**Libraries:**
- **Backend:** EF Core, MediatR, FluentValidation, Hangfire
- **Frontend:** Bootstrap 5, jQuery, SignalR

---

## 7. ACCEPTANCE CRITERIA SUMMARY

### Phase 0 (MVP) - Must Have
- [x] User registration & login (Job Seeker, Employer)
- [x] Job posting (basic)
- [x] Job search (keyword, location)
- [x] Quick apply
- [x] Application management
- [x] Basic notifications

### Phase 1 - Should Have
- [x] CCCD verification
- [x] Business verification
- [x] Flash jobs
- [x] Reviews & ratings
- [x] Trust score system

### Phase 2 - Could Have
- [x] Subscription plans
- [x] Payment integration
- [x] Advanced analytics
- [x] Real-time notifications (SignalR)

### Phase 3 - Won't Have (Initially)
- [ ] Mobile native apps
- [ ] Multi-language support
- [ ] Advanced AI matching
- [ ] Video interviews

---

## 8. GLOSSARY

| Term | Definition |
|------|------------|
| **Job Seeker** | User looking for part-time/short-term work |
| **Employer** | User posting job opportunities |
| **Staff** | Platform employee performing moderation and verification |
| **Admin** | Platform administrator với full access |
| **Flash Job** | Urgent job posting requiring immediate fill (2-24h) |
| **Quick Apply** | One-click application using saved profile |
| **Trust Score** | 0-100 score reflecting user reliability |
| **CCCD** | Căn Cước Công Dân (Vietnamese National ID Card) |
| **Location-based** | Features using geographic coordinates (lat/lng) |
| **Spatial Index** | Database index for efficient geographic queries |

---

## 9. REVISION HISTORY

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2026-01-05 | AI Assistant | Initial requirements specification |

---

**Document Status:** APPROVED FOR DEVELOPMENT  
**Next Review Date:** After Phase 1 completion

