I. TỔNG QUAN DỰ ÁN “VIỆC NHANH”
1. Bài toán thực tế tại Việt Nam
Tại Việt Nam:
Nhu cầu việc làm part-time ngắn hạn rất lớn
Chủ yếu từ:
Quán café, trà sữa
Shop bán lẻ
Gia sư, dạy thêm
Công việc thời vụ, freelancer đơn giản
Vấn đề hiện tại:
Tuyển người chậm
Lừa đảo / bom việc
Không xác minh danh tính
Quy trình rườm rà (CV, phỏng vấn không cần thiết)

2. Mục tiêu cốt lõi của Việc Nhanh
Kết nối nhanh – đúng người – đúng chỗ – đúng thời điểm
Mục tiêu kỹ thuật:
Kết nối việc làm trong vòng 24h
Tuyển theo vị trí địa lý
Hạn chế lừa đảo bằng xác minh pháp lý Việt Nam
Quy trình ứng tuyển 1-click

3. Đối tượng sử dụng (Actors)
3.1 Người tìm việc (Job Seeker)

Không giới hạn sinh viên
Có thể là:
Sinh viên
Lao động bán thời gian
Freelancer đơn giản
Nhu cầu
Việc gần vị trí hiện tại
Thời gian linh hoạt
Tin tuyển đáng tin cậy

3.2 Nhà tuyển dụng nhỏ (Employer)
Chủ quán café
Hộ kinh doanh cá thể
Trung tâm dạy thêm nhỏ
Nhu cầu
Tuyển nhanh
Có người làm ngay
Không quy trình phức tạp

3.3 Staff 
Duyệt xác minh
Giám sát gian lận

3.4 Admin
Quản lý gói dịch vụ

II. CÁC CHỨC NĂNG CHÍNH
1. Tuyển dụng theo vị trí (Location-based Hiring)

Việc làm hiển thị theo:
Khoảng cách
Thời gian
Độ uy tín nhà tuyển dụng

2. Flash Job (Việc gấp)
Tin tuyển trong vài giờ
Ưu tiên hiển thị
Push notification cho người phù hợp

3. Ứng tuyển nhanh (Quick Apply)
Không upload CV
Sử dụng Digital Profile
1 nút Apply

4. Xác minh & uy tín (Trust System)
Người tìm việc
Xác minh bằng thông tin CCCD
Không lưu ảnh thô, chỉ lưu thông tin cần thiết
Nhà tuyển dụng
Xác minh pháp lý:
Hộ kinh doanh cá thể
Doanh nghiệp
Ưu tiên hiển thị nếu đã xác minh

5. Gói dịch vụ (Subscription)
Free / Basic / Pro
Giới hạn:
Số tin đăng
Flash Job
Ưu tiên hiển thị

III. KIẾN TRÚC HỆ THỐNG (CLEAN ARCHITECTURE)
1. Tổng quan kiến trúc
Client (Web / Mobile)
        ↓
ViecNhanh.API
        ↓
ViecNhanh.Application
        ↓
ViecNhanh.Domain
        ↑
ViecNhanh.Infrastructure


Nguyên tắc:
Business rule nằm ở giữa
Framework nằm ngoài

Dễ thay đổi – dễ mở rộng – dễ test

IV. CẤU TRÚC SOURCE CODE CHI TIẾT
1. ViecNhanh.Domain (CORE BUSINESS)
Vai trò
→ Định nghĩa ngôn ngữ nghiệp vụ của Việc Nhanh

Chứa:
Domain
│
├── Entities
│   ├── User
│   ├── Job
│   ├── JobApplication
│   ├── Review
│
├── Profiles
│   ├── JobSeekerProfile
│   ├── EmployerProfile
│
├── ValueObjects
│   ├── Address
│   ├── CCCDInfo
│
├── Enums
│   ├── UserRole
│   ├── JobStatus
│   ├── VerificationStatus
│
└── Common
    ├── BaseEntity


✔ Không biết HTTP
✔ Không biết DB
✔ Không biết JWT

2. ViecNhanh.Application (USE CASE)

Vai trò
→ Hệ thống làm gì, luồng nghiệp vụ ra sao

Chứa:
Application
│
├── Interfaces
│   ├── Repositories
│   ├── Services
│
├── Features
│   ├── Auth
│   ├── Jobs
│   ├── Applications
│   ├── Verification
│
├── DTOs
└── Exceptions


✔ Định nghĩa rule
✔ Gọi repository qua interface
❌ Không SQL
❌ Không EF

3. ViecNhanh.Infrastructure (IMPLEMENTATION)

Vai trò
→ Triển khai kỹ thuật cụ thể

Chứa:
Infrastructure
│
├── Persistence
│   ├── AppDbContext (MySQL)
│
├── Repositories
│   ├── UserRepository
│   ├── JobRepository
│
├── Services
│   ├── JwtService
│   ├── PasswordHasher
│
└── DependencyInjection


✔ EF Core
✔ MySQL
✔ JWT
✔ Hash password

4. ViecNhanh.API (ENTRY POINT)

Vai trò
→ Nhận request, trả response

Chứa:
API
│
├── Controllers
│   ├── AuthController
│   ├── JobsController
│
├── Middleware
│   ├── ExceptionMiddleware
│
├── Filters
└── Program.cs


✔ Không logic nghiệp vụ
✔ Chỉ orchestration

V. QUY TẮC REFERENCE (KHÔNG ĐƯỢC PHÁ)
Project	Được reference
API	Application
Application	Domain
Infrastructure	Application + Domain
Domain	❌