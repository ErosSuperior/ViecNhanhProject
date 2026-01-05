# VIỆC NHANH - ENTITY RELATIONSHIP DIAGRAM

This document contains the complete Entity-Relationship Diagram for the Việc Nhanh database schema, visualized using Mermaid.

---

## Complete ER Diagram

```mermaid
erDiagram
    %% Core User Management
    users ||--o| user_handles : has
    users ||--o| job_seeker_profiles : "has (if JOB_SEEKER)"
    users ||--o| employer_profiles : "has (if EMPLOYER)"
    users ||--o| citizen_identities : "has (if JOB_SEEKER)"
    users ||--o| trust_score_cache : has
    
    %% Job Seeker Related
    job_seeker_profiles ||--o{ job_seeker_skills : has
    job_seeker_profiles ||--o{ job_seeker_availability : has
    skills ||--o{ job_seeker_skills : "used by"
    
    %% Citizen Identity (CCCD)
    citizen_identities ||--o{ citizen_identity_documents : has
    users ||--o| citizen_identities : verifies
    
    %% Employer Related
    employer_profiles ||--o{ employer_representatives : has
    employer_profiles ||--o{ employer_verification_documents : has
    users ||--o| employer_profiles : verifies
    
    %% Jobs
    users ||--o{ jobs : posts
    job_categories ||--o{ jobs : categorizes
    jobs ||--o{ job_required_skills : requires
    skills ||--o{ job_required_skills : "required for"
    jobs ||--o{ job_media : has
    
    %% Applications
    jobs ||--o{ applications : receives
    users ||--o{ applications : submits
    applications ||--o{ reviews : generates
    
    %% Reviews
    users ||--o{ reviews : "writes (from)"
    users ||--o{ reviews : "receives (to)"
    jobs ||--o{ reviews : "about"
    
    %% Notifications
    notification_templates ||--o{ notifications : "uses template"
    users ||--o{ notifications : receives
    
    %% Reports
    users ||--o{ reports : submits
    users ||--o| reports : resolves
    reports ||--o{ report_evidence : has
    
    %% Security & Auth
    users ||--o{ auth_refresh_tokens : has
    users ||--o{ auth_otps : receives
    users ||--o{ auth_login_attempts : logs
    users ||--o{ device_tokens : registers
    
    %% Subscriptions & Billing
    plans ||--o{ subscriptions : "subscribed to"
    plans ||--o{ plan_features : defines
    feature_definitions ||--o{ plan_features : "defines features"
    users ||--o{ subscriptions : subscribes
    subscriptions ||--o{ subscription_usages : tracks
    users ||--o{ billing_orders : places
    plans ||--o{ billing_orders : "ordered"
    subscriptions ||--o| billing_orders : "creates"
    billing_orders ||--o{ billing_payments : "paid by"
    coupons ||--o{ billing_orders : "applied to"
    coupons ||--o{ coupon_redemptions : "redeemed in"
    users ||--o{ coupon_redemptions : redeems
    
    %% Audit
    users ||--o{ audit_logs : "performs action"
    
    %% Entity Details
    users {
        bigint id PK
        string email UK
        string phone UK
        string password_hash
        string role
        string status
        string display_name
        string avatar_url
        boolean email_verified
        boolean phone_verified
        boolean verified_badge
        datetime verified_at
        datetime last_login_at
        string last_login_ip
        datetime created_at
        datetime updated_at
        datetime deleted_at
    }
    
    user_handles {
        bigint user_id PK_FK
        string handle UK
        datetime created_at
    }
    
    job_seeker_profiles {
        bigint user_id PK_FK
        text bio
        string education_summary
        int preferred_radius_km
        boolean is_available
        point base_location
        datetime created_at
        datetime updated_at
    }
    
    job_seeker_skills {
        bigint user_id PK_FK
        bigint skill_id PK_FK
        tinyint level
        datetime created_at
    }
    
    job_seeker_availability {
        bigint id PK
        bigint user_id FK
        tinyint day_of_week
        time start_time
        time end_time
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    
    skills {
        bigint id PK
        string name UK
        string category
        boolean is_active
        datetime created_at
    }
    
    citizen_identities {
        bigint id PK
        bigint user_id FK_UK
        string full_name
        date date_of_birth
        string gender
        string nationality
        char cccd_hash UK
        string cccd_masked
        string place_of_origin
        string place_of_residence
        date issue_date
        string issue_place
        string verification_status
        datetime verified_at
        bigint verified_by FK
        datetime created_at
        datetime updated_at
    }
    
    citizen_identity_documents {
        bigint id PK
        bigint citizen_identity_id FK
        string document_type
        string file_url
        datetime created_at
    }
    
    employer_profiles {
        bigint user_id PK_FK
        string employer_legal_type
        string business_name
        string business_type
        string business_phone
        string business_email
        char tax_code_hash
        string tax_code_masked
        char business_reg_no_hash
        string business_reg_no_masked
        string address_text
        point business_location
        string verification_status
        boolean verified_badge
        datetime verified_at
        bigint verified_by FK
        datetime created_at
        datetime updated_at
    }
    
    employer_representatives {
        bigint id PK
        bigint employer_user_id FK
        string full_name
        string position_title
        string phone
        string email
        char cccd_hash UK
        string cccd_masked
        string verification_status
        datetime verified_at
        bigint verified_by FK
        datetime created_at
        datetime updated_at
    }
    
    employer_verification_documents {
        bigint id PK
        bigint employer_user_id FK
        string document_type
        string file_url
        string note
        datetime created_at
    }
    
    job_categories {
        bigint id PK
        string name UK
        boolean is_active
        datetime created_at
    }
    
    jobs {
        bigint id PK
        bigint employer_id FK
        bigint category_id FK
        string title
        text description
        int positions_available
        int positions_filled
        string job_type
        decimal salary_min
        decimal salary_max
        string salary_unit
        datetime shift_start
        datetime shift_end
        boolean is_flash_job
        datetime flash_deadline_at
        string status
        string moderation_status
        boolean is_scam_suspected
        string address_text
        point location
        boolean employer_verified
        datetime created_at
        datetime updated_at
        datetime expires_at
        datetime deleted_at
    }
    
    job_required_skills {
        bigint job_id PK_FK
        bigint skill_id PK_FK
        datetime created_at
    }
    
    job_media {
        bigint id PK
        bigint job_id FK
        string media_type
        string url
        datetime created_at
    }
    
    applications {
        bigint id PK
        bigint job_id FK
        bigint seeker_id FK
        string status
        datetime applied_at
        datetime updated_at
        string seeker_note
        string employer_note
        datetime accepted_at
        datetime rejected_at
        datetime cancelled_at
        datetime completed_at
        string seeker_name_snapshot
        string seeker_phone_snapshot
    }
    
    reviews {
        bigint id PK
        bigint job_id FK
        bigint from_user_id FK
        bigint to_user_id FK
        tinyint rating
        string comment
        datetime created_at
    }
    
    trust_score_cache {
        bigint user_id PK_FK
        string role
        int total_reviews
        decimal average_rating
        int completed_jobs
        int cancelled_jobs
        int no_show_count
        decimal trust_score
        string trust_level
        boolean has_verified_badge
        boolean is_flagged
        datetime last_calculated_at
        datetime created_at
        datetime updated_at
    }
    
    reports {
        bigint id PK
        bigint reporter_id FK
        string target_type
        bigint target_id
        string category
        string description
        string status
        datetime created_at
        datetime resolved_at
        bigint resolved_by FK
        string resolution_note
    }
    
    report_evidence {
        bigint id PK
        bigint report_id FK
        string url
        string note
        datetime created_at
    }
    
    notification_templates {
        bigint id PK
        string template_key UK
        string title_template
        text body_template
        string type
        string channels
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    
    notifications {
        bigint id PK
        bigint user_id FK
        string template_key FK
        string type
        string title
        string body
        json payload_json
        boolean is_read
        datetime created_at
        datetime read_at
    }
    
    auth_refresh_tokens {
        bigint id PK
        bigint user_id FK
        char token_hash UK
        char family_id
        datetime issued_at
        datetime expires_at
        datetime revoked_at
        string revoke_reason
        string created_ip
        string user_agent
    }
    
    auth_otps {
        bigint id PK
        bigint user_id FK
        string channel
        string purpose
        string to_value
        char otp_hash
        datetime expires_at
        datetime consumed_at
        int attempts
        int max_attempts
        string created_ip
        datetime created_at
    }
    
    auth_login_attempts {
        bigint id PK
        string email
        bigint user_id FK
        string ip
        boolean success
        datetime created_at
    }
    
    device_tokens {
        bigint id PK
        bigint user_id FK
        string platform
        string token UK
        boolean is_active
        datetime last_seen_at
        datetime created_at
    }
    
    audit_logs {
        bigint id PK
        bigint actor_user_id FK
        string actor_role
        string action
        string entity_type
        bigint entity_id
        string ip
        string user_agent
        json metadata_json
        datetime created_at
    }
    
    plans {
        bigint id PK
        string code UK
        string name
        string description
        string target_role
        string billing_period
        int period_count
        decimal price_vnd
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    
    feature_definitions {
        bigint id PK
        string feature_key UK
        string feature_name
        string description
        string value_type
        string default_value
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    
    plan_features {
        bigint id PK
        bigint plan_id FK
        string feature_key FK
        string value_type
        boolean value_bool
        int value_int
        string value_str
        datetime created_at
    }
    
    subscriptions {
        bigint id PK
        bigint user_id FK
        bigint plan_id FK
        string status
        datetime start_at
        datetime end_at
        boolean auto_renew
        datetime cancelled_at
        datetime created_at
        datetime updated_at
    }
    
    subscription_usages {
        bigint id PK
        bigint subscription_id FK
        date period_start
        date period_end
        string usage_key
        int used_count
        datetime created_at
        datetime updated_at
    }
    
    coupons {
        bigint id PK
        string code UK
        string discount_type
        decimal discount_value
        int max_redemptions
        int redeemed_count
        datetime valid_from
        datetime valid_to
        boolean is_active
        datetime created_at
    }
    
    coupon_redemptions {
        bigint id PK
        bigint coupon_id FK
        bigint user_id FK
        datetime redeemed_at
    }
    
    billing_orders {
        bigint id PK
        bigint user_id FK
        bigint plan_id FK
        bigint subscription_id FK
        decimal amount_vnd
        decimal discount_vnd
        decimal final_amount_vnd
        string currency
        string status
        string order_code UK
        bigint coupon_id FK
        datetime created_at
        datetime updated_at
    }
    
    billing_payments {
        bigint id PK
        bigint order_id FK
        string provider
        string provider_txn_id
        string idempotency_key UK
        decimal amount_vnd
        string status
        json raw_payload_json
        datetime paid_at
        datetime created_at
        datetime updated_at
    }
```

