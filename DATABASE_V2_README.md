# VIEC NHANH DATABASE V2 🚀

## 📋 Tổng Quan

Database V2 là phiên bản cải tiến của Việc Nhanh với 6 cải tiến quan trọng để hoàn thiện logic nghiệp vụ.

---

## 🆕 Có Gì Mới?

### 1. **STAFF Role** (HIGH PRIORITY) ✅
- Thêm role `STAFF` cho nhân viên kiểm duyệt
- Dùng để duyệt xác minh CCCD, employer profiles
- Giám sát và xử lý reports

### 2. **Positions Tracking** (MEDIUM PRIORITY) ✅
- Thêm `positions_available` và `positions_filled` vào bảng `jobs`
- Tự động đóng tin khi tuyển đủ người
- Hiển thị "còn X vị trí" cho ứng viên

### 3. **Report Reviews** (MEDIUM PRIORITY) ✅
- Có thể report reviews gian lận/spam
- `reports.target_type` bổ sung giá trị `REVIEW`

### 4. **Trust Score System** (LOW PRIORITY) ✅
- Bảng `trust_score_cache` lưu điểm uy tín 0-100
- 4 levels: LOW, NEUTRAL, GOOD, EXCELLENT
- Tính từ: reviews, completed jobs, verified badge, behavior

### 5. **Notification Templates** (LOW PRIORITY) ✅
- Quản lý template tập trung
- Hỗ trợ biến: `{{job_title}}`, `{{location}}`, etc.
- Đa kênh: IN_APP, PUSH, EMAIL, SMS

### 6. **Feature Definitions** (LOW PRIORITY) ✅
- Quản lý features cho subscription plans
- Tránh typo trong `feature_key`
- Reference integrity với `plan_features`

---

## 📁 Cấu Trúc Files

```
ViecNhanh/
├── exedatabase.sql          # Schema database v2 (UPDATED)
├── migration_v2.sql         # Script nâng cấp từ v1 -> v2
├── seed_improvements.sql    # Dữ liệu mẫu cho bảng mới
├── IMPROVEMENTS_LOG.md      # Chi tiết các thay đổi
└── DATABASE_V2_README.md    # File này
```

---

## 🚀 Cách Sử Dụng

### Option 1: Setup Database Mới (Recommended)

```bash
# 1. Tạo database mới từ schema v2
mysql -u root -p < exedatabase.sql

# 2. Import dữ liệu mẫu
mysql -u root -p viecnhanh < seed_improvements.sql
```

### Option 2: Nâng Cấp Từ V1 Lên V2

```bash
# 1. BACKUP DATABASE TRƯỚC!!!
mysqldump -u root -p viecnhanh > backup_v1.sql

# 2. Chạy migration script
mysql -u root -p viecnhanh < migration_v2.sql

# 3. Import dữ liệu mẫu
mysql -u root -p viecnhanh < seed_improvements.sql

# 4. Verify
mysql -u root -p viecnhanh -e "SHOW TABLES LIKE '%trust%'"
```

---

## 📊 Bảng Mới

### 1. `trust_score_cache`

Lưu trữ điểm uy tín của user (cache để tránh tính real-time).

```sql
CREATE TABLE trust_score_cache (
  user_id             BIGINT UNSIGNED NOT NULL,
  role                VARCHAR(20) NOT NULL,
  
  -- Metrics
  total_reviews       INT UNSIGNED,
  average_rating      DECIMAL(3,2),
  completed_jobs      INT UNSIGNED,
  cancelled_jobs      INT UNSIGNED,
  no_show_count       INT UNSIGNED,
  
  -- Score
  trust_score         DECIMAL(5,2) DEFAULT 50.00,  -- 0-100
  trust_level         VARCHAR(20) DEFAULT 'NEUTRAL',
  
  PRIMARY KEY (user_id)
);
```

**Trust Levels:**
- `LOW` (0-40): Cảnh báo, hạn chế tính năng
- `NEUTRAL` (41-60): Mặc định
- `GOOD` (61-80): Tin cậy, ưu tiên hiển thị
- `EXCELLENT` (81-100): Rất uy tín, badge đặc biệt

### 2. `notification_templates`

Quản lý template cho notifications.

