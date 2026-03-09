/* ============================================================
   VIEC NHANH - UNIFIED SEED DATA SCRIPT
   Merged & Optimized: Plans, Features, Users, Profiles, Jobs
   ============================================================ */

USE db_ac62a6_vcnhanh;

-- ============================================================
-- Slidebar/Banner seed data
-- ============================================================
INSERT INTO slidebars (title, image_url, link_url, display_order, is_active, start_time, end_time, created_at, updated_at) VALUES
('Banner Tuyển Dụng 1', 'https://picsum.photos/1200/400?random=1', 'https://viecnhanh.vn', 1, 1, NULL, NULL, NOW(), NOW()),
('Poster Sự Kiện Đặc Biệt', 'https://picsum.photos/1200/400?random=2', 'https://viecnhanh.vn/special', 2, 1, NULL, NULL, NOW(), NOW());
-- ============================================================
-- 1) Feature Definitions & Plans (Foundation for Billing)
-- ============================================================

-- 1.1 Feature Definitions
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
('HIDE_PROFILE_ADS', 'Ẩn quảng cáo', 'Không hiển thị quảng cáo trong ứng dụng', 'BOOL', 'false')
ON DUPLICATE KEY UPDATE feature_name = VALUES(feature_name);

-- 1.2 Plans (Free, Pro, Premium)
INSERT INTO plans (code, name, description, target_role, billing_period, period_count, price_vnd, is_active) 
VALUES 
('EMPLOYER_FREE', 'Gói Miễn Phí', 'Gói cơ bản cho nhà tuyển dụng mới', 'EMPLOYER', 'MONTH', 1, 0.00, 1),
('EMPLOYER_PRO', 'Gói Chuyên Nghiệp', 'Dành cho doanh nghiệp tuyển dụng thường xuyên. Tăng hiển thị tin đăng.', 'EMPLOYER', 'MONTH', 1, 499000.00, 1),
('EMPLOYER_PREMIUM', 'Gói Cao Cấp', 'Giải pháp tuyển dụng toàn diện. Tối đa thương hiệu và tiếp cận ứng viên.', 'EMPLOYER', 'MONTH', 1, 1990000.00, 1)
ON DUPLICATE KEY UPDATE price_vnd = VALUES(price_vnd), is_active = 1;

-- 1.3 Plan Features (Linking Plans to Definitions)

-- Safe update off for DELETE
SET SQL_SAFE_UPDATES = 0;
DELETE FROM plan_features WHERE plan_id IN (SELECT id FROM plans WHERE code IN ('EMPLOYER_FREE', 'EMPLOYER_PRO', 'EMPLOYER_PREMIUM'));
SET SQL_SAFE_UPDATES = 1;

-- A) Configure EMPLOYER_FREE
INSERT INTO plan_features (plan_id, feature_key, value_type, value_int, value_bool, value_str)
SELECT id, 'POST_JOBS_PER_MONTH', 'INT', 5, NULL, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'MAX_ACTIVE_JOBS', 'INT', 3, NULL, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'FLASH_JOBS_PER_MONTH', 'INT', 0, NULL, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'FLASH_JOB_DURATION_HOURS', 'INT', 12, NULL, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'PRIORITY_LISTING', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'FEATURED_BADGE', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'BOOST_AVAILABLE', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'ADVANCED_ANALYTICS', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'CANDIDATE_SEARCH', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE' UNION ALL
SELECT id, 'CUSTOM_BRANDING', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_FREE';

-- B) Configure EMPLOYER_PRO
INSERT INTO plan_features (plan_id, feature_key, value_type, value_int, value_bool, value_str)
SELECT id, 'POST_JOBS_PER_MONTH', 'INT', 20, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'MAX_ACTIVE_JOBS', 'INT', 10, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'FLASH_JOBS_PER_MONTH', 'INT', 3, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'FLASH_JOB_DURATION_HOURS', 'INT', 24, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'PRIORITY_LISTING', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'FEATURED_BADGE', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'BOOST_AVAILABLE', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'BOOST_COUNT_PER_MONTH', 'INT', 5, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'ADVANCED_ANALYTICS', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'CANDIDATE_SEARCH', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_PRO' UNION ALL
SELECT id, 'CUSTOM_BRANDING', 'BOOL', NULL, 0, NULL FROM plans WHERE code = 'EMPLOYER_PRO';