---

## Key Relationships Explained

### 1. User & Profiles
- One `user` can have ONE profile based on role:
  - `JOB_SEEKER` → `job_seeker_profiles`
  - `EMPLOYER` → `employer_profiles`
- Each user has ONE `user_handles` (unique username)
- Each user has ONE `trust_score_cache`

### 2. Job Seeker Domain
- `job_seeker_profiles` can have:
  - Multiple `job_seeker_skills` (many-to-many with `skills`)
  - Multiple `job_seeker_availability` time slots
  - One `citizen_identities` (CCCD verification)
- `citizen_identities` has multiple `citizen_identity_documents` (images)

### 3. Employer Domain
- `employer_profiles` can have:
  - Multiple `employer_representatives` (legal reps)
  - Multiple `employer_verification_documents`
- Verification is one-way: Staff verifies employer

### 4. Jobs & Applications
- One `job` belongs to ONE employer (`users`)
- One `job` belongs to ONE `job_categories`
- One `job` can have:
  - Multiple `job_required_skills` (many-to-many with `skills`)
  - Multiple `job_media` (images/videos)
  - Multiple `applications`
- Unique constraint: One user can apply to one job only once

### 5. Reviews (Bidirectional)
- After `application` status = COMPLETED:
  - Job Seeker can review Employer
  - Employer can review Job Seeker
