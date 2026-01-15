/* ============================================================
   VIEC NHANH - SEED DATA FOR IMPROVEMENTS
   Dữ liệu mẫu cho các bảng mới được thêm vào
   ============================================================ */

USE viecnhanh;

-- ============================================================
-- 1) Feature Definitions (cho Subscription Plans)
-- ============================================================

INSERT INTO feature_definitions (feature_key, feature_name, description, value_type, default_value) VALUES
-- Job Posting Limits
('POST_JOBS_PER_MONTH', 'Số tin đăng mỗi tháng', 'Giới hạn số lượng tin tuyển dụng có thể đăng trong 1 tháng', 'INT', '5'),
('MAX_ACTIVE_JOBS', 'Số tin đang mở tối đa', 'Số lượng tin tuyển dụng có thể mở cùng lúc', 'INT', '3'),

-- Flash Jobs
('FLASH_JOBS_PER_MONTH', 'Số tin gấp mỗi tháng', 'Số lượng tin tuyển gấp (flash job) được phép đăng mỗi tháng', 'INT', '0'),
('FLASH_JOB_DURATION_HOURS', 'Thời hạn tin gấp (giờ)', 'Số giờ tối đa một tin flash job được hiển thị', 'INT', '24'),

-- Priority & Visibility
('PRIORITY_LISTING', 'Hiển thị ưu tiên', 'Tin tuyển dụng được hiển thị ưu tiên trên đầu danh sách', 'BOOL', 'false'),
('FEATURED_BADGE', 'Huy hiệu nổi bật', 'Hiển thị badge "Nổi bật" trên tin tuyển dụng', 'BOOL', 'false'),
('BOOST_AVAILABLE', 'Đẩy tin lên top', 'Có thể đẩy tin lên top danh sách', 'BOOL', 'false'),
('BOOST_COUNT_PER_MONTH', 'Số lần boost/tháng', 'Số lần được boost tin lên top mỗi tháng', 'INT', '0'),

-- Analytics & Insights
('ADVANCED_ANALYTICS', 'Thống kê nâng cao', 'Xem thống kê chi tiết về lượt xem, ứng tuyển, chuyển đổi', 'BOOL', 'false'),
('EXPORT_DATA', 'Xuất dữ liệu', 'Cho phép xuất dữ liệu thống kê ra Excel/PDF', 'BOOL', 'false'),
('CANDIDATE_SEARCH', 'Tìm kiếm ứng viên', 'Chủ động tìm và mời ứng viên phù hợp', 'BOOL', 'false'),

-- Branding
('CUSTOM_BRANDING', 'Tùy chỉnh thương hiệu', 'Tùy chỉnh màu sắc, logo công ty', 'BOOL', 'false'),
('COMPANY_PAGE', 'Trang công ty', 'Trang giới thiệu công ty riêng', 'BOOL', 'false'),

-- Support
('PRIORITY_SUPPORT', 'Hỗ trợ ưu tiên', 'Được hỗ trợ ưu tiên qua hotline/chat', 'BOOL', 'false'),
('DEDICATED_ACCOUNT_MANAGER', 'Quản lý tài khoản riêng', 'Có nhân viên quản lý tài khoản chuyên trách', 'BOOL', 'false'),

-- Job Seeker Features
('AUTO_APPLY', 'Tự động ứng tuyển', 'Tự động ứng tuyển các việc phù hợp với profile', 'BOOL', 'false'),
('PRIORITY_APPLICATION', 'Đơn ứng tuyển ưu tiên', 'Đơn ứng tuyển được hiển thị ưu tiên cho nhà tuyển dụng', 'BOOL', 'false'),
('HIDE_PROFILE_ADS', 'Ẩn quảng cáo', 'Không hiển thị quảng cáo trong ứng dụng', 'BOOL', 'false');

-- ============================================================
-- 2) Notification Templates
-- ============================================================

INSERT INTO notification_templates (template_key, title_template, body_template, type, channels) VALUES
-- Flash Jobs
('FLASH_JOB_NEARBY', 
 'Có việc gấp gần bạn! 🔥', 
 '{{job_title}} tại {{location}} - Lương {{salary}}/{{unit}}. Cần gấp trong {{hours}} giờ!',
 'FLASH_JOB',
 'IN_APP,PUSH'),