-- C) Configure EMPLOYER_PREMIUM
INSERT INTO plan_features (plan_id, feature_key, value_type, value_int, value_bool, value_str)
SELECT id, 'POST_JOBS_PER_MONTH', 'INT', 100, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'MAX_ACTIVE_JOBS', 'INT', 50, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'FLASH_JOBS_PER_MONTH', 'INT', 10, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'FLASH_JOB_DURATION_HOURS', 'INT', 48, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'PRIORITY_LISTING', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'FEATURED_BADGE', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'BOOST_AVAILABLE', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'BOOST_COUNT_PER_MONTH', 'INT', 20, NULL, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'ADVANCED_ANALYTICS', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'CANDIDATE_SEARCH', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'CUSTOM_BRANDING', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM' UNION ALL
SELECT id, 'PRIORITY_SUPPORT', 'BOOL', NULL, 1, NULL FROM plans WHERE code = 'EMPLOYER_PREMIUM';

-- ============================================================
-- 2) Notification Templates
-- ============================================================

INSERT INTO notification_templates (template_key, title_template, body_template, type, channels) VALUES
-- Flash Jobs
('FLASH_JOB_NEARBY', 'Có việc gấp gần bạn! 🔥', '{{job_title}} tại {{location}} - Lương {{salary}}/{{unit}}. Cần gấp trong {{hours}} giờ!', 'FLASH_JOB', 'IN_APP,PUSH'),
('FLASH_JOB_MATCHED_SKILLS', 'Việc gấp phù hợp với bạn! 💼', '{{job_title}} - {{company_name}}. Kỹ năng của bạn phù hợp! Ứng tuyển ngay!', 'FLASH_JOB', 'IN_APP,PUSH,EMAIL'),
-- Application Status Updates
('APPLICATION_SUBMITTED', 'Đã nộp đơn thành công ✅', 'Đơn ứng tuyển vào {{job_title}} đã được gửi. Nhà tuyển dụng sẽ xem xét trong 24h.', 'APPLICATION_UPDATE', 'IN_APP'),
('APPLICATION_ACCEPTED', 'Chúc mừng! Đơn ứng tuyển được chấp nhận 🎉', 'Bạn đã được chấp nhận cho vị trí {{job_title}}. Liên hệ: {{employer_phone}}', 'APPLICATION_UPDATE', 'IN_APP,PUSH,SMS'),
('APPLICATION_REJECTED', 'Đơn ứng tuyển chưa phù hợp', 'Rất tiếc, đơn ứng tuyển {{job_title}} chưa phù hợp lúc này. Đừng nản lòng, còn nhiều việc khác!', 'APPLICATION_UPDATE', 'IN_APP'),
-- For Employers
('NEW_APPLICATION_RECEIVED', 'Có ứng viên mới! 👤', '{{seeker_name}} vừa ứng tuyển vào {{job_title}}. Rating: {{rating}}/5 ⭐', 'APPLICATION_UPDATE', 'IN_APP,PUSH'),
('APPLICATION_CANCELLED', 'Ứng viên đã hủy đơn', '{{seeker_name}} đã hủy đơn ứng tuyển vào {{job_title}}', 'APPLICATION_UPDATE', 'IN_APP'),
-- Job Status
('JOB_POSTED_SUCCESS', 'Tin tuyển đã được đăng! 📢', '{{job_title}} đã được đăng thành công. Bắt đầu nhận ứng tuyển ngay!', 'SYSTEM', 'IN_APP'),
('JOB_EXPIRING_SOON', 'Tin tuyển sắp hết hạn ⏰', '{{job_title}} sẽ hết hạn trong {{hours}} giờ. Gia hạn ngay?', 'SYSTEM', 'IN_APP,EMAIL'),
('JOB_CLOSED_FULL', 'Tin tuyển đã đủ người', '{{job_title}} đã tuyển đủ {{positions}} người. Tin sẽ tự động đóng.', 'SYSTEM', 'IN_APP'),
-- Verification
('IDENTITY_VERIFIED', 'Xác minh danh tính thành công ✓', 'CCCD của bạn đã được xác minh. Bạn nhận được huy hiệu "Đã xác minh"!', 'SYSTEM', 'IN_APP,EMAIL'),
('IDENTITY_REJECTED', 'Xác minh danh tính không thành công', 'Thông tin CCCD chưa hợp lệ. Lý do: {{reason}}. Vui lòng nộp lại.', 'SYSTEM', 'IN_APP,EMAIL'),
('EMPLOYER_VERIFIED', 'Doanh nghiệp đã được xác minh ✓', 'Chúc mừng! {{business_name}} đã được xác minh. Tin tuyển của bạn sẽ được ưu tiên hiển thị.', 'SYSTEM', 'IN_APP,EMAIL'),
-- Reviews
('REVIEW_RECEIVED', 'Bạn nhận được đánh giá mới ⭐', '{{from_user}} đã đánh giá bạn {{rating}}/5 sao: "{{comment}}"', 'SYSTEM', 'IN_APP'),
('PLEASE_REVIEW', 'Đánh giá trải nghiệm làm việc', 'Bạn đã hoàn thành công việc {{job_title}}. Đánh giá ngay để nhận uy tín!', 'SYSTEM', 'IN_APP,PUSH'),
-- Trust Score
('TRUST_SCORE_UPGRADED', 'Uy tín của bạn tăng lên! 📈', 'Chúc mừng! Uy tín của bạn đã lên {{trust_level}}. Điểm: {{trust_score}}/100', 'SYSTEM', 'IN_APP'),
('TRUST_SCORE_WARNING', 'Cảnh báo uy tín giảm ⚠️', 'Uy tín của bạn đã giảm xuống {{trust_level}}. Lý do: {{reason}}', 'SYSTEM', 'IN_APP,EMAIL'),
-- Subscription
('SUBSCRIPTION_ACTIVATED', 'Gói {{plan_name}} đã kích hoạt! 🎁', 'Chúc mừng! Bạn đã nâng cấp lên gói {{plan_name}}. Hiệu lực đến {{end_date}}', 'SYSTEM', 'IN_APP,EMAIL'),
('SUBSCRIPTION_EXPIRING', 'Gói dịch vụ sắp hết hạn', 'Gói {{plan_name}} sẽ hết hạn vào {{end_date}}. Gia hạn ngay để không gián đoạn dịch vụ!', 'SYSTEM', 'IN_APP,EMAIL,PUSH'),
('SUBSCRIPTION_EXPIRING_NOW', 'Gói dịch vụ đã hết hạn', 'Gói {{plan_name}} đã hết hạn. Gia hạn ngay để tiếp tục sử dụng các tính năng cao cấp!', 'SYSTEM', 'IN_APP,EMAIL'),
-- Reports & Moderation
('REPORT_RECEIVED', 'Báo cáo của bạn đã được tiếp nhận', 'Chúng tôi đã nhận báo cáo về {{target_type}}. Sẽ xem xét trong 48h. Mã: {{report_id}}', 'SYSTEM', 'IN_APP'),
('REPORT_RESOLVED', 'Báo cáo đã được xử lý', 'Báo cáo #{{report_id}} đã được xử lý. Kết quả: {{resolution}}', 'SYSTEM', 'IN_APP,EMAIL'),
('ACCOUNT_SUSPENDED', 'Tài khoản bị tạm khóa', 'Tài khoản của bạn bị tạm khóa. Lý do: {{reason}}. Liên hệ hỗ trợ: {{support_email}}', 'SYSTEM', 'IN_APP,EMAIL,SMS'),
-- General System
('WELCOME_JOB_SEEKER', 'Chào mừng đến với Việc Nhanh! 👋', 'Hoàn thiện profile để tìm việc phù hợp. Xác minh CCCD để tăng cơ hội được tuyển!', 'SYSTEM', 'IN_APP,EMAIL'),
('WELCOME_EMPLOYER', 'Chào mừng Nhà tuyển dụng! 🏢', 'Đăng tin tuyển dụng đầu tiên ngay! Xác minh doanh nghiệp để tăng độ tin cậy.', 'SYSTEM', 'IN_APP,EMAIL'),
('SYSTEM_MAINTENANCE', 'Bảo trì hệ thống', 'Hệ thống sẽ bảo trì từ {{start_time}} đến {{end_time}}. Vui lòng quay lại sau!', 'SYSTEM', 'IN_APP,PUSH,EMAIL')
ON DUPLICATE KEY UPDATE body_template = VALUES(body_template);

