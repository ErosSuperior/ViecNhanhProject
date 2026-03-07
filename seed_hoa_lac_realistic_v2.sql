/* ============================================================
   VIEC NHANH - REALISTIC SEED V2 (HÒA LẠC, HÀ NỘI)
   Target: exedatabase_no_triggers.sql (MySQL 8.0+)

   Dataset mục tiêu:
   - 80 users tổng:
     1 ADMIN + 1 STAFF + 15 EMPLOYER + 63 JOB_SEEKER
   - Địa điểm tập trung khu vực Hòa Lạc (Thạch Thất / Quốc Oai, Hà Nội)
   - Có đủ dữ liệu vận hành: hồ sơ, xác minh, jobs, ứng tuyển,
     đánh giá, thông báo, gói dịch vụ, thanh toán, bảo mật, báo cáo.

   Lưu ý:
   - Script dùng ON DUPLICATE KEY / INSERT IGNORE để chạy lại an toàn.
   - Mật khẩu demo cho toàn bộ account: Viecnhanhdemo1
   ============================================================ */

USE db_ac62a6_vcnhanh;

SET time_zone = '+07:00';
SET @seed_now = NOW();
SET @hash_salt = 'viecnhanh_secure_salt_2026';
SET @password_hash = '$2a$12$4ZZ/X0uXggtnwCDSxGbV5eTO1L6dZUG7wAHcNq7a2RlV3rXJUcQBm';

/* ============================================================
   0) Reference data
   ============================================================ */

INSERT INTO job_categories (name, is_active) VALUES
('Phục vụ / Nhà hàng', 1),
('Bán hàng / Siêu thị', 1),
('Giao hàng / Shipper', 1),
('Pha chế / Barista', 1),
('Bảo vệ', 1),
('Lao động phổ thông', 1),
('Kỹ thuật / Bảo trì', 1),
('Văn phòng / Hành chính', 1),
('Kho vận', 1),
('Sự kiện / PG-PB', 1),
('IT / Hỗ trợ kỹ thuật', 1),
('Gia sư / Trợ giảng', 1),
('Chăm sóc khách hàng', 1),
('Khác', 1)
ON DUPLICATE KEY UPDATE is_active = VALUES(is_active);

INSERT INTO skills (name, category, is_active) VALUES
('Phục vụ bàn', 'Dịch vụ', 1),
('Pha chế cơ bản', 'Dịch vụ', 1),
('Bán hàng', 'Kinh doanh', 1),
('Tư vấn khách hàng', 'CSKH', 1),
('Giao hàng', 'Vận chuyển', 1),
('Sắp xếp kho', 'Kho vận', 1),
('Thu ngân', 'Bán lẻ', 1),
('Excel cơ bản', 'Văn phòng', 1),
('Tin học văn phòng', 'Văn phòng', 1),
('Tiếng Anh giao tiếp', 'Ngôn ngữ', 1),
('Kỹ thuật điện nhẹ', 'Kỹ thuật', 1),
('Sửa chữa thiết bị', 'Kỹ thuật', 1),
('Lái xe máy', 'Vận chuyển', 1),
('Giao tiếp', 'Kỹ năng mềm', 1),
('Làm việc nhóm', 'Kỹ năng mềm', 1),
('Gia sư Toán', 'Giáo dục', 1),
('Gia sư Tiếng Anh', 'Giáo dục', 1),
('Hỗ trợ IT cơ bản', 'IT', 1),
('Nhập liệu', 'Văn phòng', 1),
('Quản lý fanpage', 'Marketing', 1)
ON DUPLICATE KEY UPDATE category = VALUES(category), is_active = VALUES(is_active);

INSERT INTO notification_templates (template_key, title_template, body_template, type, channels, is_active) VALUES
('WELCOME_JOB_SEEKER', 'Chào mừng đến Việc Nhanh!', 'Hoàn thiện hồ sơ để nhận việc quanh Hòa Lạc nhanh hơn.', 'SYSTEM', 'IN_APP,PUSH', 1),
('WELCOME_EMPLOYER', 'Chào mừng nhà tuyển dụng!', 'Đăng tin đầu tiên để tiếp cận ứng viên khu Hòa Lạc.', 'SYSTEM', 'IN_APP,PUSH,EMAIL', 1),
('APPLICATION_ACCEPTED', 'Đơn ứng tuyển đã được chấp nhận', 'Bạn đã được nhận cho vị trí {{job_title}}.', 'APPLICATION_UPDATE', 'IN_APP,PUSH', 1),
('APPLICATION_REJECTED', 'Đơn ứng tuyển chưa phù hợp', 'Tin {{job_title}} hiện đã đủ người hoặc chưa phù hợp.', 'APPLICATION_UPDATE', 'IN_APP', 1),
('JOB_EXPIRING_SOON', 'Tin tuyển sắp hết hạn', 'Tin {{job_title}} sẽ hết hạn trong 24 giờ.', 'SYSTEM', 'IN_APP,EMAIL', 1),
('SUBSCRIPTION_ACTIVATED', 'Gói dịch vụ đã kích hoạt', 'Gói {{plan_name}} đã kích hoạt thành công.', 'SYSTEM', 'IN_APP,EMAIL', 1)
ON DUPLICATE KEY UPDATE body_template = VALUES(body_template), is_active = VALUES(is_active);

INSERT INTO feature_definitions (feature_key, feature_name, description, value_type, default_value, is_active) VALUES
('POST_JOBS_PER_MONTH', 'Số tin đăng mỗi tháng', 'Giới hạn số lượng tin tuyển dụng/tháng', 'INT', '5', 1),
('MAX_ACTIVE_JOBS', 'Số tin đang mở tối đa', 'Số lượng tin mở đồng thời', 'INT', '3', 1),
('FLASH_JOBS_PER_MONTH', 'Số tin gấp mỗi tháng', 'Giới hạn số tin flash job', 'INT', '0', 1),
('PRIORITY_LISTING', 'Ưu tiên hiển thị', 'Tin ưu tiên trên danh sách', 'BOOL', 'false', 1),
('CANDIDATE_SEARCH', 'Tìm kiếm ứng viên', 'Nút tìm kiếm chủ động ứng viên', 'BOOL', 'false', 1)
ON DUPLICATE KEY UPDATE feature_name = VALUES(feature_name), is_active = VALUES(is_active);

INSERT INTO plans (code, name, description, target_role, billing_period, period_count, price_vnd, is_active) VALUES
('EMPLOYER_FREE', 'Gói Miễn Phí', 'Phù hợp cửa hàng nhỏ mới đăng tin', 'EMPLOYER', 'MONTH', 1, 0, 1),
('EMPLOYER_PRO', 'Gói Pro', 'Tăng số lượng tin và độ ưu tiên', 'EMPLOYER', 'MONTH', 1, 399000, 1),
('EMPLOYER_PREMIUM', 'Gói Premium', 'Đầy đủ tính năng cho tuyển dụng liên tục', 'EMPLOYER', 'MONTH', 1, 1299000, 1)
ON DUPLICATE KEY UPDATE price_vnd = VALUES(price_vnd), is_active = VALUES(is_active);

DELETE pf FROM plan_features pf
JOIN plans p ON p.id = pf.plan_id
WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM');

INSERT INTO plan_features (plan_id, feature_key, value_type, value_bool, value_int)
SELECT p.id, 'POST_JOBS_PER_MONTH', 'INT', NULL,
       CASE p.code WHEN 'EMPLOYER_FREE' THEN 5 WHEN 'EMPLOYER_PRO' THEN 30 ELSE 120 END
FROM plans p WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM')
UNION ALL
SELECT p.id, 'MAX_ACTIVE_JOBS', 'INT', NULL,
       CASE p.code WHEN 'EMPLOYER_FREE' THEN 3 WHEN 'EMPLOYER_PRO' THEN 15 ELSE 60 END