```sql
CREATE TABLE notification_templates (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  template_key    VARCHAR(60) NOT NULL,
  title_template  VARCHAR(255) NOT NULL,
  body_template   TEXT NOT NULL,
  type            VARCHAR(50) NOT NULL,
  channels        VARCHAR(100) DEFAULT 'IN_APP',
  PRIMARY KEY (id)
);
```

**Ví dụ:**
```sql
INSERT INTO notification_templates VALUES (
  'FLASH_JOB_NEARBY',
  'Có việc gấp gần bạn! 🔥',
  '{{job_title}} tại {{location}} - {{salary}}/{{unit}}',
  'FLASH_JOB',
  'IN_APP,PUSH'
);
```

### 3. `feature_definitions`

Định nghĩa các features cho subscription plans.

```sql
CREATE TABLE feature_definitions (
  id              BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  feature_key     VARCHAR(60) NOT NULL,
  feature_name    VARCHAR(120) NOT NULL,
  value_type      VARCHAR(10) NOT NULL,  -- BOOL/INT/STRING
  default_value   VARCHAR(255),
  PRIMARY KEY (id)
);
```

**Sample Features:**
- `POST_JOBS_PER_MONTH` (INT): Số tin đăng/tháng
- `FLASH_JOBS_PER_MONTH` (INT): Số tin gấp/tháng
- `PRIORITY_LISTING` (BOOL): Hiển thị ưu tiên
- `ADVANCED_ANALYTICS` (BOOL): Thống kê nâng cao

---

## 🔄 Cột Mới Trong Bảng Cũ

### `jobs` table
```sql
ALTER TABLE jobs ADD COLUMN
  positions_available INT UNSIGNED NOT NULL DEFAULT 1,
  positions_filled    INT UNSIGNED NOT NULL DEFAULT 0;
```

### `notifications` table
```sql
ALTER TABLE notifications ADD COLUMN
  template_key VARCHAR(60) NULL;
```

---

## 🎯 Next Steps - Application Layer

### 1. Trust Score Calculation Service

```csharp
public class TrustScoreService
{
    public async Task RecalculateScore(long userId)
    {
        // 1. Fetch metrics
        var reviews = await GetReviews(userId);
        var completedJobs = await GetCompletedJobs(userId);
        var noShows = await GetNoShowCount(userId);
        var verified = await IsVerified(userId);
        
        // 2. Calculate score
        var score = CalculateScore(
            averageRating: reviews.Average,
            completionRate: completedJobs / (completedJobs + noShows),
            verifiedBonus: verified ? 20 : 0
        );
        
        // 3. Update cache
        await UpdateTrustScoreCache(userId, score);
    }
}
```

**Triggers:**
- Khi nhận review mới
- Khi application completed/no_show
- Khi verified badge thay đổi
- Cron job: mỗi ngày 2AM

### 2. Job Auto-Close Logic

```csharp
public async Task OnApplicationAccepted(long applicationId)
{
    var application = await GetApplication(applicationId);
    var job = await GetJob(application.JobId);
    
    // Increment positions_filled
    job.PositionsFilled++;
    
    // Auto-close if full
    if (job.PositionsFilled >= job.PositionsAvailable)
    {
        job.Status = JobStatus.CLOSED;
        await SendNotification(job.EmployerId, "JOB_CLOSED_FULL", job);
    }
    
    await UpdateJob(job);
}
```

### 3. Notification Template Rendering

```csharp
public async Task SendNotification(
    long userId, 
    string templateKey, 
    Dictionary<string, string> variables)
{
    // 1. Get template
    var template = await GetTemplate(templateKey);
    
    // 2. Render
    var title = RenderTemplate(template.TitleTemplate, variables);
    var body = RenderTemplate(template.BodyTemplate, variables);
    
    // 3. Send to channels
    foreach (var channel in template.Channels.Split(','))
    {
        switch (channel)
        {
            case "IN_APP":
                await SaveInAppNotification(userId, title, body);
                break;
            case "PUSH":
                await SendPushNotification(userId, title, body);
                break;
            case "EMAIL":
                await SendEmail(userId, title, body);
                break;
            case "SMS":
                await SendSMS(userId, body);
                break;
        }
    }
}
```

### 4. Feature Limit Checker