('FLASH_JOB_MATCHED_SKILLS',
 'Việc gấp phù hợp với bạn! 💼',
 '{{job_title}} - {{company_name}}. Kỹ năng của bạn phù hợp! Ứng tuyển ngay!',
 'FLASH_JOB',
 'IN_APP,PUSH,EMAIL'),

-- Application Status Updates
('APPLICATION_SUBMITTED',
 'Đã nộp đơn thành công ✅',
 'Đơn ứng tuyển vào {{job_title}} đã được gửi. Nhà tuyển dụng sẽ xem xét trong 24h.',
 'APPLICATION_UPDATE',
 'IN_APP'),

('APPLICATION_ACCEPTED',
 'Chúc mừng! Đơn ứng tuyển được chấp nhận 🎉',
 'Bạn đã được chấp nhận cho vị trí {{job_title}}. Liên hệ: {{employer_phone}}',
 'APPLICATION_UPDATE',
 'IN_APP,PUSH,SMS'),

('APPLICATION_REJECTED',
 'Đơn ứng tuyển chưa phù hợp',
 'Rất tiếc, đơn ứng tuyển {{job_title}} chưa phù hợp lúc này. Đừng nản lòng, còn nhiều việc khác!',
 'APPLICATION_UPDATE',
 'IN_APP'),

-- For Employers
('NEW_APPLICATION_RECEIVED',
 'Có ứng viên mới! 👤',
 '{{seeker_name}} vừa ứng tuyển vào {{job_title}}. Rating: {{rating}}/5 ⭐',
 'APPLICATION_UPDATE',
 'IN_APP,PUSH'),

('APPLICATION_CANCELLED',
 'Ứng viên đã hủy đơn',
 '{{seeker_name}} đã hủy đơn ứng tuyển vào {{job_title}}',
 'APPLICATION_UPDATE',
 'IN_APP'),

-- Job Status
('JOB_POSTED_SUCCESS',
 'Tin tuyển đã được đăng! 📢',
 '{{job_title}} đã được đăng thành công. Bắt đầu nhận ứng tuyển ngay!',
 'SYSTEM',
 'IN_APP'),

('JOB_EXPIRING_SOON',
 'Tin tuyển sắp hết hạn ⏰',
 '{{job_title}} sẽ hết hạn trong {{hours}} giờ. Gia hạn ngay?',
 'SYSTEM',
 'IN_APP,EMAIL'),

('JOB_CLOSED_FULL',
 'Tin tuyển đã đủ người',
 '{{job_title}} đã tuyển đủ {{positions}} người. Tin sẽ tự động đóng.',
 'SYSTEM',
 'IN_APP'),

-- Verification
('IDENTITY_VERIFIED',
 'Xác minh danh tính thành công ✓',
 'CCCD của bạn đã được xác minh. Bạn nhận được huy hiệu "Đã xác minh"!',
 'SYSTEM',
 'IN_APP,EMAIL'),

('IDENTITY_REJECTED',
 'Xác minh danh tính không thành công',
 'Thông tin CCCD chưa hợp lệ. Lý do: {{reason}}. Vui lòng nộp lại.',
 'SYSTEM',
 'IN_APP,EMAIL'),

('EMPLOYER_VERIFIED',
 'Doanh nghiệp đã được xác minh ✓',
 'Chúc mừng! {{business_name}} đã được xác minh. Tin tuyển của bạn sẽ được ưu tiên hiển thị.',
 'SYSTEM',
 'IN_APP,EMAIL'),

-- Reviews
('REVIEW_RECEIVED',
 'Bạn nhận được đánh giá mới ⭐',
 '{{from_user}} đã đánh giá bạn {{rating}}/5 sao: "{{comment}}"',
 'SYSTEM',
 'IN_APP'),

('PLEASE_REVIEW',
 'Đánh giá trải nghiệm làm việc',
 'Bạn đã hoàn thành công việc {{job_title}}. Đánh giá ngay để nhận uy tín!',
 'SYSTEM',
 'IN_APP,PUSH'),

-- Trust Score
('TRUST_SCORE_UPGRADED',
 'Uy tín của bạn tăng lên! 📈',
 'Chúc mừng! Uy tín của bạn đã lên {{trust_level}}. Điểm: {{trust_score}}/100',
 'SYSTEM',
 'IN_APP'),

