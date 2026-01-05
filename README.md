# VIỆC NHANH - Nền Tảng Kết Nối Việc Làm Part-time Nhanh Chóng 🚀

## 📋 TỔNG QUAN DỰ ÁN

**Việc Nhanh** là nền tảng kết nối việc làm part-time/ngắn hạn được thiết kế dành riêng cho thị trường Việt Nam, giải quyết bài toán tuyển dụng nhanh cho các hộ kinh doanh nhỏ và người tìm việc.

### 🎯 Mục Tiêu Cốt Lõi

**Kết nối nhanh – đúng người – đúng chỗ – đúng thời điểm**

- ⚡ Kết nối việc làm trong vòng **24h**
- 📍 Tuyển dụng theo **vị trí địa lý**
- 🔐 Hạn chế lừa đảo bằng **xác minh pháp lý**
- 👆 Quy trình ứng tuyển **1-click**

---

## 🔥 BÀI TOÁN THỰC TẾ

### Nhu Cầu Việc Làm Part-time Tại Việt Nam

**Nguồn cung:**
- Quán café, trà sữa
- Shop bán lẻ
- Gia sư, dạy thêm
- Công việc thời vụ, freelancer đơn giản

**Vấn Đề Hiện Tại:**
- ❌ Tuyển người **chậm**
- ❌ Lừa đảo / bom việc
- ❌ Không xác minh danh tính
- ❌ Quy trình **rườm rà** (CV, phỏng vấn không cần thiết)

---

## 👥 ĐỐI TƯỢNG SỬ DỤNG

### 1. Người Tìm Việc (Job Seeker)
- Sinh viên, lao động bán thời gian, freelancer
- **Nhu cầu:**
  - Việc gần vị trí hiện tại
  - Thời gian linh hoạt
  - Tin tuyển đáng tin cậy

### 2. Nhà Tuyển Dụng (Employer)
- Chủ quán café, hộ kinh doanh cá thể, trung tâm dạy thêm
- **Nhu cầu:**
  - Tuyển nhanh, có người làm ngay
  - Không quy trình phức tạp

### 3. Staff
- Duyệt xác minh CCCD, employer profiles
- Giám sát và xử lý reports, chống gian lận

### 4. Admin
- Quản lý hệ thống, gói dịch vụ

---

## ✨ CÁC CHỨC NĂNG CHÍNH

### 1. 📍 Tuyển Dụng Theo Vị Trí (Location-based Hiring)
Việc làm hiển thị theo:
- Khoảng cách (km)
- Thời gian đăng
- Độ uy tín nhà tuyển dụng

### 2. 🔥 Flash Job (Việc Gấp)
- Tin tuyển trong vài giờ
- Ưu tiên hiển thị
- Push notification cho người phù hợp

### 3. ⚡ Ứng Tuyển Nhanh (Quick Apply)
- Không upload CV
- Sử dụng Digital Profile
- **1 nút Apply**

### 4. 🛡️ Xác Minh & Uy Tín (Trust System)

**Người tìm việc:**
- Xác minh bằng CCCD
- Không lưu ảnh thô, chỉ lưu hash + thông tin cần thiết

**Nhà tuyển dụng:**
- Xác minh pháp lý: Hộ kinh doanh cá thể / Doanh nghiệp
- Ưu tiên hiển thị nếu đã xác minh

**Trust Score System (0-100):**
- **LOW** (0-40): Cảnh báo, hạn chế tính năng
- **NEUTRAL** (41-60): Mặc định
- **GOOD** (61-80): Tin cậy, ưu tiên hiển thị
- **EXCELLENT** (81-100): Rất uy tín, badge đặc biệt

### 5. 💳 Gói Dịch Vụ (Subscription)
- Free / Basic / Pro
- Giới hạn: Số tin đăng, Flash Job, Ưu tiên hiển thị

---

## 🏗️ KIẾN TRÚC HỆ THỐNG

Dự án áp dụng **Clean Architecture** với 4 layers:

```
┌─────────────────────────────────────┐
│     ViecNhanh.API (Entry Point)     │  ← HTTP Controllers, Middleware
├─────────────────────────────────────┤
│   ViecNhanh.Application (Use Case)  │  ← Business Logic, DTOs, Features
├─────────────────────────────────────┤
│     ViecNhanh.Domain (Core)         │  ← Entities, Value Objects, Enums
├─────────────────────────────────────┤
│ ViecNhanh.Infrastructure (Technical)│  ← EF Core, MySQL, JWT, Services
└─────────────────────────────────────┘
```