-- ============================================================
-- 3) Sample Users & Profiles
-- Password: "Viecnhanhdemo1" -> hash using BCrypt (work factor 12)
-- ============================================================

SET @password_hash = '$2a$12$4ZZ/X0uXggtnwCDSxGbV5eTO1L6dZUG7wAHcNq7a2RlV3rXJUcQBm';
SET @hash_salt = 'viecnhanh_secure_salt_2024';

-- 3.1 ADMIN
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES ('admin@viecnhanh.vn', '0900000001', @password_hash, 'ADMIN', 'ACTIVE', 'Admin ViecNhanh', 1, 1, 1, NOW());
SET @admin_id = LAST_INSERT_ID();
INSERT INTO user_handles (user_id, handle) VALUES (@admin_id, 'admin');

-- 3.2 STAFF
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES ('staff@viecnhanh.vn', '0900000002', @password_hash, 'STAFF', 'ACTIVE', 'Staff Hỗ Trợ', 1, 1, 1, NOW());
SET @staff_id = LAST_INSERT_ID();
INSERT INTO user_handles (user_id, handle) VALUES (@staff_id, 'staff_support');

-- 3.3 EMPLOYER
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES ('employer@viecnhanh.vn', '0900000003', @password_hash, 'EMPLOYER', 'ACTIVE', 'Công ty Demo', 1, 1, 1, NOW());
SET @employer_id = LAST_INSERT_ID();
INSERT INTO user_handles (user_id, handle) VALUES (@employer_id, 'congty_demo');