FROM plans p WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM')
UNION ALL
SELECT p.id, 'FLASH_JOBS_PER_MONTH', 'INT', NULL,
       CASE p.code WHEN 'EMPLOYER_FREE' THEN 0 WHEN 'EMPLOYER_PRO' THEN 5 ELSE 20 END
FROM plans p WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM')
UNION ALL
SELECT p.id, 'PRIORITY_LISTING', 'BOOL',
       CASE WHEN p.code='EMPLOYER_FREE' THEN 0 ELSE 1 END,
       NULL
FROM plans p WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM')
UNION ALL
SELECT p.id, 'CANDIDATE_SEARCH', 'BOOL',
       CASE WHEN p.code='EMPLOYER_PREMIUM' THEN 1 ELSE 0 END,
       NULL
FROM plans p WHERE p.code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM');

/* ============================================================
   1) Users: ADMIN + STAFF + EMPLOYERS + JOB SEEKERS
   ============================================================ */

INSERT INTO users (
  email, phone, password_hash, role, status, display_name,
  email_verified, phone_verified, verified_badge, verified_at,
  created_at, updated_at
) VALUES
('admin@viecnhanh.vn', '0900000001', @password_hash, 'ADMIN', 'ACTIVE', 'Admin Việc Nhanh', 1, 1, 1, @seed_now, DATE_SUB(@seed_now, INTERVAL 400 DAY), @seed_now),
('staff@viecnhanh.vn', '0900000002', @password_hash, 'STAFF', 'ACTIVE', 'CSKH Việc Nhanh', 1, 1, 1, @seed_now, DATE_SUB(@seed_now, INTERVAL 300 DAY), @seed_now)
ON DUPLICATE KEY UPDATE updated_at = VALUES(updated_at), status='ACTIVE';

INSERT INTO user_handles (user_id, handle)
SELECT id,
       CASE
         WHEN email='admin@viecnhanh.vn' THEN 'admin'
         WHEN email='staff@viecnhanh.vn' THEN 'staff_support'
         ELSE REPLACE(SUBSTRING_INDEX(email,'@',1),'.','_')
       END
FROM users
WHERE email IN ('admin@viecnhanh.vn', 'staff@viecnhanh.vn')
ON DUPLICATE KEY UPDATE handle = VALUES(handle);

SET @admin_id = (SELECT id FROM users WHERE email='admin@viecnhanh.vn' LIMIT 1);
SET @staff_id = (SELECT id FROM users WHERE email='staff@viecnhanh.vn' LIMIT 1);

-- 15 employers
INSERT INTO users (
  email, phone, password_hash, role, status, display_name,
  email_verified, phone_verified, verified_badge, verified_at,
  created_at, updated_at
)
WITH RECURSIVE seq(n) AS (
  SELECT 1 UNION ALL SELECT n+1 FROM seq WHERE n < 15
)
SELECT
  CONCAT('emp', LPAD(n,2,'0'), '@hoalac.vn'),
  CONCAT('0888', LPAD(700000+n,6,'0')),
  @password_hash,
  'EMPLOYER',
  'ACTIVE',
  ELT(1+MOD(n-1,15),
    'Cà phê Mộc Hòa Lạc','Bún Chả Khu CNC','Mini Mart Tân Xã','Nhà hàng Sinh viên 86','Tiệm bánh Bình Yên',
    'Tiện lợi 24h Quốc Oai','Anh Ngữ HLA','HL Logistics Hub','Xưởng In Thạch Thất','KTX Service Care',
    'Cây Xanh Công Nghệ','An Ninh Hòa Lạc','Studio Media HLA','Điện Nước Tân Xã','Căng Tin Campus'
  ),
  1,
  1,
  CASE WHEN MOD(n,5)=0 THEN 0 ELSE 1 END,
  CASE WHEN MOD(n,5)=0 THEN NULL ELSE DATE_SUB(@seed_now, INTERVAL (8+MOD(n,20)) DAY) END,
  DATE_SUB(@seed_now, INTERVAL (120+MOD(n,45)) DAY),
  @seed_now
FROM seq
ON DUPLICATE KEY UPDATE updated_at = VALUES(updated_at), status='ACTIVE';

INSERT INTO user_handles (user_id, handle)
SELECT u.id, CONCAT('employer_hl_', LPAD(ROW_NUMBER() OVER (ORDER BY u.id),2,'0'))
FROM users u
WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
ON DUPLICATE KEY UPDATE handle = VALUES(handle);

-- 63 job seekers
INSERT INTO users (
  email, phone, password_hash, role, status, display_name,
  email_verified, phone_verified, verified_badge, verified_at,
  created_at, updated_at
)
WITH RECURSIVE seq(n) AS (
  SELECT 1 UNION ALL SELECT n+1 FROM seq WHERE n < 63
)
SELECT
  CONCAT('user', LPAD(n,3,'0'), '@hoalac.vn'),
  CONCAT('097', LPAD(5000000+n,7,'0')),
  @password_hash,
  'JOB_SEEKER',
  'ACTIVE',
  CONCAT(
    ELT(1+MOD(n-1,12),'Nguyễn','Trần','Lê','Phạm','Hoàng','Vũ','Đặng','Bùi','Đỗ','Dương','Ngô','Đào'), ' ',
    ELT(1+MOD(n-1,12),'Minh','Anh','Tuấn','Hà','Trang','Duy','Linh','Hương','Nam','My','Kiên','Chi'), ' ',
    ELT(1+MOD(n-1,12),'Sơn','Ngọc','Hùng','Mai','Long','Thảo','Quân','Vy','Khoa','Yến','Phúc','Nhi')
  ),
  CASE WHEN MOD(n,7)=0 THEN 0 ELSE 1 END,
  CASE WHEN MOD(n,8)=0 THEN 0 ELSE 1 END,
  CASE WHEN MOD(n,4)=0 THEN 1 ELSE 0 END,
  CASE WHEN MOD(n,4)=0 THEN DATE_SUB(@seed_now, INTERVAL (2+MOD(n,25)) DAY) ELSE NULL END,
  DATE_SUB(@seed_now, INTERVAL (150+MOD(n,70)) DAY),
  @seed_now
FROM seq
ON DUPLICATE KEY UPDATE updated_at = VALUES(updated_at), status='ACTIVE';

INSERT INTO user_handles (user_id, handle)
SELECT u.id, CONCAT('hl_user_', LPAD(ROW_NUMBER() OVER (ORDER BY u.id),3,'0'))
FROM users u
WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
ON DUPLICATE KEY UPDATE handle = VALUES(handle);

/* ============================================================
   2) Employer profile & verification docs
   ============================================================ */

WITH emp AS (
  SELECT u.id,
         u.display_name,
         u.phone,
         u.email,
         u.verified_badge,
         u.verified_at,
         ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
)
INSERT INTO employer_profiles (
  user_id, employer_legal_type, business_name, business_type, business_phone, business_email,
  tax_code_hash, tax_code_masked, business_reg_no_hash, business_reg_no_masked,
  address_text, business_location,
  verification_status, verified_badge, verified_at, verified_by,
  created_at, updated_at
)
SELECT
  e.id,
  CASE WHEN MOD(e.rn,4)=0 THEN 'COMPANY' WHEN MOD(e.rn,3)=0 THEN 'HOUSEHOLD_BUSINESS' ELSE 'INDIVIDUAL' END,
  CONCAT('Cơ sở ', e.display_name),
  ELT(1+MOD(e.rn-1,7), 'F&B','Bán lẻ','Giáo dục','Kho vận','Bảo trì','Truyền thông','Dịch vụ'),
  e.phone,
  e.email,
  SHA2(CONCAT(CONCAT('010', LPAD(3100000+e.rn,7,'0')), @hash_salt), 256),
  CONCAT('***', RIGHT(CONCAT('010', LPAD(3100000+e.rn,7,'0')), 4)),
  SHA2(CONCAT(CONCAT('GPKD-HL-', LPAD(e.rn,6,'0')), @hash_salt), 256),
  CONCAT('***', RIGHT(CONCAT('GPKD-HL-', LPAD(e.rn,6,'0')), 4)),
  ELT(1+MOD(e.rn-1,8),
      'Đường 420, Bình Yên, Thạch Thất, Hà Nội',
      'Khu CNC Hòa Lạc, Thạch Thất, Hà Nội',
      'KTX Đại học FPT, Tân Xã, Thạch Thất, Hà Nội',
      'Đại lộ Thăng Long, Quốc Oai, Hà Nội',
      'Đường 21A, Thạch Thất, Hà Nội',
      'Khu đô thị vệ tinh Hòa Lạc, Hà Nội',
      'Thôn 6, Tân Xã, Thạch Thất, Hà Nội',
      'Cổng ĐHQGHN Hòa Lạc, Thạch Thất, Hà Nội'
  ),
  ST_GeomFromText(CONCAT('POINT(', (105.50 + e.rn * 0.003), ' ', (21.00 + MOD(e.rn,12) * 0.004), ')'), 4326),
  CASE WHEN e.verified_badge=1 THEN 'APPROVED' ELSE 'PENDING' END,
  e.verified_badge,
  e.verified_at,
  CASE WHEN e.verified_badge=1 THEN @admin_id ELSE NULL END,
  DATE_SUB(@seed_now, INTERVAL (120+MOD(e.rn,45)) DAY),
  @seed_now