### Nguyên Tắc Dependency
- ✅ API → Application
- ✅ Application → Domain
- ✅ Infrastructure → Application + Domain
- ❌ Domain → **NOTHING** (pure business logic)

### Chi Tiết Từng Layer

#### 1. ViecNhanh.Domain (CORE)
```
Domain/
├── Entities/          (User, Job, JobApplication, Review)
├── Profiles/          (JobSeekerProfile, EmployerProfile)
├── ValueObjects/      (Address, CCCDInfo)
├── Enums/             (UserRole, JobStatus, VerificationStatus)
└── Common/            (BaseEntity)
```
✔ **Không biết** HTTP, Database, JWT

#### 2. ViecNhanh.Application (USE CASE)
```
Application/
├── Interfaces/        (IRepository, IService)
├── Features/          (Auth, Jobs, Applications, Verification)
├── DTOs/              (Request/Response models)
└── Exceptions/        (Domain exceptions)
```
✔ Định nghĩa rule  
❌ **Không** SQL, EF

#### 3. ViecNhanh.Infrastructure (IMPLEMENTATION)
```
Infrastructure/
├── Persistence/       (AppDbContext - MySQL)
├── Repositories/      (UserRepository, JobRepository)
├── Services/          (JwtService, PasswordHasher)
└── DependencyInjection/
```
✔ EF Core, MySQL, JWT, Hash password

#### 4. ViecNhanh.API (ENTRY POINT)
```
API/
├── Controllers/       (AuthController, JobsController)
├── Middleware/        (ExceptionMiddleware)
├── Filters/
└── Program.cs
```
✔ Orchestration  
❌ **Không** business logic

---

## 🗄️ DATABASE SCHEMA

### Công Nghệ
- **MySQL 8.0.16+**
- **InnoDB Engine**
- **utf8mb4 Encoding**
- **SPATIAL INDEX** (SRID 4326) cho location-based search

### Các Bảng Chính

#### 👤 Identity & Profiles
- `users` - Thông tin user (email, phone, role, verified_badge)
- `user_handles` - Username/handle unique
- `job_seeker_profiles` - Profile người tìm việc (bio, location, availability)
- `job_seeker_skills` - Mapping skills
- `job_seeker_availability` - Lịch rảnh theo tuần
- `employer_profiles` - Profile nhà tuyển dụng (business info, legal type)

#### 🔐 Verification & Trust
- `citizen_identities` - Thông tin CCCD (hash, không lưu số thô)
- `citizen_identity_documents` - Ảnh CCCD (URL private storage)
- `employer_representatives` - Người đại diện pháp lý
- `employer_verification_documents` - Giấy phép kinh doanh, ảnh storefront
- `trust_score_cache` - **[NEW]** Cache điểm uy tín (0-100)

#### 💼 Jobs & Applications
- `jobs` - Tin tuyển dụng (location POINT, flash_job, **positions tracking**)
- `job_categories` - Danh mục công việc
- `job_required_skills` - Kỹ năng yêu cầu
- `job_media` - Ảnh/video công việc
- `applications` - Đơn ứng tuyển
- `reviews` - Đánh giá 2 chiều (1-5 sao)

#### 🔔 Notifications
- `notification_templates` - **[NEW]** Template với biến `{{job_title}}`, `{{location}}`
- `notifications` - Thông báo (IN_APP, PUSH, EMAIL, SMS)