-- Employer Profile
SET @demo_tax_code = '0312345678';
SET @demo_business_reg = '0312345678-001';

INSERT INTO employer_profiles (
    user_id, employer_legal_type, business_name, business_type, business_phone, business_email,
    tax_code_hash, tax_code_masked,
    business_reg_no_hash, business_reg_no_masked,
    address_text, business_location,
    verification_status, verified_badge, verified_at, verified_by
) VALUES (
    @employer_id, 'COMPANY', 'Công ty TNHH ViecNhanh Demo', 'Dịch vụ việc làm', '0900000003', 'employer@viecnhanh.vn',
    SHA2(CONCAT(@demo_tax_code, @hash_salt), 256), CONCAT('***', RIGHT(@demo_tax_code, 4)),
    SHA2(CONCAT(@demo_business_reg, @hash_salt), 256), CONCAT('***', RIGHT(@demo_business_reg, 4)),
    '123 Nguyễn Huệ, Quận 1, TP.HCM', ST_GeomFromText('POINT(10.7769 106.7004)', 4326),
    'APPROVED', 1, NOW(), @admin_id
);

-- Employer Representative
SET @rep_cccd = '098765432109';
INSERT INTO employer_representatives (
    employer_user_id, full_name, position_title, phone, email,
    cccd_hash, cccd_masked, verification_status, verified_at, verified_by
) VALUES (
    @employer_id, 'Trần Văn Đại Diện', 'Giám đốc', '0900000003', 'employer@viecnhanh.vn',
    SHA2(CONCAT(@rep_cccd, @hash_salt), 256), CONCAT('***', RIGHT(@rep_cccd, 4)),
    'APPROVED', NOW(), @admin_id
);

-- Trust score for Employer
INSERT INTO trust_score_cache (user_id, role, trust_score, trust_level, has_verified_badge, total_reviews, average_rating, completed_jobs)
VALUES (@employer_id, 'EMPLOYER', 85.00, 'EXCELLENT', 1, 5, 4.80, 10);

-- 3.4 JOB SEEKER
INSERT INTO users (email, phone, password_hash, role, status, display_name, email_verified, phone_verified, verified_badge, verified_at)
VALUES ('seeker@viecnhanh.vn', '0900000004', @password_hash, 'JOB_SEEKER', 'ACTIVE', 'Nguyễn Văn Tìm Việc', 1, 1, 1, NOW());
SET @seeker_id = LAST_INSERT_ID();
INSERT INTO user_handles (user_id, handle) VALUES (@seeker_id, 'nguyen_timviec');

-- Job Seeker Profile
INSERT INTO job_seeker_profiles (user_id, bio, education_summary, preferred_radius_km, is_available, base_location)
VALUES (@seeker_id, 'Sinh viên năm 3, đang tìm việc làm thêm part-time. Có kinh nghiệm phục vụ và bán hàng.', 'Đại học Bách Khoa TP.HCM - Công nghệ thông tin', 10, 1, ST_GeomFromText('POINT(10.7727 106.6580)', 4326));

