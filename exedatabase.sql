/* ============================================================
   VIEC NHANH - FULL MySQL 8.0+ SCHEMA (NO SEED INSERTS)
   - Roles: JOB_SEEKER / EMPLOYER / ADMIN
   - CCCD for Job Seeker: citizen_identities (structured CCCD info)
   - Employer legal verification: employer_profiles + representatives + documents
   - Location-based search: POINT SRID 4326 + SPATIAL INDEX
   - Security: refresh tokens, OTP, login attempts, device tokens
   - Anti-fraud: reports + evidence, audit logs
   - Subscription/Billing: plans, features, subscriptions, orders, payments, coupons
   Requirements:
   - MySQL 8.0.16+ (CHECK enforced)
   - InnoDB, utf8mb4
   ============================================================ */

-- Drop existing database to ensure clean slate
DROP DATABASE IF EXISTS viecnhanh;

CREATE DATABASE viecnhanh
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;
USE viecnhanh;

SET sql_mode = 'STRICT_TRANS_TABLES,NO_ENGINE_SUBSTITUTION';
SET time_zone = '+07:00';

-- ============================================================
-- 0) Reference tables
-- ============================================================

CREATE TABLE job_categories (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  name         VARCHAR(120) NOT NULL,
  is_active    TINYINT(1) NOT NULL DEFAULT 1,
  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_job_categories_name (name),
  KEY idx_job_categories_active (is_active)
) ENGINE=InnoDB;

CREATE TABLE skills (
  id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  name        VARCHAR(80) NOT NULL,
  category    VARCHAR(80) NULL,
  is_active   TINYINT(1) NOT NULL DEFAULT 1,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_skills_name (name),
  KEY idx_skills_active (is_active)
) ENGINE=InnoDB;

-- ============================================================
-- 1) Users (identity) + handles
-- ============================================================

CREATE TABLE users (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,

  email              VARCHAR(255) NOT NULL,
  phone              VARCHAR(30) NULL,

  password_hash      VARCHAR(255) NOT NULL,
  role               VARCHAR(20) NOT NULL,  -- JOB_SEEKER / EMPLOYER / ADMIN
  status             VARCHAR(20) NOT NULL DEFAULT 'ACTIVE', -- ACTIVE/SUSPENDED/DELETED

  display_name       VARCHAR(120) NULL,
  avatar_url         VARCHAR(500) NULL,

  email_verified     TINYINT(1) NOT NULL DEFAULT 0,
  phone_verified     TINYINT(1) NOT NULL DEFAULT 0,

  -- overall verified badge for trust ranking (after identity/business verification)
  verified_badge     TINYINT(1) NOT NULL DEFAULT 0,
  verified_at        DATETIME NULL,

  last_login_at      DATETIME NULL,
  last_login_ip      VARCHAR(45) NULL,

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  deleted_at         DATETIME NULL,

  PRIMARY KEY (id),
  UNIQUE KEY uq_users_email (email),
  UNIQUE KEY uq_users_phone (phone),
  KEY idx_users_role (role),
  KEY idx_users_status (status),
  KEY idx_users_deleted (deleted_at),

  CONSTRAINT ck_users_role CHECK (role IN ('JOB_SEEKER','EMPLOYER','STAFF','ADMIN')),
  CONSTRAINT ck_users_status CHECK (status IN ('ACTIVE','PENDING_VERIFICATION','SUSPENDED','DELETED'))
) ENGINE=InnoDB;

CREATE TABLE user_handles (
  user_id    BIGINT UNSIGNED NOT NULL,
  handle     VARCHAR(50) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id),
  UNIQUE KEY uq_user_handles_handle (handle),
  CONSTRAINT fk_user_handles_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- 2) Job Seeker profile + schedule + skills mapping
-- ============================================================

CREATE TABLE job_seeker_profiles (
  user_id              BIGINT UNSIGNED NOT NULL,

  bio                  TEXT NULL,
  education_summary    VARCHAR(255) NULL,

  preferred_radius_km  INT NOT NULL DEFAULT 5,
  is_available         TINYINT(1) NOT NULL DEFAULT 1,

  base_location        POINT SRID 4326 NULL,

  created_at           DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at           DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (user_id),
  CONSTRAINT fk_js_profile_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE job_seeker_skills (
  user_id     BIGINT UNSIGNED NOT NULL,
  skill_id    BIGINT UNSIGNED NOT NULL,
  level       TINYINT UNSIGNED NULL, -- 1..5
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (user_id, skill_id),
  KEY idx_js_skill_skill (skill_id),

  CONSTRAINT fk_js_skill_user  FOREIGN KEY (user_id)  REFERENCES users(id)   ON DELETE CASCADE,
  CONSTRAINT fk_js_skill_skill FOREIGN KEY (skill_id) REFERENCES skills(id)  ON DELETE RESTRICT,
  CONSTRAINT ck_js_skill_level CHECK (level IS NULL OR (level BETWEEN 1 AND 5))
) ENGINE=InnoDB;

-- Weekly recurring availability (0=Sun..6=Sat)
CREATE TABLE job_seeker_availability (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id      BIGINT UNSIGNED NOT NULL,
  day_of_week  TINYINT UNSIGNED NOT NULL,
  start_time   TIME NOT NULL,
  end_time     TIME NOT NULL,
  is_active    TINYINT(1) NOT NULL DEFAULT 1,

  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_js_avail_user_day (user_id, day_of_week),

  CONSTRAINT fk_js_avail_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT ck_js_avail_day CHECK (day_of_week BETWEEN 0 AND 6),
  CONSTRAINT ck_js_avail_time CHECK (start_time < end_time)
) ENGINE=InnoDB;

-- ============================================================
-- 3) CCCD (Citizen Identity) for Job Seeker (structured info)
-- ============================================================