FROM emp e
ON DUPLICATE KEY UPDATE
  business_name = VALUES(business_name),
  business_type = VALUES(business_type),
  business_phone = VALUES(business_phone),
  business_email = VALUES(business_email),
  address_text = VALUES(address_text),
  business_location = VALUES(business_location),
  verification_status = VALUES(verification_status),
  verified_badge = VALUES(verified_badge),
  verified_at = VALUES(verified_at),
  verified_by = VALUES(verified_by),
  updated_at = VALUES(updated_at);

WITH emp AS (
  SELECT u.id, u.email, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
)
INSERT INTO employer_representatives (
  employer_user_id, full_name, position_title, phone, email,
  cccd_hash, cccd_masked, verification_status, verified_at, verified_by,
  created_at, updated_at
)
SELECT
  e.id,
  CONCAT(ELT(1+MOD(e.rn-1,8),'Nguyễn','Trần','Lê','Phạm','Hoàng','Vũ','Đặng','Bùi'),' ',
         ELT(1+MOD(e.rn-1,8),'Văn','Thị','Minh','Thu','Hải','Anh','Quang','Hương'),' ',
         ELT(1+MOD(e.rn-1,8),'Hùng','Hoa','Tuấn','Ngọc','Sơn','Trang','Nam','My')),
  ELT(1+MOD(e.rn-1,4),'Chủ cơ sở','Quản lý vận hành','Giám đốc','HR'),
  CONCAT('0986', LPAD(100000+e.rn,6,'0')),
  CONCAT('hr', LPAD(e.rn,2,'0'), '@', SUBSTRING_INDEX(e.email,'@',-1)),
  SHA2(CONCAT(CONCAT('0010', LPAD(32000000+e.rn,8,'0')), @hash_salt), 256),
  CONCAT('***', RIGHT(CONCAT('0010', LPAD(32000000+e.rn,8,'0')), 4)),
  CASE WHEN MOD(e.rn,5)=0 THEN 'PENDING' ELSE 'APPROVED' END,
  CASE WHEN MOD(e.rn,5)=0 THEN NULL ELSE DATE_SUB(@seed_now, INTERVAL (4+MOD(e.rn,10)) DAY) END,
  CASE WHEN MOD(e.rn,5)=0 THEN NULL ELSE @staff_id END,
  DATE_SUB(@seed_now, INTERVAL (100+MOD(e.rn,30)) DAY),
  @seed_now
FROM emp e
ON DUPLICATE KEY UPDATE
  full_name = VALUES(full_name),
  position_title = VALUES(position_title),
  phone = VALUES(phone),
  email = VALUES(email),
  verification_status = VALUES(verification_status),
  verified_at = VALUES(verified_at),
  verified_by = VALUES(verified_by),
  updated_at = VALUES(updated_at);

WITH emp AS (
  SELECT u.id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
), doc_types AS (
  SELECT 'BUSINESS_LICENSE' AS doc_type
  UNION ALL SELECT 'TAX_CERT'
  UNION ALL SELECT 'WORKSPACE_PHOTO'
)
INSERT IGNORE INTO employer_verification_documents (employer_user_id, document_type, file_url, note, created_at)
SELECT
  e.id,
  d.doc_type,
  CONCAT('https://storage.viecnhanh.vn/private/employer/', e.id, '/', LOWER(d.doc_type), '.jpg'),
  'Hồ sơ seed mô phỏng',
  DATE_SUB(@seed_now, INTERVAL (20+MOD(e.rn,30)) DAY)
FROM emp e
JOIN doc_types d;

/* ============================================================
   3) Job seeker profile + CCCD + docs + skills + availability
   ============================================================ */

WITH s AS (
  SELECT u.id, u.display_name, u.verified_badge, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
)
INSERT INTO job_seeker_profiles (
  user_id, bio, education_summary, preferred_radius_km, is_available, base_location,
  created_at, updated_at
)
SELECT
  s.id,
  ELT(1+MOD(s.rn-1,7),
      'Sinh viên tìm việc part-time gần khu Hòa Lạc, ưu tiên ca tối.',
      'Đã làm phục vụ/thu ngân, giao tiếp tốt và đúng giờ.',
      'Có xe máy, nhận việc giao hàng nội khu và ca linh hoạt.',
      'Tìm việc kho/soạn hàng, sức khỏe tốt, có thể làm cuối tuần.',
      'Có kinh nghiệm bán hàng, xử lý khách hàng ổn.',
      'Ưu tiên nhập liệu/CSKH online, tin học văn phòng khá.',
      'Tìm việc sự kiện ngắn hạn, năng động và chủ động.'
  ),
  ELT(1+MOD(s.rn-1,6),
      'ĐH FPT Hòa Lạc',
      'ĐHQGHN cơ sở Hòa Lạc',
      'CĐ Nghề Thạch Thất',
      'THPT Thạch Thất',
      'ĐH Công nghiệp Hà Nội',
      'Chứng chỉ nghề ngắn hạn'
  ),
  ELT(1+MOD(s.rn-1,5), 3, 5, 7, 10, 12),
  CASE WHEN MOD(s.rn,10)=0 THEN 0 ELSE 1 END,
  ST_GeomFromText(CONCAT('POINT(', (105.49 + MOD(s.rn,20) * 0.004), ' ', (20.99 + MOD(s.rn,18) * 0.004), ')'), 4326),
  DATE_SUB(@seed_now, INTERVAL (130+MOD(s.rn,60)) DAY),
  @seed_now
FROM s
ON DUPLICATE KEY UPDATE
  bio = VALUES(bio),
  education_summary = VALUES(education_summary),
  preferred_radius_km = VALUES(preferred_radius_km),
  is_available = VALUES(is_available),
  base_location = VALUES(base_location),
  updated_at = VALUES(updated_at);