('TRUST_SCORE_WARNING',
 'Cảnh báo uy tín giảm ⚠️',
 'Uy tín của bạn đã giảm xuống {{trust_level}}. Lý do: {{reason}}',
 'SYSTEM',
 'IN_APP,EMAIL'),

-- Subscription
('SUBSCRIPTION_ACTIVATED',
 'Gói {{plan_name}} đã kích hoạt! 🎁',
 'Chúc mừng! Bạn đã nâng cấp lên gói {{plan_name}}. Hiệu lực đến {{end_date}}',
 'SYSTEM',
 'IN_APP,EMAIL'),

('SUBSCRIPTION_EXPIRING',
 'Gói dịch vụ sắp hết hạn',
 'Gói {{plan_name}} sẽ hết hạn vào {{end_date}}. Gia hạn ngay để không gián đoạn dịch vụ!',
 'SYSTEM',
 'IN_APP,EMAIL,PUSH'),

('SUBSCRIPTION_EXPIRED',
 'Gói dịch vụ đã hết hạn',
 'Gói {{plan_name}} đã hết hạn. Gia hạn ngay để tiếp tục sử dụng các tính năng cao cấp!',
 'SYSTEM',
 'IN_APP,EMAIL'),

-- Reports & Moderation
('REPORT_RECEIVED',
 'Báo cáo của bạn đã được tiếp nhận',
 'Chúng tôi đã nhận báo cáo về {{target_type}}. Sẽ xem xét trong 48h. Mã: {{report_id}}',
 'SYSTEM',
 'IN_APP'),

('REPORT_RESOLVED',
 'Báo cáo đã được xử lý',
 'Báo cáo #{{report_id}} đã được xử lý. Kết quả: {{resolution}}',
 'SYSTEM',
 'IN_APP,EMAIL'),

('ACCOUNT_SUSPENDED',
 'Tài khoản bị tạm khóa',
 'Tài khoản của bạn bị tạm khóa. Lý do: {{reason}}. Liên hệ hỗ trợ: {{support_email}}',
 'SYSTEM',
 'IN_APP,EMAIL,SMS'),

-- General System
('WELCOME_JOB_SEEKER',
 'Chào mừng đến với Việc Nhanh! 👋',
 'Hoàn thiện profile để tìm việc phù hợp. Xác minh CCCD để tăng cơ hội được tuyển!',
 'SYSTEM',
 'IN_APP,EMAIL'),

('WELCOME_EMPLOYER',
 'Chào mừng Nhà tuyển dụng! 🏢',
 'Đăng tin tuyển dụng đầu tiên ngay! Xác minh doanh nghiệp để tăng độ tin cậy.',
 'SYSTEM',
 'IN_APP,EMAIL'),

('SYSTEM_MAINTENANCE',
 'Bảo trì hệ thống',
 'Hệ thống sẽ bảo trì từ {{start_time}} đến {{end_time}}. Vui lòng quay lại sau!',
 'SYSTEM',
 'IN_APP,PUSH,EMAIL');

-- ============================================================
-- 3) Sample Users (một tài khoản cho mỗi role)
-- Password: "Viecnhanhdemo1" -> hash sử dụng BCrypt (work factor 12)
-- QUAN TRỌNG: Project .NET dùng workFactor: 12 (xem PasswordHasher.cs)
-- ============================================================

-- BCrypt hash for "Viecnhanhdemo1" (work factor 12)
-- Tương thích với: ViecNhanh.Infrastructure/Services/PasswordHasher.cs
SET @password_hash = '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4.G5lOJbVyHKx4Gu';

-- 1) ADMIN Account
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES (
    'admin@viecnhanh.vn',
    '0900000001',
    @password_hash,
    'ADMIN',
    'ACTIVE',
    'Admin ViecNhanh',
    1,
    1,
    1,
    NOW()
);

SET @admin_id = LAST_INSERT_ID();

-- Handle cho admin
INSERT INTO user_handles (user_id, handle) VALUES (@admin_id, 'admin');

-- 2) STAFF Account
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES (
    'staff@viecnhanh.vn',
    '0900000002',
    @password_hash,
    'STAFF',
    'ACTIVE',
    'Staff Hỗ Trợ',
    1,
    1,
    1,
    NOW()
);