CREATE TABLE citizen_identities (
  id                    BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id               BIGINT UNSIGNED NOT NULL,

  full_name             VARCHAR(120) NOT NULL,
  date_of_birth         DATE NOT NULL,
  gender                VARCHAR(10) NOT NULL,
  nationality           VARCHAR(50) NOT NULL DEFAULT 'Việt Nam',

  cccd_hash             CHAR(64) NOT NULL,        -- SHA-256(cccd + salt)
  cccd_masked           VARCHAR(20) NOT NULL,     -- e.g. ***1234

  place_of_origin       VARCHAR(255) NOT NULL,    -- Quê quán
  place_of_residence    VARCHAR(255) NOT NULL,    -- Nơi thường trú

  issue_date            DATE NOT NULL,
  issue_place           VARCHAR(120) NOT NULL,

  verification_status   VARCHAR(20) NOT NULL DEFAULT 'PENDING',
  verified_at           DATETIME NULL,
  verified_by           BIGINT UNSIGNED NULL,

  created_at            DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at            DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_cccd_hash (cccd_hash),
  UNIQUE KEY uq_cccd_user (user_id),

  CONSTRAINT fk_cccd_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_cccd_verified_by FOREIGN KEY (verified_by) REFERENCES users(id) ON DELETE SET NULL,
  CONSTRAINT ck_cccd_verification_status CHECK (verification_status IN ('PENDING','APPROVED','REJECTED'))
) ENGINE=InnoDB;

CREATE TABLE citizen_identity_documents (
  id                   BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  citizen_identity_id  BIGINT UNSIGNED NOT NULL,

  document_type        VARCHAR(30) NOT NULL, -- CCCD_FRONT/CCCD_BACK/PORTRAIT/LIVE_SELFIE
  file_url             VARCHAR(800) NOT NULL, -- private storage URL (signed at runtime)
  created_at           DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_cccd_docs_identity (citizen_identity_id),

  CONSTRAINT fk_cccd_docs_identity FOREIGN KEY (citizen_identity_id)
    REFERENCES citizen_identities(id) ON DELETE CASCADE,

  CONSTRAINT ck_cccd_doc_type CHECK (document_type IN ('CCCD_FRONT','CCCD_BACK','PORTRAIT','LIVE_SELFIE'))
) ENGINE=InnoDB;

-- ============================================================
-- 4) Employer legal profile (VN practical) + representatives + docs
-- ============================================================

CREATE TABLE employer_profiles (
  user_id                BIGINT UNSIGNED NOT NULL,

  employer_legal_type     VARCHAR(20) NOT NULL, -- INDIVIDUAL / HOUSEHOLD_BUSINESS / COMPANY

  business_name           VARCHAR(180) NOT NULL,
  business_type           VARCHAR(80) NULL,
  business_phone          VARCHAR(30) NULL,
  business_email          VARCHAR(255) NULL,

  tax_code_hash           CHAR(64) NULL,     -- SHA-256(MST + salt)
  tax_code_masked         VARCHAR(30) NULL,
  business_reg_no_hash    CHAR(64) NULL,     -- SHA-256(GPKD + salt)
  business_reg_no_masked  VARCHAR(30) NULL,

  address_text            VARCHAR(255) NOT NULL,
  business_location       POINT SRID 4326 NOT NULL,

  verification_status     VARCHAR(20) NOT NULL DEFAULT 'UNVERIFIED',
  verified_badge          TINYINT(1) NOT NULL DEFAULT 0,
  verified_at             DATETIME NULL,
  verified_by             BIGINT UNSIGNED NULL,

  created_at              DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at              DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (user_id),
  KEY idx_emp_legal_type (employer_legal_type),
  KEY idx_emp_verify_status (verification_status),
  SPATIAL INDEX spx_emp_location (business_location),

  CONSTRAINT fk_emp_profile_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_emp_verified_by FOREIGN KEY (verified_by) REFERENCES users(id) ON DELETE SET NULL,

  CONSTRAINT ck_emp_legal_type CHECK (employer_legal_type IN ('INDIVIDUAL','HOUSEHOLD_BUSINESS','COMPANY')),
  CONSTRAINT ck_emp_verification_status CHECK (verification_status IN ('UNVERIFIED','PENDING','APPROVED','REJECTED'))
) ENGINE=InnoDB;