- Constraint: `from_user_id` ≠ `to_user_id`
- Unique: One review per job per user pair

### 6. Trust Score
- Cached table, updated by background service
- Calculated from:
  - `reviews` (average_rating)
  - `applications` (completed, cancelled, no_show counts)
  - `users.verified_badge`

### 7. Notifications
- `notification_templates` define reusable templates
- `notifications` are actual sent messages
- Template variables: `{{job_title}}`, `{{location}}`, etc.

### 8. Reports & Moderation
- Users can report: `USER`, `JOB`, `APPLICATION`, `REVIEW`
- Staff resolves reports
- `report_evidence` can attach multiple files

### 9. Authentication & Security
- `auth_refresh_tokens`: Token rotation, family tracking
- `auth_otps`: Email/SMS verification codes
- `auth_login_attempts`: Rate limiting, fraud detection
- `device_tokens`: Push notifications (FCM)

### 10. Subscription & Billing
- `plans` define pricing tiers (Free, Basic, Pro)
- `feature_definitions` catalog all available features
- `plan_features` map features to plans
- `subscriptions` track active subscriptions
- `subscription_usages` enforce limits (e.g., posts per month)
- `billing_orders` created when subscribing
- `billing_payments` track payment gateway transactions
- `coupons` for discounts

### 11. Audit Trail
- All critical operations logged in `audit_logs`
- Immutable: Cannot edit or delete