SET @staff_id = LAST_INSERT_ID();

INSERT INTO user_handles (user_id, handle) VALUES (@staff_id, 'staff_support');

-- 3) EMPLOYER Account
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES (
    'employer@viecnhanh.vn',
    '0900000003',
    @password_hash,
    'EMPLOYER',
    'ACTIVE',
    'Công ty Demo',
    1,
    1,
    1,
    NOW()
);

SET @employer_id = LAST_INSERT_ID();

INSERT INTO user_handles (user_id, handle) VALUES (@employer_id, 'congty_demo');

-- ============================================================
-- SECURITY: Salt cho việc hash các dữ liệu nhạy cảm
-- Trong production, mỗi record nên có salt riêng (unique per record)
-- và salt nên được lưu riêng, không hardcode trong SQL
-- ============================================================
SET @hash_salt = 'viecnhanh_secure_salt_2024';

-- Employer Profile (bắt buộc cho EMPLOYER)
-- Mã số thuế mẫu: 0312345678 - cần hash SHA-256
-- Số đăng ký kinh doanh mẫu: 0312345678-001 - cần hash SHA-256
SET @demo_tax_code = '0312345678';
SET @demo_business_reg = '0312345678-001';

INSERT INTO employer_profiles (
    user_id,
    employer_legal_type,
    business_name,
    business_type,
    business_phone,
    business_email,
    -- Mã số thuế: hash + masked
    tax_code_hash,
    tax_code_masked,
    -- Số đăng ký kinh doanh: hash + masked
    business_reg_no_hash,
    business_reg_no_masked,
    address_text,
    business_location,
    verification_status,
    verified_badge,
    verified_at,
    verified_by
) VALUES (
    @employer_id,
    'COMPANY',
    'Công ty TNHH ViecNhanh Demo',
    'Dịch vụ việc làm',
    '0900000003',
    'employer@viecnhanh.vn',
    -- Hash MST: SHA-256(tax_code + salt)
    SHA2(CONCAT(@demo_tax_code, @hash_salt), 256),
    CONCAT('***', RIGHT(@demo_tax_code, 4)), -- Masked: ***5678
    -- Hash GPKD: SHA-256(business_reg_no + salt)
    SHA2(CONCAT(@demo_business_reg, @hash_salt), 256),
    CONCAT('***', RIGHT(@demo_business_reg, 4)), -- Masked: ***-001
    '123 Nguyễn Huệ, Quận 1, TP.HCM',
    ST_GeomFromText('POINT(106.7004 10.7769)', 4326), -- Quận 1, HCM
    'APPROVED',
    1,
    NOW(),
    @admin_id
);

-- ============================================================
-- Employer Representative (Người đại diện pháp lý)
-- CCCD người đại diện cũng cần hash
-- ============================================================
SET @rep_cccd = '098765432109';

INSERT INTO employer_representatives (
    employer_user_id,
    full_name,
    position_title,
    phone,
    email,
    cccd_hash,
    cccd_masked,
    verification_status,
    verified_at,
    verified_by
) VALUES (
    @employer_id,
    'Trần Văn Đại Diện',
    'Giám đốc',
    '0900000003',
    'employer@viecnhanh.vn',
    SHA2(CONCAT(@rep_cccd, @hash_salt), 256), -- Hash CCCD
    CONCAT('***', RIGHT(@rep_cccd, 4)), -- Masked: ***2109
    'APPROVED',
    NOW(),
    @admin_id
);

-- Trust score cache cho employer
INSERT INTO trust_score_cache (user_id, role, trust_score, trust_level, has_verified_badge, total_reviews, average_rating, completed_jobs)
VALUES (@employer_id, 'EMPLOYER', 85.00, 'EXCELLENT', 1, 5, 4.80, 10);

-- Free subscription cho employer demo
INSERT INTO plans (code, name, description, target_role, billing_period, period_count, price_vnd, is_active) 
VALUES ('EMPLOYER_FREE', 'Gói Miễn Phí', 'Gói cơ bản miễn phí cho nhà tuyển dụng', 'EMPLOYER', 'MONTH', 1, 0.00, 1)
ON DUPLICATE KEY UPDATE is_active = 1;

SET @free_plan_id = (SELECT id FROM plans WHERE code = 'EMPLOYER_FREE' LIMIT 1);