CREATE TABLE employer_representatives (
  id                    BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  employer_user_id      BIGINT UNSIGNED NOT NULL,

  full_name             VARCHAR(120) NOT NULL,
  position_title        VARCHAR(80) NULL, -- Chủ hộ / Giám đốc / Quản lý
  phone                 VARCHAR(30) NULL,
  email                 VARCHAR(255) NULL,

  cccd_hash             CHAR(64) NOT NULL,
  cccd_masked           VARCHAR(20) NOT NULL,

  verification_status   VARCHAR(20) NOT NULL DEFAULT 'PENDING',
  verified_at           DATETIME NULL,
  verified_by           BIGINT UNSIGNED NULL,

  created_at            DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at            DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_emp_rep_cccd_hash (cccd_hash),
  KEY idx_emp_rep_employer (employer_user_id),
  KEY idx_emp_rep_status (verification_status),

  CONSTRAINT fk_emp_rep_employer FOREIGN KEY (employer_user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_emp_rep_verified_by FOREIGN KEY (verified_by) REFERENCES users(id) ON DELETE SET NULL,
  CONSTRAINT ck_emp_rep_status CHECK (verification_status IN ('PENDING','APPROVED','REJECTED'))
) ENGINE=InnoDB;

CREATE TABLE employer_verification_documents (
  id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  employer_user_id  BIGINT UNSIGNED NOT NULL,

  document_type     VARCHAR(40) NOT NULL,
  file_url          VARCHAR(800) NOT NULL,
  note              VARCHAR(255) NULL,
  created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_emp_docs_employer (employer_user_id),

  CONSTRAINT fk_emp_docs_employer FOREIGN KEY (employer_user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT ck_emp_doc_type CHECK (document_type IN (
    'BUSINESS_LICENSE',
    'TAX_CERT',
    'STOREFRONT',
    'LEASE_CONTRACT',
    'WORKSPACE_PHOTO',
    'OWNER_SELFIE'
  ))
) ENGINE=InnoDB;

-- ============================================================
-- 5) Jobs + requirements + media
-- ============================================================

CREATE TABLE jobs (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  employer_id        BIGINT UNSIGNED NOT NULL,
  category_id        BIGINT UNSIGNED NULL,

  title              VARCHAR(180) NOT NULL,
  description        TEXT NOT NULL,

  positions_available INT UNSIGNED NOT NULL DEFAULT 1, -- Số lượng cần tuyển
  positions_filled    INT UNSIGNED NOT NULL DEFAULT 0, -- Đã tuyển được

  job_type           VARCHAR(20) NOT NULL,   -- HOURLY / SHIFT
  salary_min         DECIMAL(12,2) NULL,
  salary_max         DECIMAL(12,2) NULL,
  salary_unit        VARCHAR(10) NOT NULL DEFAULT 'VND',

  shift_start        DATETIME NULL,
  shift_end          DATETIME NULL,

  is_flash_job       TINYINT(1) NOT NULL DEFAULT 0,
  flash_deadline_at  DATETIME NULL,

  status             VARCHAR(20) NOT NULL DEFAULT 'OPEN', -- OPEN/CLOSED/EXPIRED/BLOCKED
  moderation_status  VARCHAR(20) NOT NULL DEFAULT 'NORMAL', -- NORMAL/UNDER_REVIEW/REMOVED
  is_scam_suspected  TINYINT(1) NOT NULL DEFAULT 0,

  address_text       VARCHAR(255) NULL,
  location           POINT SRID 4326 NOT NULL,

  employer_verified  TINYINT(1) NOT NULL DEFAULT 0, -- denormalized for sorting

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  expires_at         DATETIME NULL,
  deleted_at         DATETIME NULL,

  PRIMARY KEY (id),
  KEY idx_jobs_employer (employer_id),
  KEY idx_jobs_category (category_id),
  KEY idx_jobs_status_flash (status, is_flash_job, created_at),
  KEY idx_jobs_moderation (moderation_status, is_scam_suspected, created_at),
  KEY idx_jobs_verified (employer_verified),
  KEY idx_jobs_deleted (deleted_at),
  SPATIAL INDEX spx_jobs_location (location),

  CONSTRAINT fk_jobs_employer FOREIGN KEY (employer_id) REFERENCES users(id) ON DELETE RESTRICT,
  CONSTRAINT fk_jobs_category FOREIGN KEY (category_id) REFERENCES job_categories(id) ON DELETE SET NULL,

  CONSTRAINT ck_jobs_job_type CHECK (job_type IN ('FULL_TIME', 'CONTRACT', 'FREELANCE', 'TEMPORARY', 'INTERN', 'SHIFT', 'HOURLY')),
  CONSTRAINT ck_jobs_status CHECK (status IN ('OPEN','CLOSED','EXPIRED','BLOCKED')),
  CONSTRAINT ck_jobs_moderation CHECK (moderation_status IN ('NORMAL','UNDER_REVIEW','REMOVED')),
  CONSTRAINT ck_jobs_positions CHECK (positions_filled <= positions_available)
) ENGINE=InnoDB;

CREATE TABLE job_required_skills (
  job_id      BIGINT UNSIGNED NOT NULL,
  skill_id    BIGINT UNSIGNED NOT NULL,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (job_id, skill_id),
  KEY idx_job_req_skill (skill_id),

  CONSTRAINT fk_job_req_job   FOREIGN KEY (job_id) REFERENCES jobs(id)    ON DELETE CASCADE,
  CONSTRAINT fk_job_req_skill FOREIGN KEY (skill_id) REFERENCES skills(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE job_media (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  job_id     BIGINT UNSIGNED NOT NULL,
  media_type VARCHAR(20) NOT NULL, -- IMAGE/VIDEO/DOC
  url        VARCHAR(800) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_job_media_job (job_id),

  CONSTRAINT fk_job_media_job FOREIGN KEY (job_id) REFERENCES jobs(id) ON DELETE CASCADE,
  CONSTRAINT ck_job_media_type CHECK (media_type IN ('IMAGE','VIDEO','DOC'))
) ENGINE=InnoDB;

CREATE TABLE saved_jobs (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id    BIGINT UNSIGNED NOT NULL,
  job_id     BIGINT UNSIGNED NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_saved_jobs_user_job (user_id, job_id),
  KEY idx_saved_jobs_user (user_id, created_at),

  CONSTRAINT fk_saved_jobs_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_saved_jobs_job FOREIGN KEY (job_id) REFERENCES jobs(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- 6) Applications + Reviews
-- ============================================================

CREATE TABLE applications (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  job_id        BIGINT UNSIGNED NOT NULL,
  seeker_id     BIGINT UNSIGNED NOT NULL,

  status        VARCHAR(20) NOT NULL DEFAULT 'PENDING', -- PENDING/ACCEPTED/REJECTED/CANCELLED/NO_SHOW/COMPLETED
  applied_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  seeker_note   VARCHAR(500) NULL,
  employer_note VARCHAR(500) NULL,

  accepted_at   DATETIME NULL,
  rejected_at   DATETIME NULL,
  cancelled_at  DATETIME NULL,
  completed_at  DATETIME NULL,

  seeker_name_snapshot  VARCHAR(120) NULL,
  seeker_phone_snapshot VARCHAR(30) NULL,

  PRIMARY KEY (id),
  UNIQUE KEY uq_app_job_seeker (job_id, seeker_id),
  KEY idx_app_job_status (job_id, status, applied_at),
  KEY idx_app_seeker (seeker_id, applied_at),

  CONSTRAINT fk_app_job    FOREIGN KEY (job_id)    REFERENCES jobs(id)  ON DELETE CASCADE,
  CONSTRAINT fk_app_seeker FOREIGN KEY (seeker_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT ck_app_status CHECK (status IN ('PENDING','ACCEPTED','REJECTED','CANCELLED','NO_SHOW','COMPLETED'))
) ENGINE=InnoDB;

CREATE TABLE reviews (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  job_id        BIGINT UNSIGNED NOT NULL,
  from_user_id  BIGINT UNSIGNED NOT NULL,
  to_user_id    BIGINT UNSIGNED NOT NULL,

  rating        TINYINT UNSIGNED NOT NULL,
  comment       VARCHAR(1000) NULL,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_reviews_unique (job_id, from_user_id, to_user_id),
  KEY idx_reviews_to_user (to_user_id, created_at),
  KEY idx_reviews_job (job_id),

  CONSTRAINT fk_reviews_job  FOREIGN KEY (job_id)       REFERENCES jobs(id)  ON DELETE CASCADE,
  CONSTRAINT fk_reviews_from FOREIGN KEY (from_user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_reviews_to   FOREIGN KEY (to_user_id)   REFERENCES users(id) ON DELETE CASCADE,

  CONSTRAINT ck_reviews_rating CHECK (rating BETWEEN 1 AND 5),
  CONSTRAINT ck_reviews_not_self CHECK (from_user_id <> to_user_id)
) ENGINE=InnoDB;

-- ============================================================
-- 7) Trust Score Cache (Reputation System)
-- ============================================================

CREATE TABLE trust_score_cache (
  user_id             BIGINT UNSIGNED NOT NULL,
  role                VARCHAR(20) NOT NULL, -- JOB_SEEKER/EMPLOYER

  -- Aggregated metrics
  total_reviews       INT UNSIGNED NOT NULL DEFAULT 0,
  average_rating      DECIMAL(3,2) NULL, -- 1.00 to 5.00
  
  -- Role-specific metrics
  completed_jobs      INT UNSIGNED NOT NULL DEFAULT 0,
  cancelled_jobs      INT UNSIGNED NOT NULL DEFAULT 0,
  no_show_count       INT UNSIGNED NOT NULL DEFAULT 0,
  
  -- Final trust score (0-100)
  trust_score         DECIMAL(5,2) NOT NULL DEFAULT 50.00,
  trust_level         VARCHAR(20) NOT NULL DEFAULT 'NEUTRAL', -- LOW/NEUTRAL/GOOD/EXCELLENT
  
  -- Flags
  has_verified_badge  TINYINT(1) NOT NULL DEFAULT 0,
  is_flagged          TINYINT(1) NOT NULL DEFAULT 0,
  
  last_calculated_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  created_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (user_id),
  KEY idx_trust_role_score (role, trust_score DESC),
  KEY idx_trust_level (trust_level, trust_score DESC),

  CONSTRAINT fk_trust_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT ck_trust_role CHECK (role IN ('JOB_SEEKER','EMPLOYER')),
  CONSTRAINT ck_trust_level CHECK (trust_level IN ('LOW','NEUTRAL','GOOD','EXCELLENT')),
  CONSTRAINT ck_trust_score_range CHECK (trust_score BETWEEN 0 AND 100),
  CONSTRAINT ck_trust_rating_range CHECK (average_rating IS NULL OR (average_rating BETWEEN 1.00 AND 5.00))
) ENGINE=InnoDB;

-- ============================================================
-- 8) Reports + evidence (anti-fraud)
-- ============================================================

CREATE TABLE reports (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  reporter_id     BIGINT UNSIGNED NOT NULL,

  target_type     VARCHAR(20) NOT NULL,  -- USER/JOB/APPLICATION/REVIEW
  target_id       BIGINT UNSIGNED NOT NULL,

  category        VARCHAR(50) NOT NULL,  -- SCAM/HARASSMENT/FAKE_INFO...
  description     VARCHAR(1000) NULL,

  status          VARCHAR(20) NOT NULL DEFAULT 'OPEN', -- OPEN/IN_REVIEW/RESOLVED/REJECTED
  created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  resolved_at     DATETIME NULL,
  resolved_by     BIGINT UNSIGNED NULL,
  resolution_note VARCHAR(500) NULL,

  PRIMARY KEY (id),
  KEY idx_reports_status_created (status, created_at),
  KEY idx_reports_target (target_type, target_id),
  KEY idx_reports_reporter (reporter_id, created_at),

  CONSTRAINT fk_reports_reporter FOREIGN KEY (reporter_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_reports_resolver FOREIGN KEY (resolved_by) REFERENCES users(id) ON DELETE SET NULL,

  CONSTRAINT ck_reports_target_type CHECK (target_type IN ('USER','JOB','APPLICATION','REVIEW')),
  CONSTRAINT ck_reports_status CHECK (status IN ('OPEN','IN_REVIEW','RESOLVED','REJECTED'))
) ENGINE=InnoDB;

CREATE TABLE report_evidence (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  report_id  BIGINT UNSIGNED NOT NULL,
  url        VARCHAR(800) NOT NULL,
  note       VARCHAR(255) NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_report_evidence_report (report_id),

  CONSTRAINT fk_report_evidence_report FOREIGN KEY (report_id) REFERENCES reports(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- 9) Notifications (audit-friendly)
-- ============================================================

CREATE TABLE notification_templates (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  template_key    VARCHAR(60) NOT NULL, -- FLASH_JOB_NEARBY, APPLICATION_ACCEPTED, etc.
  
  title_template  VARCHAR(255) NOT NULL, -- "Có việc gấp gần bạn!"
  body_template   TEXT NOT NULL,         -- "{{job_title}} tại {{location}} - {{salary}}"
  
  type            VARCHAR(50) NOT NULL,  -- FLASH_JOB/APPLICATION_UPDATE/SYSTEM
  channels        VARCHAR(100) NOT NULL DEFAULT 'IN_APP', -- IN_APP,PUSH,EMAIL,SMS
  
  is_active       TINYINT(1) NOT NULL DEFAULT 1,
  created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_noti_template_key (template_key),
  KEY idx_noti_template_active (is_active, type)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE notifications (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id      BIGINT UNSIGNED NOT NULL,

  template_key VARCHAR(60) NULL, -- reference to notification_templates
  type         VARCHAR(50) NOT NULL, -- FLASH_JOB/APPLICATION_UPDATE/SYSTEM
  title        VARCHAR(180) NOT NULL,
  body         VARCHAR(1000) NOT NULL,
  payload_json TEXT NULL,

  is_read      TINYINT(1) NOT NULL DEFAULT 0,
  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  read_at      DATETIME NULL,

  PRIMARY KEY (id),
  KEY idx_noti_user_read (user_id, is_read, created_at),
  KEY idx_noti_template (template_key),

  CONSTRAINT fk_noti_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_noti_template FOREIGN KEY (template_key) REFERENCES notification_templates(template_key) ON DELETE SET NULL
) ENGINE=InnoDB;

-- ============================================================
-- 10) Security: refresh tokens, OTP, login attempts, device tokens
-- ============================================================

CREATE TABLE auth_refresh_tokens (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id          BIGINT UNSIGNED NOT NULL,

  token_hash       CHAR(64) NOT NULL,     -- SHA-256(token)
  family_id        CHAR(36) NOT NULL,     -- UUID for rotation family
  issued_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  expires_at       DATETIME NOT NULL,

  revoked_at       DATETIME NULL,
  revoke_reason    VARCHAR(120) NULL,

  created_ip       VARCHAR(45) NULL,
  user_agent       VARCHAR(255) NULL,

  PRIMARY KEY (id),
  UNIQUE KEY uq_refresh_token_hash (token_hash),
  KEY idx_refresh_user (user_id, expires_at),
  KEY idx_refresh_family (family_id),

  CONSTRAINT fk_refresh_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE auth_otps (
  id             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id         BIGINT UNSIGNED NULL, -- can be null for pre-registration flows
  channel         VARCHAR(10) NOT NULL, -- EMAIL/SMS
  purpose         VARCHAR(20) NOT NULL, -- VERIFY_EMAIL/VERIFY_PHONE/RESET_PASSWORD
  to_value        VARCHAR(255) NOT NULL,

  otp_hash        CHAR(64) NOT NULL,
  expires_at      DATETIME NOT NULL,
  consumed_at     DATETIME NULL,

  attempts        INT NOT NULL DEFAULT 0,
  max_attempts    INT NOT NULL DEFAULT 5,

  created_ip      VARCHAR(45) NULL,
  created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_otp_to_purpose (to_value, purpose, expires_at),
  KEY idx_otp_user (user_id, purpose, expires_at),

  CONSTRAINT fk_otp_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL,
  CONSTRAINT ck_otp_channel CHECK (channel IN ('EMAIL','SMS')),
  CONSTRAINT ck_otp_purpose CHECK (purpose IN ('VERIFY_EMAIL','VERIFY_PHONE','RESET_PASSWORD'))
) ENGINE=InnoDB;

CREATE TABLE auth_login_attempts (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  email         VARCHAR(255) NULL,
  user_id       BIGINT UNSIGNED NULL,
  ip            VARCHAR(45) NOT NULL,
  success       TINYINT(1) NOT NULL DEFAULT 0,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_login_attempts_ip_time (ip, created_at),
  KEY idx_login_attempts_user_time (user_id, created_at),
  KEY idx_login_attempts_email_time (email, created_at),

  CONSTRAINT fk_login_attempts_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE device_tokens (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id      BIGINT UNSIGNED NOT NULL,
  platform     VARCHAR(10) NOT NULL, -- IOS/ANDROID/WEB
  token        VARCHAR(512) NOT NULL,
  is_active    TINYINT(1) NOT NULL DEFAULT 1,
  last_seen_at DATETIME NULL,
  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_device_token (token),
  KEY idx_device_user (user_id, is_active),

  CONSTRAINT fk_device_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT ck_device_platform CHECK (platform IN ('IOS','ANDROID','WEB'))
) ENGINE=InnoDB;

-- ============================================================
-- 11) Audit logs (critical for admin operations)
-- ============================================================

CREATE TABLE audit_logs (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  actor_user_id BIGINT UNSIGNED NULL,  -- null for system
  actor_role    VARCHAR(20) NULL,
  action        VARCHAR(80) NOT NULL,  -- USER_SUSPEND, JOB_REMOVE, VERIFY_APPROVE...
  entity_type   VARCHAR(30) NOT NULL,  -- USER/JOB/REPORT/IDENTITY/EMPLOYER/APPLICATION/SUBSCRIPTION/BILLING
  entity_id     BIGINT UNSIGNED NULL,

  ip            VARCHAR(45) NULL,
  user_agent    VARCHAR(255) NULL,

  metadata_json TEXT NULL,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_audit_entity (entity_type, entity_id, created_at),
  KEY idx_audit_actor (actor_user_id, created_at),

  CONSTRAINT fk_audit_actor FOREIGN KEY (actor_user_id) REFERENCES users(id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- ============================================================
-- 12) Subscription & Billing
-- ============================================================

CREATE TABLE plans (
  id                BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  code              VARCHAR(40) NOT NULL,
  name              VARCHAR(120) NOT NULL,
  description       VARCHAR(500) NULL,

  target_role       VARCHAR(20) NOT NULL DEFAULT 'EMPLOYER', -- EMPLOYER/JOB_SEEKER
  billing_period    VARCHAR(10) NOT NULL, -- DAY/WEEK/MONTH/YEAR
  period_count      INT UNSIGNED NOT NULL DEFAULT 1,

  price_vnd         DECIMAL(12,2) NOT NULL DEFAULT 0,
  is_active         TINYINT(1) NOT NULL DEFAULT 1,

  created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_plans_code (code),
  KEY idx_plans_active (is_active),

  CONSTRAINT ck_plans_target_role CHECK (target_role IN ('EMPLOYER','JOB_SEEKER')),
  CONSTRAINT ck_plans_billing_period CHECK (billing_period IN ('DAY','WEEK','MONTH','YEAR'))
) ENGINE=InnoDB;

CREATE TABLE feature_definitions (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  feature_key     VARCHAR(60) NOT NULL,
  feature_name    VARCHAR(120) NOT NULL,
  description     VARCHAR(500) NULL,
  value_type      VARCHAR(10) NOT NULL, -- BOOL/INT/STRING
  default_value   VARCHAR(255) NULL,
  is_active       TINYINT(1) NOT NULL DEFAULT 1,
  created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_feature_key (feature_key),
  KEY idx_feature_active (is_active),

  CONSTRAINT ck_feature_value_type CHECK (value_type IN ('BOOL','INT','STRING'))
) ENGINE=InnoDB;

CREATE TABLE plan_features (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  plan_id      BIGINT UNSIGNED NOT NULL,

  feature_key  VARCHAR(60) NOT NULL, -- POST_JOBS_PER_MONTH, FLASH_JOBS_PER_MONTH, MAX_ACTIVE_JOBS...
  value_type   VARCHAR(10) NOT NULL, -- BOOL/INT/STRING
  value_bool   TINYINT(1) NULL,
  value_int    INT NULL,
  value_str    VARCHAR(255) NULL,

  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_plan_feature (plan_id, feature_key),
  KEY idx_plan_feature_key (feature_key),

  CONSTRAINT fk_plan_features_plan FOREIGN KEY (plan_id) REFERENCES plans(id) ON DELETE CASCADE,
  CONSTRAINT fk_plan_features_feature FOREIGN KEY (feature_key) REFERENCES feature_definitions(feature_key) ON DELETE RESTRICT,
  CONSTRAINT ck_plan_feature_value_type CHECK (value_type IN ('BOOL','INT','STRING'))
) ENGINE=InnoDB;

CREATE TABLE subscriptions (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id            BIGINT UNSIGNED NOT NULL,
  plan_id            BIGINT UNSIGNED NOT NULL,

  status             VARCHAR(20) NOT NULL DEFAULT 'ACTIVE', -- ACTIVE/CANCELED/EXPIRED/PAST_DUE
  start_at           DATETIME NOT NULL,
  end_at             DATETIME NOT NULL,

  auto_renew         TINYINT(1) NOT NULL DEFAULT 0,
  cancelled_at       DATETIME NULL,

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  KEY idx_sub_user_status (user_id, status, end_at),
  KEY idx_sub_plan (plan_id),

  CONSTRAINT fk_sub_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_sub_plan FOREIGN KEY (plan_id) REFERENCES plans(id) ON DELETE RESTRICT,
  CONSTRAINT ck_sub_status CHECK (status IN ('ACTIVE','CANCELED','EXPIRED','PAST_DUE'))
) ENGINE=InnoDB;

CREATE TABLE subscription_usages (
  id               BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  subscription_id  BIGINT UNSIGNED NOT NULL,

  period_start     DATE NOT NULL,
  period_end       DATE NOT NULL,

  usage_key        VARCHAR(60) NOT NULL, -- POST_JOBS, FLASH_JOBS, BOOST_USED...
  used_count       INT UNSIGNED NOT NULL DEFAULT 0,

  created_at       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_usage_period (subscription_id, period_start, usage_key),
  KEY idx_usage_sub_period (subscription_id, period_start),

  CONSTRAINT fk_usage_sub FOREIGN KEY (subscription_id) REFERENCES subscriptions(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE coupons (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  code               VARCHAR(40) NOT NULL,

  discount_type      VARCHAR(10) NOT NULL,  -- PERCENT/AMOUNT
  discount_value     DECIMAL(12,2) NOT NULL,

  max_redemptions    INT UNSIGNED NULL,
  redeemed_count     INT UNSIGNED NOT NULL DEFAULT 0,

  valid_from         DATETIME NULL,
  valid_to           DATETIME NULL,
  is_active          TINYINT(1) NOT NULL DEFAULT 1,

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_coupons_code (code),

  CONSTRAINT ck_coupon_discount_type CHECK (discount_type IN ('PERCENT','AMOUNT'))
) ENGINE=InnoDB;

CREATE TABLE coupon_redemptions (
  id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  coupon_id   BIGINT UNSIGNED NOT NULL,
  user_id     BIGINT UNSIGNED NOT NULL,
  redeemed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_coupon_user (coupon_id, user_id),

  CONSTRAINT fk_coupon_red_coupon FOREIGN KEY (coupon_id) REFERENCES coupons(id) ON DELETE CASCADE,
  CONSTRAINT fk_coupon_red_user   FOREIGN KEY (user_id)   REFERENCES users(id)   ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE billing_orders (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id            BIGINT UNSIGNED NOT NULL,
  plan_id            BIGINT UNSIGNED NOT NULL,
  subscription_id    BIGINT UNSIGNED NULL,

  amount_vnd         DECIMAL(12,2) NOT NULL,
  discount_vnd       DECIMAL(12,2) NOT NULL DEFAULT 0,
  final_amount_vnd   DECIMAL(12,2) NOT NULL,

  currency           VARCHAR(5) NOT NULL DEFAULT 'VND',
  status             VARCHAR(20) NOT NULL DEFAULT 'PENDING', -- PENDING/PAID/CANCELED/FAILED/REFUNDED
  order_code         VARCHAR(50) NOT NULL,

  coupon_id          BIGINT UNSIGNED NULL,

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_orders_order_code (order_code),
  KEY idx_orders_user_status (user_id, status, created_at),

  CONSTRAINT fk_order_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_order_plan FOREIGN KEY (plan_id) REFERENCES plans(id) ON DELETE RESTRICT,
  CONSTRAINT fk_order_sub  FOREIGN KEY (subscription_id) REFERENCES subscriptions(id) ON DELETE SET NULL,
  CONSTRAINT fk_order_coupon FOREIGN KEY (coupon_id) REFERENCES coupons(id) ON DELETE SET NULL,
  CONSTRAINT ck_orders_status CHECK (status IN ('PENDING','PAID','CANCELED','FAILED','REFUNDED'))
) ENGINE=InnoDB;

CREATE TABLE billing_payments (
  id                 BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  order_id           BIGINT UNSIGNED NOT NULL,

  provider           VARCHAR(20) NOT NULL, -- VNPAY/MOMO/ZALOPAY/BANK/CASH
  provider_txn_id    VARCHAR(100) NULL,
  idempotency_key    VARCHAR(80) NOT NULL,

  amount_vnd         DECIMAL(12,2) NOT NULL,
  status             VARCHAR(20) NOT NULL DEFAULT 'INIT', -- INIT/SUCCEEDED/FAILED

  raw_payload_json   TEXT NULL,
  paid_at            DATETIME NULL,

  created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE KEY uq_payment_idempotency (idempotency_key),
  UNIQUE KEY uq_provider_txn (provider, provider_txn_id),
  KEY idx_pay_order (order_id, status),

  CONSTRAINT fk_pay_order FOREIGN KEY (order_id) REFERENCES billing_orders(id) ON DELETE CASCADE,
  CONSTRAINT ck_pay_provider CHECK (provider IN ('VNPAY','MOMO','ZALOPAY','BANK','CASH')),
  CONSTRAINT ck_pay_status CHECK (status IN ('INIT','SUCCEEDED','FAILED'))
) ENGINE=InnoDB;

-- ============================================================
-- 13) Triggers (role integrity + denormalized sync)
-- ============================================================

DELIMITER $$

-- Job Seeker profile must match role
CREATE TRIGGER trg_js_profile_role_check
BEFORE INSERT ON job_seeker_profiles
FOR EACH ROW
BEGIN
  DECLARE r VARCHAR(20);
  SELECT role INTO r FROM users WHERE id = NEW.user_id;
  IF r IS NULL OR r <> 'JOB_SEEKER' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'User role must be JOB_SEEKER for job_seeker_profiles';
  END IF;
END$$

-- CCCD only for JOB_SEEKER
CREATE TRIGGER trg_cccd_only_job_seeker
BEFORE INSERT ON citizen_identities
FOR EACH ROW
BEGIN
  DECLARE r VARCHAR(20);
  SELECT role INTO r FROM users WHERE id = NEW.user_id;
  IF r IS NULL OR r <> 'JOB_SEEKER' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Only JOB_SEEKER can have citizen identity (CCCD)';
  END IF;
END$$

-- Employer profile must match role
CREATE TRIGGER trg_emp_profile_role_check
BEFORE INSERT ON employer_profiles
FOR EACH ROW
BEGIN
  DECLARE r VARCHAR(20);
  SELECT role INTO r FROM users WHERE id = NEW.user_id;
  IF r IS NULL OR r <> 'EMPLOYER' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'User role must be EMPLOYER for employer_profiles';
  END IF;
END$$

-- Employer reps must match role
CREATE TRIGGER trg_emp_rep_role_check
BEFORE INSERT ON employer_representatives
FOR EACH ROW
BEGIN
  DECLARE r VARCHAR(20);
  SELECT role INTO r FROM users WHERE id = NEW.employer_user_id;
  IF r IS NULL OR r <> 'EMPLOYER' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'User role must be EMPLOYER for employer_representatives';
  END IF;
END$$

-- Employer docs must match role
CREATE TRIGGER trg_emp_docs_role_check
BEFORE INSERT ON employer_verification_documents
FOR EACH ROW
BEGIN
  DECLARE r VARCHAR(20);
  SELECT role INTO r FROM users WHERE id = NEW.employer_user_id;
  IF r IS NULL OR r <> 'EMPLOYER' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'User role must be EMPLOYER for employer_verification_documents';
  END IF;
END$$

-- Sync jobs.employer_verified when employer verified badge changes
CREATE TRIGGER trg_emp_verified_update_jobs
AFTER UPDATE ON employer_profiles
FOR EACH ROW
BEGIN
  IF NEW.verified_badge <> OLD.verified_badge THEN
    UPDATE jobs
       SET employer_verified = NEW.verified_badge
     WHERE employer_id = NEW.user_id;
  END IF;
END$$

DELIMITER ;

-- ============================================================
-- Saved Searches (Job Search Filters)
-- ============================================================

CREATE TABLE saved_searches (
  id                      BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id                 BIGINT UNSIGNED NOT NULL,
  name                    VARCHAR(255) NOT NULL,
  search_criteria_json    TEXT NOT NULL,
  notification_enabled    TINYINT(1) NOT NULL DEFAULT 0,
  created_at              DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at              DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_saved_searches_user_id (user_id),
  KEY idx_saved_searches_created_at (created_at),
  CONSTRAINT fk_saved_searches_user_id 
    FOREIGN KEY (user_id) 
    REFERENCES users (id) 
    ON DELETE CASCADE
) ENGINE=InnoDB;



-- ============================================================
-- Slidebars/Banners table for Homepage Slidebar feature
-- ============================================================
CREATE TABLE slidebars (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  title         VARCHAR(255) NOT NULL,
  image_url     VARCHAR(512) NOT NULL,
  link_url      VARCHAR(512),
  display_order INT NOT NULL DEFAULT 0,
  is_active     TINYINT(1) NOT NULL DEFAULT 1,
  start_time    DATETIME DEFAULT NULL,
  end_time      DATETIME DEFAULT NULL,
  created_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_slidebars_active (is_active),
  KEY idx_slidebars_order (display_order),
  KEY idx_slidebars_time (start_time, end_time)
) ENGINE=InnoDB;