---

## Cardinality Legend

| Symbol | Meaning |
|--------|---------|
| `||--o|` | One-to-Zero-or-One |
| `||--o{` | One-to-Zero-or-Many |
| `}o--||` | Many-to-One |
| `||--||` | One-to-One (mandatory) |

---

## Index Strategies

### Spatial Indexes
- `job_seeker_profiles.base_location` (SPATIAL)
- `employer_profiles.business_location` (SPATIAL)
- `jobs.location` (SPATIAL)

### Compound Indexes
- `jobs(status, is_flash_job, created_at)` - For search queries
- `applications(job_id, status, applied_at)` - For employer view
- `applications(seeker_id, applied_at)` - For job seeker view
- `notifications(user_id, is_read, created_at)` - For notification list

### Unique Constraints
- `users.email`, `users.phone`
- `user_handles.handle`
- `citizen_identities.cccd_hash`
- `employer_representatives.cccd_hash`
- `applications(job_id, seeker_id)` - Prevent duplicate apply
- `reviews(job_id, from_user_id, to_user_id)` - One review per job

---

## Foreign Key Cascade Rules

| Parent | Child | ON DELETE |
|--------|-------|-----------|
| `users` | `job_seeker_profiles` | CASCADE |
| `users` | `employer_profiles` | CASCADE |
| `users` | `applications` | CASCADE |
| `users` | `notifications` | CASCADE |
| `users` | `subscriptions` | CASCADE |
| `jobs` | `applications` | CASCADE |
| `jobs` | `reviews` | CASCADE |
| `plans` | `subscriptions` | RESTRICT (can't delete active plan) |
| `plans` | `plan_features` | CASCADE |
| `feature_definitions` | `plan_features` | RESTRICT (can't delete used feature) |

---

## Business Rules Enforced by Schema

1. **Role-based profiles:** Triggers ensure Job Seekers can't have Employer profiles
2. **Positions tracking:** `CHECK (positions_filled <= positions_available)`
3. **Rating range:** `CHECK (rating BETWEEN 1 AND 5)`
4. **Trust score range:** `CHECK (trust_score BETWEEN 0 AND 100)`
5. **Time validation:** `CHECK (start_time < end_time)`
6. **Self-review prevention:** `CHECK (from_user_id <> to_user_id)`

---

**Total Tables:** 43  
**Total Relationships:** 70+  
**Database Engine:** InnoDB (MySQL 8.0+)  
**Character Set:** utf8mb4  
**Collation:** utf8mb4_0900_ai_ci