INSERT INTO subscriptions (user_id, plan_id, status, start_at, end_at, auto_renew)
VALUES (@employer_id, @free_plan_id, 'ACTIVE', NOW(), DATE_ADD(NOW(), INTERVAL 1 YEAR), 1);

-- 4) JOB_SEEKER Account
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES (
    'seeker@viecnhanh.vn',
    '0900000004',
    @password_hash,
    'JOB_SEEKER',
    'ACTIVE',
    'Nguyễn Văn Tìm Việc',
    1,
    1,
    1,
    NOW()
);

SET @seeker_id = LAST_INSERT_ID();

INSERT INTO user_handles (user_id, handle) VALUES (@seeker_id, 'nguyen_timviec');

-- Job Seeker Profile (bắt buộc cho JOB_SEEKER)
INSERT INTO job_seeker_profiles (
    user_id,
    bio,
    education_summary,
    preferred_radius_km,
    is_available,
    base_location
) VALUES (
    @seeker_id,
    'Sinh viên năm 3, đang tìm việc làm thêm part-time. Có kinh nghiệm phục vụ và bán hàng.',
    'Đại học Bách Khoa TP.HCM - Công nghệ thông tin',
    10,
    1,
    ST_GeomFromText('POINT(106.6580 10.7727)', 4326) -- Quận 10, HCM
);

-- CCCD đã xác minh cho job seeker
-- CCCD mẫu: 012345678901 - cần hash SHA-256 với salt
SET @seeker_cccd = '012345678901';

INSERT INTO citizen_identities (
    user_id,
    full_name,
    date_of_birth,
    gender,
    nationality,
    cccd_hash,
    cccd_masked,
    place_of_origin,
    place_of_residence,
    issue_date,
    issue_place,
    verification_status,
    verified_at,
    verified_by
) VALUES (
    @seeker_id,
    'Nguyễn Văn Tìm Việc',
    '2002-05-15',
    'NAM',
    'Việt Nam',
    SHA2(CONCAT(@seeker_cccd, @hash_salt), 256), -- CCCD hash với salt
    CONCAT('***', RIGHT(@seeker_cccd, 4)), -- Masked: ***8901
    'Quận 10, TP.HCM',
    'Quận 10, TP.HCM',
    '2020-01-15',
    'Cục CSQLHC về TTXH',
    'APPROVED',
    NOW(),
    @staff_id
);

-- Trust score cache cho seeker
INSERT INTO trust_score_cache (user_id, role, trust_score, trust_level, has_verified_badge, total_reviews, average_rating, completed_jobs)
VALUES (@seeker_id, 'JOB_SEEKER', 75.00, 'GOOD', 1, 3, 4.50, 5);

-- Thêm một số skills cho seeker
INSERT INTO skills (name, category, is_active) VALUES 
('Phục vụ nhà hàng', 'Dịch vụ', 1),
('Bán hàng', 'Kinh doanh', 1),
('Tiếng Anh giao tiếp', 'Ngôn ngữ', 1)
ON DUPLICATE KEY UPDATE is_active = 1;

INSERT INTO job_seeker_skills (user_id, skill_id, level)
SELECT @seeker_id, id, 4 FROM skills WHERE name IN ('Phục vụ nhà hàng', 'Bán hàng')
ON DUPLICATE KEY UPDATE level = 4;

INSERT INTO job_seeker_skills (user_id, skill_id, level)
SELECT @seeker_id, id, 3 FROM skills WHERE name = 'Tiếng Anh giao tiếp'
ON DUPLICATE KEY UPDATE level = 3;

-- Lịch khả dụng cho seeker (Thứ 7, Chủ nhật cả ngày)
INSERT INTO job_seeker_availability (user_id, day_of_week, start_time, end_time, is_active) VALUES
(@seeker_id, 0, '08:00:00', '20:00:00', 1), -- Chủ nhật
(@seeker_id, 6, '08:00:00', '20:00:00', 1); -- Thứ 7

-- ============================================================
-- 4) Sample Job Categories
-- ============================================================

INSERT INTO job_categories (name, is_active) VALUES
('Phục vụ / Nhà hàng', 1),
('Bán hàng / Siêu thị', 1),
('Giao hàng / Shipper', 1),
('Gia sư / Dạy kèm', 1),
('Marketing / Sự kiện', 1),
('Công nghệ / IT', 1),
('Nhân viên văn phòng', 1),
('Khác', 1)
ON DUPLICATE KEY UPDATE is_active = 1;