#### 🚨 Anti-Fraud
- `reports` - Báo cáo (USER/JOB/APPLICATION/**REVIEW**)
- `report_evidence` - Bằng chứng đính kèm

#### 💳 Subscription & Billing
- `plans` - Gói dịch vụ (Free/Basic/Pro)
- `feature_definitions` - **[NEW]** Định nghĩa features (tránh typo)
- `plan_features` - Features của từng plan
- `subscriptions` - Subscription của user
- `subscription_usages` - Theo dõi usage
- `coupons` - Mã giảm giá
- `billing_orders` - Đơn hàng
- `billing_payments` - Thanh toán (VNPay/Momo/ZaloPay)

#### 🔒 Security
- `auth_refresh_tokens` - Refresh token với rotation
- `auth_otps` - OTP cho email/SMS verification
- `auth_login_attempts` - Rate limiting
- `device_tokens` - Push notification tokens

#### 📊 Audit & Logs
- `audit_logs` - Log tất cả hành động quan trọng

---

## 🆕 CÁC CẢI TIẾN DATABASE V2

### 1. ✅ STAFF Role (HIGH PRIORITY)
Thêm role `STAFF` vào `users.role` enum cho nhân viên kiểm duyệt.

### 2. ✅ Positions Tracking (MEDIUM PRIORITY)
```sql
jobs:
  positions_available INT  -- Số lượng cần tuyển
  positions_filled    INT  -- Đã tuyển được
```
→ Tự động đóng tin khi `positions_filled >= positions_available`

### 3. ✅ Report Reviews (MEDIUM PRIORITY)
`reports.target_type` thêm giá trị `REVIEW` để report reviews gian lận.

### 4. ✅ Trust Score System (NEW TABLE)
Bảng `trust_score_cache` lưu điểm uy tín:
- Metrics: total_reviews, average_rating, completed_jobs, no_show_count
- Score: 0-100, 4 levels (LOW/NEUTRAL/GOOD/EXCELLENT)
- Auto-recalculate khi có review mới hoặc job completed

### 5. ✅ Notification Templates (NEW TABLE)
Quản lý template tập trung với biến:
- `{{job_title}}`, `{{location}}`, `{{salary}}`, `{{company_name}}`
- Multi-channel: IN_APP, PUSH, EMAIL, SMS

### 6. ✅ Feature Definitions (NEW TABLE)
Định nghĩa features cho subscription:
- `POST_JOBS_PER_MONTH`, `FLASH_JOBS_PER_MONTH`
- `PRIORITY_LISTING`, `ADVANCED_ANALYTICS`
- Reference integrity với `plan_features`

---

## 🚀 SETUP & DEPLOYMENT

### Prerequisites
- MySQL 8.0.16+
- .NET 8 SDK
- Visual Studio 2022 hoặc VS Code

### 1. Setup Database

#### Option A: Database Mới (Recommended)
```bash
# Tạo database từ schema
mysql -u root -p < exedatabase.sql

# Import dữ liệu mẫu (optional)
mysql -u root -p viecnhanh < seed_improvements.sql
```

#### Option B: Migration từ V1 (nếu có)
```bash
# Backup trước!!!
mysqldump -u root -p viecnhanh > backup_v1.sql

# Chạy migration
mysql -u root -p viecnhanh < migration_v2.sql

# Import seed data
mysql -u root -p viecnhanh < seed_improvements.sql
```

### 2. Configure Connection String

Chỉnh `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=viecnhanh;User=root;Password=yourpassword;"
  }
}
```

### 3. Build & Run

```bash
cd ViecNhanh
dotnet restore
dotnet build
cd ViecNhanh.API
dotnet run
```

API sẽ chạy tại: `https://localhost:5001`

---

## 📊 QUERIES MẪU

### Tìm employers với trust score cao
```sql
SELECT 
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
ORDER BY t.trust_score DESC;
```

### Jobs gần vị trí (10km radius)
```sql
SELECT 
  id, 
  title, 
  ST_Distance_Sphere(
    location, 
    ST_GeomFromText('POINT(106.6297 10.8231)', 4326)  -- Vị trí user
  ) / 1000 AS distance_km
FROM jobs
WHERE status = 'OPEN'
  AND ST_Distance_Sphere(
    location, 
    ST_GeomFromText('POINT(106.6297 10.8231)', 4326)
  ) <= 10000
ORDER BY distance_km;
```

### Jobs sắp đủ người
```sql
SELECT 
  id,
  title,
  positions_available,
  positions_filled,
  (positions_available - positions_filled) as remaining
FROM jobs
WHERE status = 'OPEN'
  AND positions_filled >= (positions_available * 0.8)
ORDER BY remaining ASC;
```

---

## 🧪 TESTING

### Verify Database
```sql
-- Check tables
SHOW TABLES;

-- Check STAFF role
SELECT * FROM users WHERE role = 'STAFF';

-- Check new tables
SHOW TABLES LIKE '%trust%';
SHOW TABLES LIKE '%notification_templates%';

-- Check constraints
SELECT CONSTRAINT_NAME, CHECK_CLAUSE
FROM information_schema.CHECK_CONSTRAINTS
WHERE TABLE_SCHEMA = 'viecnhanh';
```

---

## 📈 NEXT STEPS - Application Layer

### 1. Trust Score Calculation Service
```csharp
public async Task RecalculateScore(long userId)
{
    // Fetch metrics: reviews, completed jobs, no-shows
    // Calculate weighted score
    // Update trust_score_cache
    
    var score = (averageRating * 0.4) 
              + (completionRate * 0.3) 
              + (verifiedBonus * 0.2) 
              + (tenureBonus * 0.1);
}
```

**Triggers:**
- Khi nhận review mới
- Khi application completed/no_show
- Cron job: mỗi ngày 2AM

### 2. Job Auto-Close Logic
```csharp
public async Task OnApplicationAccepted(long applicationId)
{
    job.PositionsFilled++;
    
    if (job.PositionsFilled >= job.PositionsAvailable)
    {
        job.Status = JobStatus.CLOSED;
        await SendNotification("JOB_CLOSED_FULL");
    }
}
```

### 3. Notification Template Rendering
```csharp
public async Task SendNotification(string templateKey, Dictionary<string, string> vars)
{
    var template = await GetTemplate(templateKey);
    var title = RenderTemplate(template.TitleTemplate, vars);
    var body = RenderTemplate(template.BodyTemplate, vars);
    
    // Send to multiple channels: IN_APP, PUSH, EMAIL, SMS
}
```

### 4. Feature Limit Checker
```csharp
public async Task<bool> CanPostJob(long employerId)
{
    var subscription = await GetActiveSubscription(employerId);
    var feature = await GetPlanFeature(subscription.PlanId, "POST_JOBS_PER_MONTH");
    var usage = await GetUsage(subscription.Id, "POST_JOBS");
    
    return usage.UsedCount < feature.ValueInt;
}
```

---

## ⚠️ LƯU Ý QUAN TRỌNG

### Security
- **CCCD/Tax code**: Hash bằng SHA-256 + salt, không lưu số thô
- **Document URLs**: Private storage với signed URLs
- **Passwords**: BCrypt với salt
- **Refresh tokens**: Token rotation, family tracking
- **Rate limiting**: Theo IP và user_id

### Performance
- **Trust Score**: Tính toán async, không block user actions
- **Location Search**: SPATIAL INDEX cho queries nhanh
- **Notifications**: Queue-based system (Redis/RabbitMQ)
- **Feature Limits**: Cache trong Redis (TTL 1h)

### Data Integrity
- Foreign keys với proper `ON DELETE` actions
- CHECK constraints cho enum values
- Unique constraints cho business rules
- Triggers cho role validation và denormalization

---

## 📞 SUPPORT & CONTRIBUTION

### Báo Lỗi
Tạo issue tại GitHub repository với:
- Mô tả lỗi chi tiết
- Steps to reproduce
- Expected vs Actual behavior
- Logs (nếu có)

### Đóng Góp
1. Fork repository
2. Tạo feature branch: `git checkout -b feature/AmazingFeature`
3. Commit changes: `git commit -m 'Add some AmazingFeature'`
4. Push to branch: `git push origin feature/AmazingFeature`
5. Tạo Pull Request

---

## 📝 CHANGELOG

### V2.0 (2026-01-05)
- ✅ Added STAFF role
- ✅ Added positions tracking for jobs
- ✅ Added REVIEW to reports target_type
- ✅ Added trust_score_cache table
- ✅ Added notification_templates table
- ✅ Added feature_definitions table
- ✅ Updated indexes for better performance

### V1.0 (Initial)
- Initial database schema
- Clean Architecture setup
- Core features: Auth, Jobs, Applications, Reviews
- Location-based search with SPATIAL INDEX
- Subscription & Billing system

---

## 📄 LICENSE

[Chưa xác định - To be determined]

---

## 🎉 KẾT LUẬN

**Việc Nhanh** là giải pháp toàn diện cho bài toán tuyển dụng part-time tại Việt Nam, với:

- ⚡ **Tốc độ**: Kết nối trong 24h
- 🛡️ **An toàn**: Xác minh pháp lý đầy đủ
- 📍 **Chính xác**: Location-based matching
- 🏗️ **Mở rộng**: Clean Architecture, dễ maintain

**Database V2 đã sẵn sàng để support đầy đủ các tính năng của Việc Nhanh!**

---

**Made with ❤️ for Vietnamese job market**
