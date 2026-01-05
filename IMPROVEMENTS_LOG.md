# DATABASE IMPROVEMENTS LOG

## Ngày: 2026-01-05

### Tổng quan
Cập nhật schema database `exedatabase.sql` để hoàn thiện logic nghiệp vụ theo tài liệu `viecnhanh.md`

---

## 🎯 CÁC CẢI TIẾN ĐÃ THỰC HIỆN

### 1. ✅ THÊM STAFF ROLE (HIGH PRIORITY)

**Thay đổi:** Bảng `users`
```sql
-- Trước:
CONSTRAINT ck_users_role CHECK (role IN ('JOB_SEEKER','EMPLOYER','ADMIN'))

-- Sau:
CONSTRAINT ck_users_role CHECK (role IN ('JOB_SEEKER','EMPLOYER','STAFF','ADMIN'))
```

**Lý do:** Theo document, STAFF có vai trò:
- Duyệt xác minh
- Giám sát gian lận

---

### 2. ✅ THÊM POSITIONS TRACKING (MEDIUM PRIORITY)

**Thay đổi:** Bảng `jobs`
```sql
-- Thêm 2 cột mới:
positions_available INT UNSIGNED NOT NULL DEFAULT 1, -- Số lượng cần tuyển
positions_filled    INT UNSIGNED NOT NULL DEFAULT 0, -- Đã tuyển được

-- Thêm constraint:
CONSTRAINT ck_jobs_positions CHECK (positions_filled <= positions_available)
```

**Lợi ích:**
- Biết được cần tuyển bao nhiêu người
- Tự động đóng tin khi đủ người (logic tầng Application)
- Hiển thị "còn X vị trí" cho ứng viên

---

### 3. ✅ THÊM REVIEW VÀO REPORTS (MEDIUM PRIORITY)

**Thay đổi:** Bảng `reports`
```sql
-- Trước:
target_type VARCHAR(20) NOT NULL, -- USER/JOB/APPLICATION
CONSTRAINT ck_reports_target_type CHECK (target_type IN ('USER','JOB','APPLICATION'))

-- Sau:
target_type VARCHAR(20) NOT NULL, -- USER/JOB/APPLICATION/REVIEW
CONSTRAINT ck_reports_target_type CHECK (target_type IN ('USER','JOB','APPLICATION','REVIEW'))
```

**Lợi ích:**
- Chống fake reviews
- Report review lừa đảo, spam

---

### 4. ✅ THÊM TRUST SCORE SYSTEM (LOW PRIORITY)

**Bảng mới:** `trust_score_cache`

```sql
CREATE TABLE trust_score_cache (
  user_id             BIGINT UNSIGNED NOT NULL,
  role                VARCHAR(20) NOT NULL,
  
  -- Metrics
  total_reviews       INT UNSIGNED NOT NULL DEFAULT 0,
  average_rating      DECIMAL(3,2) NULL,
  completed_jobs      INT UNSIGNED NOT NULL DEFAULT 0,
  cancelled_jobs      INT UNSIGNED NOT NULL DEFAULT 0,
  no_show_count       INT UNSIGNED NOT NULL DEFAULT 0,
  
  -- Trust score 0-100
  trust_score         DECIMAL(5,2) NOT NULL DEFAULT 50.00,
  trust_level         VARCHAR(20) NOT NULL DEFAULT 'NEUTRAL',
  
  -- Flags
  has_verified_badge  TINYINT(1) NOT NULL DEFAULT 0,
  is_flagged          TINYINT(1) NOT NULL DEFAULT 0,
  
  last_calculated_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  ...
)
```

**Lợi ích:**
- Cache để tránh tính toán real-time
- Ranking "độ uy tín nhà tuyển dụng" theo document
- Tích hợp nhiều yếu tố: reviews, verified badge, behavior

**Trust Level:**
- LOW (0-40): Cảnh báo
- NEUTRAL (41-60): Mặc định
- GOOD (61-80): Tin cậy
- EXCELLENT (81-100): Rất uy tín

---

### 5. ✅ THÊM NOTIFICATION TEMPLATES (LOW PRIORITY)

**Bảng mới:** `notification_templates`

```sql
CREATE TABLE notification_templates (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  template_key    VARCHAR(60) NOT NULL,
  title_template  VARCHAR(255) NOT NULL,
  body_template   TEXT NOT NULL,
  type            VARCHAR(50) NOT NULL,
  channels        VARCHAR(100) NOT NULL DEFAULT 'IN_APP',
  ...
)
```