WITH s AS (
  SELECT u.id, u.display_name, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
)
INSERT INTO citizen_identities (
  user_id, full_name, date_of_birth, gender, nationality,
  cccd_hash, cccd_masked, place_of_origin, place_of_residence,
  issue_date, issue_place, verification_status, verified_at, verified_by,
  created_at, updated_at
)
SELECT
  s.id,
  s.display_name,
  DATE_SUB('2007-01-01', INTERVAL (18 + MOD(s.rn,10)) YEAR) + INTERVAL MOD(s.rn,260) DAY,
  CASE WHEN MOD(s.rn,2)=0 THEN 'NU' ELSE 'NAM' END,
  'Việt Nam',
  SHA2(CONCAT(CONCAT('0010', LPAD(100000000 + s.rn, 9, '0')), @hash_salt), 256),
  CONCAT('***', RIGHT(CONCAT('0010', LPAD(100000000 + s.rn, 9, '0')), 4)),
  ELT(1+MOD(s.rn-1,6), 'Thạch Thất, Hà Nội','Quốc Oai, Hà Nội','Sơn Tây, Hà Nội','Ba Vì, Hà Nội','Hoài Đức, Hà Nội','Phúc Thọ, Hà Nội'),
  ELT(1+MOD(s.rn-1,6), 'Tân Xã, Thạch Thất, Hà Nội','Bình Yên, Thạch Thất, Hà Nội','Hạ Bằng, Thạch Thất, Hà Nội','Phú Cát, Quốc Oai, Hà Nội','Đông Xuân, Quốc Oai, Hà Nội','Khu CNC Hòa Lạc, Hà Nội'),
  DATE_SUB(CURDATE(), INTERVAL (900 + MOD(s.rn,500)) DAY),
  'Cục CSQLHC về TTXH',
  CASE WHEN s.rn <= 50 THEN 'APPROVED' ELSE 'PENDING' END,
  CASE WHEN s.rn <= 50 THEN DATE_SUB(@seed_now, INTERVAL (1+MOD(s.rn,18)) DAY) ELSE NULL END,
  CASE WHEN s.rn <= 50 THEN @staff_id ELSE NULL END,
  DATE_SUB(@seed_now, INTERVAL (120+MOD(s.rn,60)) DAY),
  @seed_now
FROM s
ON DUPLICATE KEY UPDATE
  full_name = VALUES(full_name),
  date_of_birth = VALUES(date_of_birth),
  gender = VALUES(gender),
  place_of_origin = VALUES(place_of_origin),
  place_of_residence = VALUES(place_of_residence),
  issue_date = VALUES(issue_date),
  verification_status = VALUES(verification_status),
  verified_at = VALUES(verified_at),
  verified_by = VALUES(verified_by),
  updated_at = VALUES(updated_at);

WITH ci AS (
  SELECT id AS ci_id, ROW_NUMBER() OVER (ORDER BY id) AS rn
  FROM citizen_identities
  WHERE user_id IN (SELECT id FROM users WHERE role='JOB_SEEKER' AND email LIKE 'user%hoalac.vn')
), docs AS (
  SELECT 'CCCD_FRONT' AS doc_type
  UNION ALL SELECT 'CCCD_BACK'
  UNION ALL SELECT 'PORTRAIT'
)
INSERT IGNORE INTO citizen_identity_documents (citizen_identity_id, document_type, file_url, created_at)
SELECT
  ci.ci_id,
  d.doc_type,
  CONCAT('https://storage.viecnhanh.vn/private/cccd/', ci.ci_id, '/', LOWER(d.doc_type), '.jpg'),
  DATE_SUB(@seed_now, INTERVAL (10+MOD(ci.rn,20)) DAY)
FROM ci
JOIN docs d;

WITH seeker_list AS (
  SELECT u.id AS seeker_id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
), skill_list AS (
  SELECT s.id AS skill_id, ROW_NUMBER() OVER (ORDER BY s.id) AS rn
  FROM skills s
  WHERE s.is_active=1
)
INSERT IGNORE INTO job_seeker_skills (user_id, skill_id, level, created_at)
SELECT
  sl.seeker_id,
  sk.skill_id,
  ELT(1+MOD(sl.rn + sk.rn, 5), 2, 3, 3, 4, 5),
  DATE_SUB(@seed_now, INTERVAL (20+MOD(sl.rn,25)) DAY)
FROM seeker_list sl
JOIN skill_list sk
  ON sk.rn IN (1 + MOD(sl.rn, 12), 1 + MOD(sl.rn+4, 12), 1 + MOD(sl.rn+8, 12));

WITH seeker_list AS (
  SELECT u.id AS seeker_id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
), slots AS (
  SELECT 0 AS slot, 1 AS day_of_week, '08:00:00' AS start_time, '12:00:00' AS end_time
  UNION ALL SELECT 1, 3, '13:30:00', '18:00:00'
  UNION ALL SELECT 2, 6, '18:00:00', '22:00:00'
)
INSERT IGNORE INTO job_seeker_availability (user_id, day_of_week, start_time, end_time, is_active, created_at, updated_at)
SELECT
  sl.seeker_id,
  MOD(s.day_of_week + MOD(sl.rn,3), 7),
  s.start_time,
  s.end_time,
  1,
  DATE_SUB(@seed_now, INTERVAL (30+MOD(sl.rn,30)) DAY),
  @seed_now
FROM seeker_list sl
JOIN slots s ON s.slot <= CASE WHEN MOD(sl.rn,4)=0 THEN 1 ELSE 2 END;

/* ============================================================
   4) Jobs + required skills + media
   ============================================================ */

SET @cat_fnb   = (SELECT id FROM job_categories WHERE name='Phục vụ / Nhà hàng' LIMIT 1);
SET @cat_sales = (SELECT id FROM job_categories WHERE name='Bán hàng / Siêu thị' LIMIT 1);
SET @cat_ship  = (SELECT id FROM job_categories WHERE name='Giao hàng / Shipper' LIMIT 1);
SET @cat_office= (SELECT id FROM job_categories WHERE name='Văn phòng / Hành chính' LIMIT 1);
SET @cat_tech  = (SELECT id FROM job_categories WHERE name='Kỹ thuật / Bảo trì' LIMIT 1);
SET @cat_event = (SELECT id FROM job_categories WHERE name='Sự kiện / PG-PB' LIMIT 1);
SET @cat_tutor = (SELECT id FROM job_categories WHERE name='Gia sư / Trợ giảng' LIMIT 1);

INSERT INTO jobs (
  employer_id, category_id, title, description,
  positions_available, positions_filled,
  job_type, salary_min, salary_max, salary_unit,
  shift_start, shift_end, is_flash_job, flash_deadline_at,
  status, moderation_status, is_scam_suspected,
  address_text, location, employer_verified,
  created_at, updated_at, expires_at
)
WITH RECURSIVE jseq(n) AS (
  SELECT 1 UNION ALL SELECT n+1 FROM jseq WHERE n < 60
), employers AS (
  SELECT u.id AS employer_id,
         u.phone,
         ep.address_text,
         ep.verified_badge,
         ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  JOIN employer_profiles ep ON ep.user_id = u.id
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
), template AS (
  SELECT 1 AS t, @cat_fnb AS category_id, 'Nhân viên phục vụ quán cà phê' AS title_base,
         'Phục vụ khách, dọn bàn, hỗ trợ order. Có bao ăn ca.' AS d, 28000 AS smin, 38000 AS smax, 'SHIFT' AS jtype
  UNION ALL SELECT 2, @cat_sales, 'Nhân viên bán hàng cửa hàng tiện lợi', 'Tư vấn khách, sắp xếp hàng hóa, kiểm kê cơ bản.', 27000, 35000, 'SHIFT'
  UNION ALL SELECT 3, @cat_ship, 'Shipper nội khu Hòa Lạc (xe máy)', 'Nhận đơn nội khu, phụ cấp xăng/điện thoại.', 30000, 50000, 'HOURLY'
  UNION ALL SELECT 4, @cat_office, 'Nhập liệu / CSKH part-time', 'Nhập liệu, gọi xác nhận thông tin, hỗ trợ chat.', 26000, 34000, 'SHIFT'
  UNION ALL SELECT 5, @cat_tech, 'Kỹ thuật bảo trì điện nước', 'Kiểm tra và sửa chữa điện nước cơ bản tại cơ sở.', 45000, 70000, 'HOURLY'
  UNION ALL SELECT 6, @cat_event, 'CTV sự kiện cuối tuần (PG/PB)', 'Hỗ trợ sự kiện, hướng dẫn khách, phát vật phẩm.', 32000, 50000, 'SHIFT'
  UNION ALL SELECT 7, @cat_tutor, 'Gia sư Toán/Anh khu ký túc xá', 'Kèm 1-1 hoặc nhóm nhỏ, 2-3 buổi/tuần.', 100000, 180000, 'HOURLY'
)
SELECT
  e.employer_id,
  t.category_id,
  CONCAT(t.title_base, ' - ', ELT(1+MOD(jseq.n-1,5),'Hòa Lạc','Khu CNC','Tân Xã','Bình Yên','Quốc Oai')),
  CONCAT(t.d, '\nĐịa điểm: ', e.address_text, '\nLiên hệ: ', e.phone, '\nKhu vực: Hòa Lạc - Hà Nội.'),
  ELT(1+MOD(jseq.n-1,3),1,2,3),
  0,
  t.jtype,
  t.smin,
  t.smax,
  'VND',
  CASE WHEN t.jtype='SHIFT' THEN DATE_ADD(DATE(@seed_now), INTERVAL (7 + MOD(jseq.n,4)*2) HOUR) ELSE NULL END,
  CASE WHEN t.jtype='SHIFT' THEN DATE_ADD(DATE(@seed_now), INTERVAL (11 + MOD(jseq.n,4)*2) HOUR) ELSE NULL END,
  CASE WHEN MOD(jseq.n,9)=0 THEN 1 ELSE 0 END,
  CASE WHEN MOD(jseq.n,9)=0 THEN DATE_ADD(@seed_now, INTERVAL 20 HOUR) ELSE NULL END,
  'OPEN',
  CASE WHEN MOD(jseq.n,37)=0 THEN 'UNDER_REVIEW' ELSE 'NORMAL' END,
  CASE WHEN MOD(jseq.n,41)=0 THEN 1 ELSE 0 END,
  e.address_text,
  ST_GeomFromText(CONCAT('POINT(', (105.50 + MOD(jseq.n,25) * 0.0035), ' ', (20.99 + MOD(jseq.n,22) * 0.004), ')'), 4326),
  e.verified_badge,
  DATE_SUB(@seed_now, INTERVAL (20+MOD(jseq.n,35)) DAY),
  @seed_now,
  DATE_ADD(@seed_now, INTERVAL (10+MOD(jseq.n,20)) DAY)