-- ============================================================
-- 5) Sample Job từ Employer Demo
-- ============================================================

SET @category_phucvu = (SELECT id FROM job_categories WHERE name = 'Phục vụ / Nhà hàng' LIMIT 1);

INSERT INTO jobs (
    employer_id,
    category_id,
    title,
    description,
    positions_available,
    positions_filled,
    job_type,
    salary_min,
    salary_max,
    salary_unit,
    shift_start,
    shift_end,
    is_flash_job,
    status,
    moderation_status,
    address_text,
    location,
    employer_verified
) VALUES (
    @employer_id,
    @category_phucvu,
    'Nhân viên phục vụ quán cà phê cuối tuần',
    'Tuyển nhân viên phục vụ cho quán cà phê tại Quận 1.
- Thời gian: Thứ 7 & Chủ nhật, ca sáng 8h-14h hoặc ca chiều 14h-21h
- Yêu cầu: Nhanh nhẹn, thân thiện, chịu khó
- Ưu tiên sinh viên có kinh nghiệm
- Bao ăn ca, tip theo ngày',
    3,
    0,
    'SHIFT',
    30000.00,
    35000.00,
    'VND',
    DATE_ADD(CURDATE(), INTERVAL 3 DAY) + INTERVAL 8 HOUR,
    DATE_ADD(CURDATE(), INTERVAL 3 DAY) + INTERVAL 14 HOUR,
    0,
    'OPEN',
    'NORMAL',
    '123 Nguyễn Huệ, Quận 1, TP.HCM',
    ST_GeomFromText('POINT(106.7004 10.7769)', 4326),
    1
);

-- ============================================================
-- SUMMARY: Tài khoản đã tạo
-- ============================================================
/*
+-------------+------------------------+------------------+
| Role        | Email                  | Password         |
+-------------+------------------------+------------------+
| ADMIN       | admin@viecnhanh.vn     | Viecnhanhdemo1   |
| STAFF       | staff@viecnhanh.vn     | Viecnhanhdemo1   |
| EMPLOYER    | employer@viecnhanh.vn  | Viecnhanhdemo1   |
| JOB_SEEKER  | seeker@viecnhanh.vn    | Viecnhanhdemo1   |
+-------------+------------------------+------------------+

Tất cả tài khoản đều đã:
- Email verified
- Phone verified  
- Verified badge (cho trust)

EMPLOYER có:
- Employer profile đầy đủ
- Employer representative (người đại diện)
- 1 job demo
- Free subscription active

JOB_SEEKER có:
- Job seeker profile đầy đủ
- CCCD đã xác minh
- Skills: Phục vụ, Bán hàng, Tiếng Anh
- Lịch khả dụng: Thứ 7, Chủ nhật

============================================================
DỮ LIỆU NHẠY CẢM ĐÃ MÃ HÓA (SECURITY)
============================================================
Tất cả dữ liệu nhạy cảm đều được hash SHA-256 với salt:

1. PASSWORD (BCrypt work factor 12):
   - Hash: $2a$12$... (xem PasswordHasher.cs)

2. CCCD (Căn cước công dân):
   - citizen_identities.cccd_hash: SHA2(cccd + salt, 256)
   - citizen_identities.cccd_masked: ***XXXX (4 số cuối)
   - employer_representatives.cccd_hash: SHA2(cccd + salt, 256)
   - employer_representatives.cccd_masked: ***XXXX

3. MÃ SỐ THUẾ (Tax Code):
   - employer_profiles.tax_code_hash: SHA2(mst + salt, 256)
   - employer_profiles.tax_code_masked: ***XXXX

4. SỐ ĐĂNG KÝ KINH DOANH (Business Registration):
   - employer_profiles.business_reg_no_hash: SHA2(gpkd + salt, 256)  
   - employer_profiles.business_reg_no_masked: ***XXXX

⚠️ PRODUCTION NOTES:
- Mỗi record nên có salt riêng (unique salt per record)
- Salt nên lưu trong bảng riêng hoặc config an toàn
- Không hardcode salt trong SQL files
- Sử dụng Hardware Security Module (HSM) cho production
*/

