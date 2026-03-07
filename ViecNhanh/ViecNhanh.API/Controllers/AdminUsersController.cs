using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Admin;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("admin/users")]
    public class AdminUsersController : Controller
    {
        private readonly AppDbContext _context;

        public AdminUsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? role, string? status, int page = 1, int pageSize = 20)
        {
            var query = _context.Users.AsQueryable();

            // Apply search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Email.Contains(search) || 
                                        (u.DisplayName != null && u.DisplayName.Contains(search)));
            }

            // Apply role filter
            if (!string.IsNullOrEmpty(role) && role != "ALL")
            {
                query = query.Where(u => u.Role == role);
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(status) && status != "ALL")
            {
                query = query.Where(u => u.Status == status);
            }

            var totalRecords = await _context.Users.CountAsync();
            var filteredRecords = await query.CountAsync();

            var users = await query
                .Include(u => u.TrustScoreCache)
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userList = users.Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                DisplayName = u.DisplayName ?? "",
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                Status = u.Status,
                VerifiedBadge = u.VerifiedBadge,
                TrustScore = u.TrustScoreCache?.TrustScore,
                CreatedAt = u.CreatedAt
            }).ToList();

            var viewModel = new UserManagementViewModel
            {
                Users = userList,
                TotalRecords = totalRecords,
                FilteredRecords = filteredRecords
            };

            return View("~/Views/Admin/UserManagement.cshtml", viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(ulong id)
        {
            var user = await _context.Users
                .Include(u => u.TrustScoreCache)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound();

            // Count stats based on role
            var jobsPosted = user.Role == "EMPLOYER" 
                ? await _context.Jobs.CountAsync(j => j.EmployerId == id)
                : 0;
                
            var applicationsSubmitted = user.Role == "JOB_SEEKER"
                ? await _context.Applications.CountAsync(a => a.SeekerId == id)
                : 0;
                
            var reviewsGiven = await _context.Reviews.CountAsync(r => r.FromUserId == id);
            var reviewsReceived = await _context.Reviews.CountAsync(r => r.ToUserId == id);
            
            var averageRating = reviewsReceived > 0
                ? await _context.Reviews
                    .Where(r => r.ToUserId == id)
                    .AverageAsync(r => (decimal)r.Rating)
                : 0;
            
            // Get recent activities from AuditLogs and other sources
            var recentActivities = new List<UserActivity>();
            
            // Get audit logs related to this user
            var auditLogs = await _context.AuditLogs
                .Where(a => a.EntityType == "USER" && a.EntityId == id)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(a => new UserActivity
                {
                    Timestamp = a.CreatedAt,
                    Action = a.Action,
                    Description = $"Hành động: {a.Action}" + (!string.IsNullOrEmpty(a.MetadataJson) ? $" - {a.MetadataJson}" : "")
                })
                .ToListAsync();
            recentActivities.AddRange(auditLogs);
            
            // Add user creation as first activity
            recentActivities.Add(new UserActivity
            {
                Timestamp = user.CreatedAt,
                Action = "USER_REGISTERED",
                Description = "Đăng ký tài khoản"
            });
            
            // Add last login
            if (user.LastLoginAt.HasValue)
            {
                recentActivities.Add(new UserActivity
                {
                    Timestamp = user.LastLoginAt.Value,
                    Action = "USER_LOGIN",
                    Description = $"Đăng nhập từ IP: {user.LastLoginIp ?? "N/A"}"
                });
            }
            
            // Add recent jobs if employer
            if (user.Role == "EMPLOYER")
            {
                var recentJobs = await _context.Jobs
                    .Where(j => j.EmployerId == id)
                    .OrderByDescending(j => j.CreatedAt)
                    .Take(5)
                    .Select(j => new UserActivity
                    {
                        Timestamp = j.CreatedAt,
                        Action = "JOB_POSTED",
                        Description = $"Đăng tin: {j.Title}"
                    })
                    .ToListAsync();
                recentActivities.AddRange(recentJobs);
            }
            
            // Add recent applications if job seeker
            if (user.Role == "JOB_SEEKER")
            {
                var recentApplications = await _context.Applications
                    .Include(a => a.Job)
                    .Where(a => a.SeekerId == id)
                    .OrderByDescending(a => a.AppliedAt)
                    .Take(5)
                    .Select(a => new UserActivity
                    {
                        Timestamp = a.AppliedAt,
                        Action = "APPLICATION_SUBMITTED",
                        Description = $"Ứng tuyển: {a.Job.Title}"
                    })
                    .ToListAsync();
                recentActivities.AddRange(recentApplications);
            }
            
            // Add reports filed by this user
            var reportsFiled = await _context.Reports
                .Where(r => r.ReporterId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new UserActivity
                {
                    Timestamp = r.CreatedAt,
                    Action = "REPORT_FILED",
                    Description = $"Báo cáo: {r.TargetType} #{r.TargetId} - {r.Description}"
                })
                .ToListAsync();
            recentActivities.AddRange(reportsFiled);
            
            // Add reports against this user
            var reportsAgainst = await _context.Reports
                .Where(r => r.TargetType == "USER" && r.TargetId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new UserActivity
                {
                    Timestamp = r.CreatedAt,
                    Action = "REPORT_RECEIVED",
                    Description = $"Nhận báo cáo: {r.Description} - Trạng thái: {r.Status}"
                })
                .ToListAsync();
            recentActivities.AddRange(reportsAgainst);
            
            recentActivities = recentActivities
                .OrderByDescending(a => a.Timestamp)
                .Take(20)
                .ToList();

            var viewModel = new UserDetailViewModel
            {
                UserId = user.Id,
                DisplayName = user.DisplayName ?? "",
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                Status = user.Status,
                VerifiedBadge = user.VerifiedBadge,
                TrustScore = user.TrustScoreCache != null ? (int?)user.TrustScoreCache.TrustScore : null,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                JobsPosted = jobsPosted,
                ApplicationsSubmitted = applicationsSubmitted,
                ReviewsGiven = reviewsGiven,
                ReviewsReceived = reviewsReceived,
                AverageRating = averageRating,
                RecentActivities = recentActivities,
                ReportsFiledByUser = await _context.Reports.CountAsync(r => r.ReporterId == id),
                ReportsAgainstUser = await _context.Reports.CountAsync(r => r.TargetType == "USER" && r.TargetId == id)
            };

            return View("~/Views/Admin/UserDetail.cshtml", viewModel);
        }

        [HttpPost("{id}/Suspend")]
        public async Task<IActionResult> SuspendUser(ulong id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.Status = "SUSPENDED";
            user.UpdatedAt = DateTime.UtcNow;

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã tạm ngưng người dùng";
            return Json(new { success = true });
        }

        [HttpPost("{id}/Activate")]
        public async Task<IActionResult> ActivateUser(ulong id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.Status = "ACTIVE";
            user.UpdatedAt = DateTime.UtcNow;

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã kích hoạt người dùng";
            return Json(new { success = true });
        }
    }
}