FROM jseq
JOIN template t ON t.t = 1 + MOD(jseq.n-1,7)
JOIN employers e ON e.rn = 1 + MOD(jseq.n-1,15);

WITH job_list AS (
  SELECT j.id AS job_id, ROW_NUMBER() OVER (ORDER BY j.id) AS rn
  FROM jobs j
  JOIN users u ON u.id = j.employer_id
  WHERE u.email LIKE 'emp%hoalac.vn'
), skill_list AS (
  SELECT s.id AS skill_id, ROW_NUMBER() OVER (ORDER BY s.id) AS rn
  FROM skills s WHERE s.is_active=1
)
INSERT IGNORE INTO job_required_skills (job_id, skill_id, created_at)
SELECT jl.job_id, sk.skill_id, DATE_SUB(@seed_now, INTERVAL (5+MOD(jl.rn,20)) DAY)
FROM job_list jl
JOIN skill_list sk ON sk.rn IN (1+MOD(jl.rn,12), 1+MOD(jl.rn+6,12));

INSERT IGNORE INTO job_media (job_id, media_type, url, created_at)
SELECT j.id, 'IMAGE', CONCAT('https://picsum.photos/seed/job_', j.id, '/1200/800'), DATE_SUB(@seed_now, INTERVAL MOD(j.id,10) DAY)
FROM jobs j
JOIN users u ON u.id = j.employer_id
WHERE u.email LIKE 'emp%hoalac.vn' AND MOD(j.id,2)=0;

/* ============================================================
   5) Applications + reviews + saved jobs
   ============================================================ */

WITH RECURSIVE aseq(n) AS (
  SELECT 1 UNION ALL SELECT n+1 FROM aseq WHERE n < 220
), seekers AS (
  SELECT u.id AS seeker_id, u.display_name, u.phone, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
), jobs_hl AS (
  SELECT j.id AS job_id, ROW_NUMBER() OVER (ORDER BY j.id) AS rn
  FROM jobs j
  JOIN users u ON u.id = j.employer_id
  WHERE u.email LIKE 'emp%hoalac.vn'
)
INSERT IGNORE INTO applications (
  job_id, seeker_id, status, applied_at, updated_at,
  seeker_note, employer_note,
  accepted_at, rejected_at, cancelled_at, completed_at,
  seeker_name_snapshot, seeker_phone_snapshot
)
SELECT
  j.job_id,
  s.seeker_id,
  CASE
    WHEN MOD(aseq.n,12)=0 THEN 'CANCELLED'
    WHEN MOD(aseq.n,9)=0 THEN 'REJECTED'
    WHEN MOD(aseq.n,6)=0 THEN 'ACCEPTED'
    WHEN MOD(aseq.n,5)=0 THEN 'COMPLETED'
    ELSE 'PENDING'
  END,
  DATE_SUB(@seed_now, INTERVAL (1+MOD(aseq.n,30)) DAY),
  @seed_now,
  ELT(1+MOD(aseq.n-1,5),
      'Em có thể đi làm ngay trong tuần này.',
      'Em ưu tiên ca tối/cuối tuần, có thể xoay ca.',
      'Em đã có kinh nghiệm tương tự và đi lại thuận tiện.',
      'Em ở gần Hòa Lạc, có thể hỗ trợ thêm giờ khi cần.',
      'Em có xe máy, có thể nhận việc linh hoạt.'),
  CASE
    WHEN MOD(aseq.n,9)=0 THEN 'Hiện đã đủ ứng viên phù hợp.'
    WHEN MOD(aseq.n,6)=0 THEN 'Mời bạn trao đổi nhanh qua điện thoại.'
    WHEN MOD(aseq.n,5)=0 THEN 'Bạn hoàn thành công việc tốt, cảm ơn bạn.'
    ELSE NULL
  END,
  CASE WHEN MOD(aseq.n,6)=0 OR MOD(aseq.n,5)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(aseq.n,8) DAY) ELSE NULL END,
  CASE WHEN MOD(aseq.n,9)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(aseq.n,8) DAY) ELSE NULL END,
  CASE WHEN MOD(aseq.n,12)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(aseq.n,8) DAY) ELSE NULL END,
  CASE WHEN MOD(aseq.n,5)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(aseq.n,8) DAY) ELSE NULL END,
  s.display_name,
  s.phone
FROM aseq
JOIN jobs_hl j ON j.rn = 1 + MOD(aseq.n-1,60)
JOIN seekers s ON s.rn = 1 + MOD(aseq.n*11,63);

UPDATE jobs j
JOIN (
  SELECT a.job_id,
         SUM(CASE WHEN a.status IN ('ACCEPTED','COMPLETED') THEN 1 ELSE 0 END) AS filled
  FROM applications a
  GROUP BY a.job_id
) x ON x.job_id = j.id
SET j.positions_filled = LEAST(j.positions_available, x.filled),
    j.status = CASE WHEN LEAST(j.positions_available, x.filled) >= j.positions_available THEN 'CLOSED' ELSE j.status END,
    j.updated_at = @seed_now;

INSERT IGNORE INTO reviews (job_id, from_user_id, to_user_id, rating, comment, created_at)
SELECT
  a.job_id,
  j.employer_id,
  a.seeker_id,
  ELT(1+MOD(a.id,5),4,5,5,4,5),
  ELT(1+MOD(a.id,6),
      'Bạn đúng giờ, thái độ tốt.',
      'Làm việc ổn định, phối hợp nhanh.',
      'Hoàn thành ca làm đầy đủ.',
      'Chăm chỉ, tiếp thu nhanh.',
      'Phản hồi tốt, có trách nhiệm.',
      'Chất lượng công việc khá tốt.'),
  DATE_ADD(a.completed_at, INTERVAL 1 DAY)
FROM applications a
JOIN jobs j ON j.id = a.job_id
WHERE a.status='COMPLETED' AND a.completed_at IS NOT NULL;