-- CCCD for Seeker
SET @seeker_cccd = '012345678901';
INSERT INTO citizen_identities (
    user_id, full_name, date_of_birth, gender, nationality,
    cccd_hash, cccd_masked, place_of_origin, place_of_residence,
    issue_date, issue_place, verification_status, verified_at, verified_by
) VALUES (
    @seeker_id, 'Nguyễn Văn Tìm Việc', '2002-05-15', 'NAM', 'Việt Nam',
    SHA2(CONCAT(@seeker_cccd, @hash_salt), 256), CONCAT('***', RIGHT(@seeker_cccd, 4)),
    'Quận 10, TP.HCM', 'Quận 10, TP.HCM',
    '2020-01-15', 'Cục CSQLHC về TTXH', 'APPROVED', NOW(), @staff_id
);

-- Trust score for Seeker
INSERT INTO trust_score_cache (user_id, role, trust_score, trust_level, has_verified_badge, total_reviews, average_rating, completed_jobs)
VALUES (@seeker_id, 'JOB_SEEKER', 75.00, 'GOOD', 1, 3, 4.50, 5);

-- Seeker Skills & Availability
INSERT INTO skills (name, category, is_active) VALUES ('Phục vụ nhà hàng', 'Dịch vụ', 1), ('Bán hàng', 'Kinh doanh', 1), ('Tiếng Anh giao tiếp', 'Ngôn ngữ', 1);
INSERT INTO job_seeker_skills (user_id, skill_id, level) SELECT @seeker_id, id, 4 FROM skills WHERE name IN ('Phục vụ nhà hàng', 'Bán hàng');
INSERT INTO job_seeker_skills (user_id, skill_id, level) SELECT @seeker_id, id, 3 FROM skills WHERE name = 'Tiếng Anh giao tiếp';
INSERT INTO job_seeker_availability (user_id, day_of_week, start_time, end_time, is_active) VALUES (@seeker_id, 0, '08:00:00', '20:00:00', 1), (@seeker_id, 6, '08:00:00', '20:00:00', 1);

-- ============================================================
-- 4) Subscriptions & Usages (Sample Data)
-- ============================================================

-- Assign Free Plan to Employer
-- Using Subquery to safely get the Plan ID
INSERT INTO subscriptions (user_id, plan_id, status, start_at, end_at, auto_renew)
SELECT @employer_id, id, 'ACTIVE', NOW(), DATE_ADD(NOW(), INTERVAL 1 YEAR), 1
FROM plans WHERE code = 'EMPLOYER_FREE';

SET @subscription_id = LAST_INSERT_ID();

-- Seed Usage Data (e.g., they posted 1 job already)
INSERT INTO subscription_usages (subscription_id, period_start, period_end, usage_key, used_count)
VALUES (@subscription_id, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'POST_JOBS_PER_MONTH', 1);

-- ============================================================
-- 5) Job Categories & Sample Job
-- ============================================================

INSERT INTO job_categories (name, is_active) VALUES ('Phục vụ / Nhà hàng', 1), ('Bán hàng / Siêu thị', 1), ('Giao hàng / Shipper', 1), ('Gia sư / Dạy kèm', 1), ('Marketing / Sự kiện', 1), ('Công nghệ / IT', 1), ('Nhân viên văn phòng', 1), ('Khác', 1);
SET @category_phucvu = (SELECT id FROM job_categories WHERE name = 'Phục vụ / Nhà hàng' LIMIT 1);

INSERT INTO jobs (
    employer_id, category_id, title, description, positions_available, positions_filled,
    job_type, salary_min, salary_max, salary_unit, shift_start, shift_end, is_flash_job,
    status, moderation_status, address_text, location, employer_verified
) VALUES (
    @employer_id, @category_phucvu, 'Nhân viên phục vụ quán cà phê cuối tuần',
    'Tuyển nhân viên phục vụ cho quán cà phê tại Quận 1.\n- Thời gian: Thứ 7 & Chủ nhật, ca sáng 8h-14h hoặc ca chiều 14h-21h\n- Yêu cầu: Nhanh nhẹn, thân thiện, chịu khó\n- Ưu tiên sinh viên có kinh nghiệm\n- Bao ăn ca, tip theo ngày',
    3, 0, 'SHIFT', 30000.00, 35000.00, 'VND',
    DATE_ADD(CURDATE(), INTERVAL 3 DAY) + INTERVAL 8 HOUR, DATE_ADD(CURDATE(), INTERVAL 3 DAY) + INTERVAL 14 HOUR,
    0, 'OPEN', 'NORMAL', '123 Nguyễn Huệ, Quận 1, TP.HCM', ST_GeomFromText('POINT(10.7769 106.7004)', 4326), 1
);