**Cập nhật:** Bảng `notifications`
```sql
-- Thêm:
template_key VARCHAR(60) NULL,
CONSTRAINT fk_noti_template FOREIGN KEY (template_key) 
  REFERENCES notification_templates(template_key) ON DELETE SET NULL
```

**Lợi ích:**
- Quản lý template tập trung
- Dễ dàng A/B testing nội dung
- Hỗ trợ đa kênh: IN_APP, PUSH, EMAIL, SMS
- Template variables: `{{job_title}}`, `{{location}}`, `{{salary}}`

**Ví dụ:**
```
template_key: FLASH_JOB_NEARBY
title: "Có việc gấp gần bạn!"
body: "{{job_title}} tại {{location}} - Lương {{salary}}/giờ"
```

---

### 6. ✅ THÊM FEATURE DEFINITIONS (LOW PRIORITY)

**Bảng mới:** `feature_definitions`

```sql
CREATE TABLE feature_definitions (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  feature_key     VARCHAR(60) NOT NULL,
  feature_name    VARCHAR(120) NOT NULL,
  description     VARCHAR(500) NULL,
  value_type      VARCHAR(10) NOT NULL, -- BOOL/INT/STRING
  default_value   VARCHAR(255) NULL,
  is_active       TINYINT(1) NOT NULL DEFAULT 1,
  ...
)
```

**Cập nhật:** Bảng `plan_features`
```sql
-- Thêm foreign key:
CONSTRAINT fk_plan_features_feature 
  FOREIGN KEY (feature_key) 
  REFERENCES feature_definitions(feature_key) 
  ON DELETE RESTRICT
```

**Lợi ích:**
- Tránh typo trong `feature_key`
- Quản lý danh sách features tập trung
- Dễ dàng thêm/sửa/xóa features
- Metadata: tên hiển thị, mô tả, giá trị mặc định

**Ví dụ features:**
```sql
INSERT INTO feature_definitions (feature_key, feature_name, value_type, default_value) VALUES
('POST_JOBS_PER_MONTH', 'Số tin đăng mỗi tháng', 'INT', '5'),
('FLASH_JOBS_PER_MONTH', 'Số tin gấp mỗi tháng', 'INT', '0'),
('MAX_ACTIVE_JOBS', 'Số tin đang mở tối đa', 'INT', '3'),
('PRIORITY_LISTING', 'Hiển thị ưu tiên', 'BOOL', 'false'),
('ADVANCED_ANALYTICS', 'Thống kê nâng cao', 'BOOL', 'false');
```

---

## 📊 TỔNG KẾT

| Cải tiến | Mức độ | Trạng thái | Tác động |
|----------|--------|-----------|----------|
| STAFF role | HIGH | ✅ Hoàn thành | Security & Workflow |
| Positions tracking | MEDIUM | ✅ Hoàn thành | UX & Business Logic |
| Report REVIEW | MEDIUM | ✅ Hoàn thành | Anti-fraud |
| Trust Score System | LOW | ✅ Hoàn thành | Ranking & Trust |
| Notification Templates | LOW | ✅ Hoàn thành | Scalability |
| Feature Definitions | LOW | ✅ Hoàn thành | Data Integrity |

---

## 🚀 NEXT STEPS

### Tầng Application cần implement:

1. **Trust Score Calculation Service**
   - Trigger khi: review mới, application completed/no_show
   - Công thức: weighted average của ratings, completion rate, verified badge
   - Cron job: recalculate hàng ngày

2. **Job Auto-Close Logic**
   - Khi `positions_filled >= positions_available`
   - Set `jobs.status = 'CLOSED'`

3. **Notification Service**
   - Template rendering: replace `{{variables}}`
   - Multi-channel dispatch: IN_APP + PUSH + EMAIL + SMS

4. **Feature Limit Checker**
   - Check subscription limits trước khi post job
   - Check flash_jobs quota

5. **Report Moderation Workflow**
   - STAFF review reports
   - Auto-flag users/jobs with multiple reports

---

## 📝 NOTES

- Tất cả foreign keys đều có `ON DELETE` actions phù hợp
- Indexes đã được tối ưu cho các queries phổ biến
- Constraints đảm bảo data integrity
- Section numbers đã được cập nhật (7→13)

**File updated:** `exedatabase.sql`
**Date:** 2026-01-05
**Author:** AI Assistant