INSERT IGNORE INTO reviews (job_id, from_user_id, to_user_id, rating, comment, created_at)
SELECT
  a.job_id,
  a.seeker_id,
  j.employer_id,
  ELT(1+MOD(a.id+2,5),4,5,4,5,5),
  ELT(1+MOD(a.id+3,6),
      'Mô tả công việc đúng, lương đúng hẹn.',
      'Quản lý hỗ trợ tốt.',
      'Môi trường làm việc ổn.',
      'Công việc rõ ràng, liên hệ nhanh.',
      'Gần khu Hòa Lạc, đi lại thuận tiện.',
      'Trao đổi minh bạch, thân thiện.'),
  DATE_ADD(a.completed_at, INTERVAL 2 DAY)
FROM applications a
JOIN jobs j ON j.id = a.job_id
WHERE a.status='COMPLETED' AND a.completed_at IS NOT NULL;

WITH seekers AS (
  SELECT u.id AS seeker_id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
), jobs_hl AS (
  SELECT j.id AS job_id, ROW_NUMBER() OVER (ORDER BY j.id) AS rn
  FROM jobs j JOIN users u ON u.id=j.employer_id
  WHERE u.email LIKE 'emp%hoalac.vn'
)
INSERT IGNORE INTO saved_jobs (user_id, job_id, created_at)
SELECT s.seeker_id, j.job_id, DATE_SUB(@seed_now, INTERVAL MOD(s.rn+j.rn,20) DAY)
FROM seekers s
JOIN jobs_hl j ON j.rn IN (1+MOD(s.rn,60), 1+MOD(s.rn+21,60))
WHERE MOD(s.rn,2)=0;

/* ============================================================
   6) Saved searches + notifications
   ============================================================ */

WITH seekers AS (
  SELECT u.id AS seeker_id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
)
INSERT INTO saved_searches (user_id, name, search_criteria_json, notification_enabled, created_at, updated_at)
SELECT
  s.seeker_id,
  ELT(1+MOD(s.rn-1,4), 'Việc part-time gần KTX', 'Ca tối cuối tuần', 'Shipper nội khu', 'Việc văn phòng linh hoạt'),
  JSON_OBJECT(
    'keyword', ELT(1+MOD(s.rn-1,4), 'part-time', 'ca tối', 'shipper', 'nhập liệu'),
    'radius_km', ELT(1+MOD(s.rn-1,4), 3, 5, 7, 10),
    'location', 'Hòa Lạc, Hà Nội',
    'salary_min', ELT(1+MOD(s.rn-1,4), 25000, 28000, 30000, 26000)
  ),
  CASE WHEN MOD(s.rn,3)=0 THEN 1 ELSE 0 END,
  DATE_SUB(@seed_now, INTERVAL MOD(s.rn,45) DAY),
  @seed_now
FROM seekers s
WHERE MOD(s.rn,3)=0;

INSERT IGNORE INTO notifications (
  user_id, template_key, type, title, body, payload_json, is_read, created_at, read_at
)
SELECT
  u.id,
  CASE
    WHEN u.role='JOB_SEEKER' THEN 'WELCOME_JOB_SEEKER'
    WHEN u.role='EMPLOYER' THEN 'WELCOME_EMPLOYER'
    ELSE NULL
  END,
  'SYSTEM',
  CASE
    WHEN u.role='JOB_SEEKER' THEN 'Chào mừng bạn đến Việc Nhanh'
    WHEN u.role='EMPLOYER' THEN 'Chào mừng nhà tuyển dụng mới'
    ELSE 'Thông báo hệ thống'
  END,
  CASE
    WHEN u.role='JOB_SEEKER' THEN 'Bật thông báo để không bỏ lỡ việc phù hợp quanh Hòa Lạc.'
    WHEN u.role='EMPLOYER' THEN 'Đăng tin tuyển đầu tiên để tiếp cận ứng viên địa phương.'
    ELSE 'Tài khoản đã sẵn sàng sử dụng.'
  END,
  JSON_OBJECT('source','seed_v2'),
  CASE WHEN MOD(u.id,3)=0 THEN 1 ELSE 0 END,
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,20) DAY),
  CASE WHEN MOD(u.id,3)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(u.id,10) DAY) ELSE NULL END
FROM users u
WHERE u.role IN ('JOB_SEEKER','EMPLOYER');

/* ============================================================
   7) Subscription + billing + coupons
   ============================================================ */

WITH emp AS (
  SELECT u.id,
         ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
), p AS (
  SELECT id, code FROM plans WHERE code IN ('EMPLOYER_FREE','EMPLOYER_PRO','EMPLOYER_PREMIUM')
)
INSERT INTO subscriptions (
  user_id, plan_id, status, start_at, end_at, auto_renew, cancelled_at, created_at, updated_at
)
SELECT
  e.id,
  CASE
    WHEN MOD(e.rn,6)=0 THEN (SELECT id FROM p WHERE code='EMPLOYER_PREMIUM' LIMIT 1)
    WHEN MOD(e.rn,3)=0 THEN (SELECT id FROM p WHERE code='EMPLOYER_PRO' LIMIT 1)
    ELSE (SELECT id FROM p WHERE code='EMPLOYER_FREE' LIMIT 1)
  END,
  CASE WHEN MOD(e.rn,8)=0 THEN 'PAST_DUE' ELSE 'ACTIVE' END,
  DATE_SUB(@seed_now, INTERVAL (25+MOD(e.rn,20)) DAY),
  DATE_ADD(@seed_now, INTERVAL (5+MOD(e.rn,25)) DAY),
  CASE WHEN MOD(e.rn,4)=0 THEN 0 ELSE 1 END,
  NULL,
  DATE_SUB(@seed_now, INTERVAL (25+MOD(e.rn,20)) DAY),
  @seed_now
FROM emp e
ON DUPLICATE KEY UPDATE
  plan_id = VALUES(plan_id),
  status = VALUES(status),
  start_at = VALUES(start_at),
  end_at = VALUES(end_at),
  auto_renew = VALUES(auto_renew),
  updated_at = VALUES(updated_at);

INSERT IGNORE INTO subscription_usages (subscription_id, period_start, period_end, usage_key, used_count, created_at, updated_at)
SELECT
  s.id,
  DATE_FORMAT(CURDATE(), '%Y-%m-01'),
  LAST_DAY(CURDATE()),
  'POST_JOBS',
  MOD(s.id,12),
  @seed_now,
  @seed_now
FROM subscriptions s
JOIN users u ON u.id = s.user_id
WHERE u.email LIKE 'emp%hoalac.vn';

INSERT INTO coupons (code, discount_type, discount_value, max_redemptions, redeemed_count, valid_from, valid_to, is_active, created_at)
VALUES
('HOALAC10', 'PERCENT', 10, 200, 0, DATE_SUB(@seed_now, INTERVAL 10 DAY), DATE_ADD(@seed_now, INTERVAL 60 DAY), 1, @seed_now),
('HANOI50K', 'AMOUNT', 50000, 100, 0, DATE_SUB(@seed_now, INTERVAL 5 DAY), DATE_ADD(@seed_now, INTERVAL 45 DAY), 1, @seed_now)
ON DUPLICATE KEY UPDATE valid_to = VALUES(valid_to), is_active = VALUES(is_active);

