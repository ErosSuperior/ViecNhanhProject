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
-- 3) Sample Trust Score Cache (optional)
-- ============================================================

-- Sẽ được tạo tự động khi user đăng ký
-- Hoặc có thể chạy script migration để populate cho users hiện có:

/*
INSERT INTO trust_score_cache (user_id, role, trust_score, trust_level, has_verified_badge)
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
  AND NOT EXISTS (SELECT 1 FROM trust_score_cache WHERE user_id = u.id);
*/