```csharp
public async Task<bool> CanPostJob(long employerId)
{
    var subscription = await GetActiveSubscription(employerId);
    if (subscription == null) return false;
    
    // Get feature limit
    var feature = await GetPlanFeature(
        subscription.PlanId, 
        "POST_JOBS_PER_MONTH"
    );
    
    // Check usage
    var usage = await GetUsage(
        subscription.Id, 
        "POST_JOBS", 
        DateTime.Now
    );
    
    return usage.UsedCount < feature.ValueInt;
}
```

---

## 🔍 Queries Mẫu

### Tìm employers với trust score cao
```sql
SELECT 
  u.id,
  u.display_name,
  ep.business_name,
  t.trust_score,
  t.trust_level,
  t.average_rating
FROM users u
JOIN employer_profiles ep ON u.id = ep.user_id
JOIN trust_score_cache t ON u.id = t.user_id
WHERE t.trust_level IN ('GOOD', 'EXCELLENT')
  AND u.status = 'ACTIVE'
ORDER BY t.trust_score DESC
LIMIT 20;
```

### Jobs sắp đủ người
```sql
SELECT 
  j.id,
  j.title,
  j.positions_available,
  j.positions_filled,
  (j.positions_available - j.positions_filled) as remaining
FROM jobs j
WHERE j.status = 'OPEN'
  AND j.positions_filled >= (j.positions_available * 0.8)
ORDER BY remaining ASC;
```

### Top notification templates được dùng nhiều
```sql
SELECT 
  nt.template_key,
  nt.title_template,
  COUNT(n.id) as usage_count
FROM notification_templates nt
LEFT JOIN notifications n ON nt.template_key = n.template_key
WHERE nt.is_active = 1
GROUP BY nt.id
ORDER BY usage_count DESC;
```

---

## ⚠️ Breaking Changes

### 1. Users Table
- `role` enum thêm giá trị `'STAFF'`
- **Migration:** Các existing constraints sẽ được update

### 2. Reports Table
- `target_type` enum thêm giá trị `'REVIEW'`
- **Migration:** Constraint được update

### 3. Plan Features
- Giờ require foreign key đến `feature_definitions`
- **Migration:** Cần insert features vào `feature_definitions` trước

---

## 📈 Performance Considerations

### Indexes Mới
- `trust_score_cache`: Indexed by `(role, trust_score DESC)`
- `jobs`: Indexed by `(positions_available, positions_filled, status)`
- `notification_templates`: Indexed by `(is_active, type)`

### Recommendations
1. **Trust Score**: Tính toán async, không block user actions
2. **Notifications**: Queue-based system (Redis/RabbitMQ)
3. **Feature Limits**: Cache plan features trong Redis (TTL 1h)

---

## 🧪 Testing

### Verify Migration
```sql
-- Check STAFF role
SELECT * FROM users WHERE role = 'STAFF';

-- Check positions columns
DESC jobs;

-- Check new tables
SHOW TABLES LIKE '%trust%';
SHOW TABLES LIKE '%notification_templates%';
SHOW TABLES LIKE '%feature_definitions%';

-- Check constraints
SELECT 
  CONSTRAINT_NAME,
  CHECK_CLAUSE
FROM information_schema.CHECK_CONSTRAINTS
WHERE TABLE_SCHEMA = 'viecnhanh'
  AND TABLE_NAME IN ('users', 'reports', 'jobs');
```

---

## 📞 Support

Nếu gặp vấn đề trong quá trình migration hoặc có câu hỏi:

1. Đọc kỹ `IMPROVEMENTS_LOG.md`
2. Check migration logs
3. Restore từ backup nếu cần

---

## 📝 Changelog

### V2 (2026-01-05)
- ✅ Added STAFF role
- ✅ Added positions tracking for jobs
- ✅ Added REVIEW to reports target_type
- ✅ Added trust_score_cache table
- ✅ Added notification_templates table
- ✅ Added feature_definitions table
- ✅ Updated indexes for better performance

### V1 (Initial)
- Initial database schema

---

**🎉 MIGRATION COMPLETED SUCCESSFULLY!**

Database V2 hiện đã sẵn sàng để support đầy đủ các tính năng của Việc Nhanh!