WITH emp AS (
  SELECT u.id AS user_id, ROW_NUMBER() OVER (ORDER BY u.id) AS rn
  FROM users u
  WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
), sub AS (
  SELECT s.id, s.user_id, s.plan_id, ROW_NUMBER() OVER (PARTITION BY s.user_id ORDER BY s.id DESC) AS rn
  FROM subscriptions s
)
INSERT INTO billing_orders (
  user_id, plan_id, subscription_id,
  amount_vnd, discount_vnd, final_amount_vnd,
  currency, status, order_code, coupon_id,
  created_at, updated_at
)
SELECT
  e.user_id,
  sb.plan_id,
  sb.id,
  CASE p.code WHEN 'EMPLOYER_PREMIUM' THEN 1299000 WHEN 'EMPLOYER_PRO' THEN 399000 ELSE 0 END,
  CASE WHEN p.code='EMPLOYER_FREE' THEN 0 WHEN MOD(e.rn,4)=0 THEN 50000 ELSE 0 END,
  CASE
    WHEN p.code='EMPLOYER_FREE' THEN 0
    WHEN MOD(e.rn,4)=0 THEN (CASE p.code WHEN 'EMPLOYER_PREMIUM' THEN 1249000 ELSE 349000 END)
    ELSE (CASE p.code WHEN 'EMPLOYER_PREMIUM' THEN 1299000 ELSE 399000 END)
  END,
  'VND',
  CASE WHEN p.code='EMPLOYER_FREE' THEN 'PAID' WHEN MOD(e.rn,7)=0 THEN 'FAILED' ELSE 'PAID' END,
  CONCAT('ORD-HL-', DATE_FORMAT(@seed_now, '%Y%m%d'), '-', LPAD(e.rn,4,'0')),
  CASE WHEN MOD(e.rn,4)=0 THEN (SELECT id FROM coupons WHERE code='HANOI50K' LIMIT 1) ELSE NULL END,
  DATE_SUB(@seed_now, INTERVAL (5+MOD(e.rn,15)) DAY),
  @seed_now
FROM emp e
JOIN sub sb ON sb.user_id=e.user_id AND sb.rn=1
JOIN plans p ON p.id = sb.plan_id
ON DUPLICATE KEY UPDATE
  status = VALUES(status),
  amount_vnd = VALUES(amount_vnd),
  discount_vnd = VALUES(discount_vnd),
  final_amount_vnd = VALUES(final_amount_vnd),
  updated_at = VALUES(updated_at);

INSERT IGNORE INTO billing_payments (
  order_id, provider, provider_txn_id, idempotency_key,
  amount_vnd, status, raw_payload_json, paid_at,
  created_at, updated_at
)
SELECT
  bo.id,
  ELT(1+MOD(bo.id,4), 'VNPAY','MOMO','BANK','ZALOPAY'),
  CONCAT('TXN', bo.id, DATE_FORMAT(@seed_now, '%H%i%s')),
  CONCAT('IDEMP-', bo.id, '-', DATE_FORMAT(@seed_now, '%Y%m%d%H%i%s')),
  bo.final_amount_vnd,
  CASE WHEN bo.status='PAID' THEN 'SUCCEEDED' WHEN bo.status='FAILED' THEN 'FAILED' ELSE 'INIT' END,
  JSON_OBJECT('order_code', bo.order_code, 'seed', 'v2'),
  CASE WHEN bo.status='PAID' THEN DATE_SUB(@seed_now, INTERVAL MOD(bo.id,5) DAY) ELSE NULL END,
  bo.created_at,
  @seed_now
FROM billing_orders bo
JOIN users u ON u.id = bo.user_id
WHERE u.email LIKE 'emp%hoalac.vn';

INSERT IGNORE INTO coupon_redemptions (coupon_id, user_id, redeemed_at)
SELECT
  bo.coupon_id,
  bo.user_id,
  bo.created_at
FROM billing_orders bo
WHERE bo.coupon_id IS NOT NULL AND bo.status='PAID';

UPDATE coupons c
SET c.redeemed_count = (
  SELECT COUNT(*) FROM coupon_redemptions cr WHERE cr.coupon_id = c.id
)
WHERE c.code IN ('HOALAC10','HANOI50K');

/* ============================================================
   8) Security data: refresh token, otp, login attempts, device
   ============================================================ */

INSERT IGNORE INTO auth_refresh_tokens (
  user_id, token_hash, family_id, issued_at, expires_at,
  revoked_at, revoke_reason, created_ip, user_agent
)
SELECT
  u.id,
  SHA2(CONCAT('refresh_token_', u.id, '_', DATE_FORMAT(@seed_now, '%Y%m%d')), 256),
  UUID(),
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,7) DAY),
  DATE_ADD(@seed_now, INTERVAL 30 DAY),
  CASE WHEN MOD(u.id,17)=0 THEN DATE_SUB(@seed_now, INTERVAL 1 DAY) ELSE NULL END,
  CASE WHEN MOD(u.id,17)=0 THEN 'Rotated' ELSE NULL END,
  CONCAT('14.160.', MOD(u.id,255), '.', MOD(u.id*3,255)),
  'Mozilla/5.0 (Linux; Android 13; Mobile) ViecNhanhApp/1.0'
FROM users u
WHERE u.role IN ('EMPLOYER','JOB_SEEKER')
  AND (u.email LIKE 'emp%hoalac.vn' OR u.email LIKE 'user%hoalac.vn');

INSERT IGNORE INTO auth_otps (
  user_id, channel, purpose, to_value,
  otp_hash, expires_at, consumed_at,
  attempts, max_attempts, created_ip, created_at
)
SELECT
  u.id,
  'SMS',
  'VERIFY_PHONE',
  u.phone,
  SHA2(CONCAT('otp_', u.phone, '_2026'), 256),
  DATE_ADD(@seed_now, INTERVAL 5 MINUTE),
  CASE WHEN MOD(u.id,4)=0 THEN DATE_SUB(@seed_now, INTERVAL 2 MINUTE) ELSE NULL END,
  CASE WHEN MOD(u.id,6)=0 THEN 1 ELSE 0 END,
  5,
  CONCAT('171.244.', MOD(u.id,255), '.', MOD(u.id*5,255)),
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,2) HOUR)
FROM users u
WHERE u.role IN ('EMPLOYER','JOB_SEEKER')
  AND (u.email LIKE 'emp%hoalac.vn' OR u.email LIKE 'user%hoalac.vn');

INSERT IGNORE INTO auth_login_attempts (email, user_id, ip, success, created_at)
SELECT
  u.email,
  u.id,
  CONCAT('113.23.', MOD(u.id,255), '.', MOD(u.id*7,255)),
  CASE WHEN MOD(u.id,9)=0 THEN 0 ELSE 1 END,
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,72) HOUR)
FROM users u
WHERE (u.email LIKE 'emp%hoalac.vn' OR u.email LIKE 'user%hoalac.vn');

INSERT IGNORE INTO device_tokens (user_id, platform, token, is_active, last_seen_at, created_at)
SELECT
  u.id,
  ELT(1+MOD(u.id,3), 'ANDROID','IOS','WEB'),
  CONCAT('devtok_', u.id, '_', DATE_FORMAT(@seed_now, '%Y%m%d')),
  1,
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,24) HOUR),
  DATE_SUB(@seed_now, INTERVAL MOD(u.id,30) DAY)
FROM users u
WHERE u.role IN ('EMPLOYER','JOB_SEEKER')
  AND (u.email LIKE 'emp%hoalac.vn' OR u.email LIKE 'user%hoalac.vn');

/* ============================================================
   9) Reports + evidence + audit logs
   ============================================================ */

WITH RECURSIVE rseq(n) AS (
  SELECT 1 UNION ALL SELECT n+1 FROM rseq WHERE n < 18
), rep AS (
  SELECT id, ROW_NUMBER() OVER (ORDER BY id) AS rn
  FROM users
  WHERE role='JOB_SEEKER' AND email LIKE 'user%hoalac.vn'
), targets AS (
  SELECT id, ROW_NUMBER() OVER (ORDER BY id) AS rn
  FROM jobs
)
INSERT INTO reports (
  reporter_id, target_type, target_id, category, description,
  status, created_at, resolved_at, resolved_by, resolution_note
)
SELECT
  r.id,
  'JOB',
  t.id,
  ELT(1+MOD(rseq.n-1,4), 'FAKE_INFO','SCAM','HARASSMENT','OTHER'),
  ELT(1+MOD(rseq.n-1,4),
      'Nội dung công việc thiếu rõ ràng.',
      'Thông tin lương có dấu hiệu bất thường.',
      'Ngôn từ trao đổi chưa phù hợp.',
      'Yêu cầu xác minh thêm thông tin tuyển dụng.'),
  CASE WHEN MOD(rseq.n,3)=0 THEN 'RESOLVED' WHEN MOD(rseq.n,4)=0 THEN 'IN_REVIEW' ELSE 'OPEN' END,
  DATE_SUB(@seed_now, INTERVAL (2+MOD(rseq.n,10)) DAY),
  CASE WHEN MOD(rseq.n,3)=0 THEN DATE_SUB(@seed_now, INTERVAL MOD(rseq.n,3) DAY) ELSE NULL END,
  CASE WHEN MOD(rseq.n,3)=0 THEN @staff_id ELSE NULL END,
  CASE WHEN MOD(rseq.n,3)=0 THEN 'Đã kiểm tra và nhắc nhở nhà tuyển dụng cập nhật tin.' ELSE NULL END
