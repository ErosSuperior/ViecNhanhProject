/* ============================================================
   VIEC NHANH - MIGRATION TO V2
   Script nâng cấp từ database v1 lên v2
   
   INSTRUCTIONS:
   1. Backup database trước khi chạy: mysqldump viecnhanh > backup.sql
   2. Chạy script này: mysql viecnhanh < migration_v2.sql
   3. Verify kết quả
   4. Chạy seed_improvements.sql để thêm dữ liệu mẫu
   ============================================================ */

USE viecnhanh;

SET sql_mode = 'STRICT_TRANS_TABLES,NO_ENGINE_SUBSTITUTION';

-- ============================================================
-- STEP 1: Update existing constraints
-- ============================================================

-- 1.1) Add STAFF role to users table
ALTER TABLE users 
  DROP CONSTRAINT IF EXISTS ck_users_role;

ALTER TABLE users 
  ADD CONSTRAINT ck_users_role 
  CHECK (role IN ('JOB_SEEKER','EMPLOYER','STAFF','ADMIN'));

-- 1.2) Add REVIEW to reports target_type
ALTER TABLE reports 
  DROP CONSTRAINT IF EXISTS ck_reports_target_type;

ALTER TABLE reports 
  ADD CONSTRAINT ck_reports_target_type 
  CHECK (target_type IN ('USER','JOB','APPLICATION','REVIEW'));

-- ============================================================
-- STEP 2: Add new columns to existing tables
-- ============================================================

-- 2.1) Jobs table - add positions tracking
ALTER TABLE jobs 
  ADD COLUMN positions_available INT UNSIGNED NOT NULL DEFAULT 1 
    COMMENT 'Số lượng cần tuyển' AFTER description,
  ADD COLUMN positions_filled INT UNSIGNED NOT NULL DEFAULT 0 
    COMMENT 'Đã tuyển được' AFTER positions_available;

-- Add constraint
ALTER TABLE jobs 
  ADD CONSTRAINT ck_jobs_positions 
  CHECK (positions_filled <= positions_available);

-- 2.2) Notifications table - add template_key
ALTER TABLE notifications 
  ADD COLUMN template_key VARCHAR(60) NULL 
    COMMENT 'Reference to notification_templates' AFTER user_id,
  ADD INDEX idx_noti_template (template_key);

-- ============================================================
-- STEP 3: Create new tables
-- ============================================================

-- 3.1) Trust Score Cache
CREATE TABLE IF NOT EXISTS trust_score_cache (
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

-- 3.2) Notification Templates
CREATE TABLE IF NOT EXISTS notification_templates (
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
) ENGINE=InnoDB;

-- 3.3) Feature Definitions
CREATE TABLE IF NOT EXISTS feature_definitions (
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

-- ============================================================
-- STEP 4: Add new foreign keys
-- ============================================================

-- 4.1) Notifications -> notification_templates
ALTER TABLE notifications 
  ADD CONSTRAINT fk_noti_template 
  FOREIGN KEY (template_key) 
  REFERENCES notification_templates(template_key) 
  ON DELETE SET NULL;

-- 4.2) plan_features -> feature_definitions
ALTER TABLE plan_features 
  ADD CONSTRAINT fk_plan_features_feature 
  FOREIGN KEY (feature_key) 
  REFERENCES feature_definitions(feature_key) 
  ON DELETE RESTRICT;

-- ============================================================
-- STEP 5: Populate trust_score_cache for existing users
-- ============================================================

INSERT INTO trust_score_cache (
  user_id, 
  role, 
  trust_score, 
  trust_level, 
  has_verified_badge
)
SELECT 
  u.id,
  u.role,
  CASE 
    WHEN u.verified_badge = 1 THEN 70.00
    ELSE 50.00
  END as trust_score,
  CASE 
    WHEN u.verified_badge = 1 THEN 'GOOD'
    ELSE 'NEUTRAL'
  END as trust_level,
  u.verified_badge
FROM users u
WHERE u.role IN ('JOB_SEEKER', 'EMPLOYER')
  AND NOT EXISTS (
    SELECT 1 FROM trust_score_cache WHERE user_id = u.id
  );

-- ============================================================
-- STEP 6: Update indexes for performance (optional)
-- ============================================================

-- Add index for trust score queries
CREATE INDEX IF NOT EXISTS idx_users_verified_badge 
  ON users(verified_badge, role);

-- Add index for job positions queries
CREATE INDEX IF NOT EXISTS idx_jobs_positions 
  ON jobs(positions_available, positions_filled, status);

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT 'Migration v1 -> v2 completed successfully!' as Status;

-- Verify new tables
SELECT 
  'trust_score_cache' as table_name, 
  COUNT(*) as row_count 
FROM trust_score_cache
UNION ALL
SELECT 
  'notification_templates' as table_name, 
  COUNT(*) as row_count 
FROM notification_templates
UNION ALL
SELECT 
  'feature_definitions' as table_name, 
  COUNT(*) as row_count 
FROM feature_definitions;