FROM rseq
JOIN rep r ON r.rn = 1 + MOD(rseq.n*3,63)
JOIN targets t ON t.rn = 1 + MOD(rseq.n*5,60);

INSERT IGNORE INTO report_evidence (report_id, url, note, created_at)
SELECT
  rp.id,
  CONCAT('https://storage.viecnhanh.vn/private/reports/', rp.id, '/evidence.jpg'),
  'Ảnh chụp màn hình hội thoại/tin đăng',
  rp.created_at
FROM reports rp
WHERE rp.resolution_note IS NOT NULL OR MOD(rp.id,2)=0;

INSERT IGNORE INTO audit_logs (
  actor_user_id, actor_role, action, entity_type, entity_id,
  ip, user_agent, metadata_json, created_at
)
SELECT
  CASE WHEN MOD(rp.id,2)=0 THEN @staff_id ELSE @admin_id END,
  CASE WHEN MOD(rp.id,2)=0 THEN 'STAFF' ELSE 'ADMIN' END,
  CASE WHEN rp.status='RESOLVED' THEN 'REPORT_RESOLVED' ELSE 'REPORT_REVIEWED' END,
  'REPORT',
  rp.id,
  CONCAT('203.162.', MOD(rp.id,255), '.', MOD(rp.id*9,255)),
  'Mozilla/5.0 (Windows NT 10.0; Win64; x64)',
  JSON_OBJECT('report_status', rp.status),
  DATE_ADD(rp.created_at, INTERVAL 2 HOUR)
FROM reports rp;

/* ============================================================
   10) Trust score cache
   ============================================================ */

INSERT INTO trust_score_cache (
  user_id, role,
  total_reviews, average_rating,
  completed_jobs, cancelled_jobs, no_show_count,
  trust_score, trust_level,
  has_verified_badge, is_flagged,
  last_calculated_at, created_at, updated_at
)
SELECT
  u.id,
  'JOB_SEEKER',
  COUNT(r.id),
  CASE WHEN COUNT(r.id)=0 THEN NULL ELSE ROUND(AVG(r.rating),2) END,
  SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END),
  SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END),
  SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END),
  LEAST(100,
    45
    + IFNULL(ROUND(AVG(r.rating)*10,0),0)
    + CASE WHEN u.verified_badge=1 THEN 5 ELSE 0 END
    + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
    - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
    - SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END) * 3
  ),
  CASE
    WHEN LEAST(100,
      45 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN u.verified_badge=1 THEN 5 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
      - SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END) * 3
    ) >= 85 THEN 'EXCELLENT'
    WHEN LEAST(100,
      45 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN u.verified_badge=1 THEN 5 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
      - SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END) * 3
    ) >= 70 THEN 'GOOD'
    WHEN LEAST(100,
      45 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN u.verified_badge=1 THEN 5 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
      - SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END) * 3
    ) >= 50 THEN 'NEUTRAL'
    ELSE 'LOW'
  END,
  u.verified_badge,
  0,
  @seed_now, @seed_now, @seed_now
FROM users u
LEFT JOIN applications a ON a.seeker_id = u.id
LEFT JOIN reviews r ON r.to_user_id = u.id
WHERE u.role='JOB_SEEKER' AND u.email LIKE 'user%hoalac.vn'
GROUP BY u.id
ON DUPLICATE KEY UPDATE
  total_reviews=VALUES(total_reviews),
  average_rating=VALUES(average_rating),
  completed_jobs=VALUES(completed_jobs),
  cancelled_jobs=VALUES(cancelled_jobs),
  no_show_count=VALUES(no_show_count),
  trust_score=VALUES(trust_score),
  trust_level=VALUES(trust_level),
  has_verified_badge=VALUES(has_verified_badge),
  updated_at=VALUES(updated_at);

INSERT INTO trust_score_cache (
  user_id, role,
  total_reviews, average_rating,
  completed_jobs, cancelled_jobs, no_show_count,
  trust_score, trust_level,
  has_verified_badge, is_flagged,
  last_calculated_at, created_at, updated_at
)
SELECT
  u.id,
  'EMPLOYER',
  COUNT(r.id),
  CASE WHEN COUNT(r.id)=0 THEN NULL ELSE ROUND(AVG(r.rating),2) END,
  SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END),
  SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END),
  SUM(CASE WHEN a.status='NO_SHOW' THEN 1 ELSE 0 END),
  LEAST(100,
    50
    + IFNULL(ROUND(AVG(r.rating)*10,0),0)
    + CASE WHEN ep.verified_badge=1 THEN 8 ELSE 0 END
    + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
    - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
  ),
  CASE
    WHEN LEAST(100,
      50 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN ep.verified_badge=1 THEN 8 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
    ) >= 88 THEN 'EXCELLENT'
    WHEN LEAST(100,
      50 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN ep.verified_badge=1 THEN 8 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
    ) >= 72 THEN 'GOOD'
    WHEN LEAST(100,
      50 + IFNULL(ROUND(AVG(r.rating)*10,0),0)
      + CASE WHEN ep.verified_badge=1 THEN 8 ELSE 0 END
      + SUM(CASE WHEN a.status='COMPLETED' THEN 1 ELSE 0 END)
      - SUM(CASE WHEN a.status='CANCELLED' THEN 1 ELSE 0 END) * 2
    ) >= 50 THEN 'NEUTRAL'
    ELSE 'LOW'
  END,
  ep.verified_badge,
  0,
  @seed_now, @seed_now, @seed_now
FROM users u
JOIN employer_profiles ep ON ep.user_id=u.id
LEFT JOIN jobs j ON j.employer_id=u.id
LEFT JOIN applications a ON a.job_id=j.id
LEFT JOIN reviews r ON r.to_user_id=u.id
WHERE u.role='EMPLOYER' AND u.email LIKE 'emp%hoalac.vn'
GROUP BY u.id, ep.verified_badge
ON DUPLICATE KEY UPDATE
  total_reviews=VALUES(total_reviews),
  average_rating=VALUES(average_rating),
  completed_jobs=VALUES(completed_jobs),
  cancelled_jobs=VALUES(cancelled_jobs),
  no_show_count=VALUES(no_show_count),
  trust_score=VALUES(trust_score),
  trust_level=VALUES(trust_level),
  has_verified_badge=VALUES(has_verified_badge),
  updated_at=VALUES(updated_at);

/* ============================================================
   11) Quick sanity check
   ============================================================ */

SELECT role, COUNT(*) AS total_users
FROM users
WHERE email IN ('admin@viecnhanh.vn','staff@viecnhanh.vn')
   OR email LIKE 'emp%hoalac.vn'
   OR email LIKE 'user%hoalac.vn'
GROUP BY role
ORDER BY role;

SELECT COUNT(*) AS total_jobs_hl
FROM jobs j
JOIN users u ON u.id = j.employer_id
WHERE u.email LIKE 'emp%hoalac.vn';

SELECT COUNT(*) AS total_applications_hl
FROM applications a
JOIN users u ON u.id = a.seeker_id
WHERE u.email LIKE 'user%hoalac.vn';

SELECT COUNT(*) AS total_reviews_hl FROM reviews;
