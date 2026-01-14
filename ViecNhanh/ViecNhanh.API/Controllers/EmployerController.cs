using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.API.ViewModels.Dashboard;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class EmployerController : Controller
    {
        private readonly AppDbContext _context;

        public EmployerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Get employer profile
            var employerProfile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (employerProfile == null)
            {
                TempData["ErrorMessage"] = "Vui lòng hoàn thiện hồ sơ doanh nghiệp trước";
                return RedirectToAction("Index", "Profile", new { area = "Employer" });
            }

            // Get active jobs
            var activeJobs = await _context.Jobs
                .Where(j => j.EmployerId == userId && j.Status == "OPEN")
                .Include(j => j.Applications)
                .OrderByDescending(j => j.CreatedAt)
                .Take(10)
                .ToListAsync();

            var jobSummaries = activeJobs.Select(j => new JobSummaryViewModel
            {
                Id = j.Id,
                Title = j.Title,
                Status = j.Status,
                PositionsAvailable = j.PositionsAvailable,
                PositionsFilled = j.PositionsFilled,
                ApplicationsCount = j.Applications.Count,
                PendingApplicationsCount = j.Applications.Count(a => a.Status == "PENDING"),
                CreatedAt = j.CreatedAt,
                ExpiresAt = j.ExpiresAt
            }).ToList();

            // Get recent applications (last 10)
            var recentApplications = await _context.Applications
                .Where(a => a.Job.EmployerId == userId)
                .Include(a => a.Job)
                .Include(a => a.Seeker)
                .OrderByDescending(a => a.AppliedAt)
                .Take(10)
                .ToListAsync();

            var seekerIds = recentApplications.Select(a => a.SeekerId).Distinct().ToList();
            var seekerProfiles = await _context.JobSeekerProfiles
                .Where(jsp => seekerIds.Contains(jsp.UserId))
                .ToDictionaryAsync(jsp => jsp.UserId);

            var applicationCards = recentApplications.Select(a =>
            {
                var profile = seekerProfiles.GetValueOrDefault(a.SeekerId);
                return new ApplicationCardViewModel
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = a.Job.Title,
                    EmployerName = employerProfile.BusinessName,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    TimeAgo = GetTimeAgo(a.AppliedAt)
                };
            }).ToList();

            // Get subscription
            var subscription = await _context.Subscriptions
                .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                .Include(s => s.Plan)
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync();

            SubscriptionInfoViewModel? subscriptionInfo = null;
            if (subscription != null)
            {
                // Get usage stats
                var usage = await _context.SubscriptionUsages
                    .Where(su => su.SubscriptionId == subscription.Id)
                    .ToListAsync();

                subscriptionInfo = new SubscriptionInfoViewModel
                {
                    PlanId = subscription.PlanId,
                    PlanName = subscription.Plan?.Name ?? "N/A",
                    ExpiresAt = subscription.EndAt,
                    IsActive = subscription.Status == "ACTIVE",
                    FeatureUsage = new Dictionary<string, UsageInfoViewModel>()
                };

                // TODO: Get feature limits from plan_features and calculate usage
            }

            // Get stats
            var today = DateTime.UtcNow.Date;
            var stats = new DashboardStatsViewModel
            {
                PendingApplications = await _context.Applications
                    .CountAsync(a => a.Job.EmployerId == userId && a.Status == "PENDING"),
                AcceptedApplications = await _context.Applications
                    .CountAsync(a => a.Job.EmployerId == userId && a.Status == "ACCEPTED"),
                CompletedJobs = await _context.Applications
                    .CountAsync(a => a.Job.EmployerId == userId && a.Status == "COMPLETED"),
                TotalApplications = await _context.Applications
                    .CountAsync(a => a.Job.EmployerId == userId)
            };

            // Get chart data - Applications trend (last 7 days)
            var applicationsTrend = new List<ChartDataPoint>();
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var count = await _context.Applications
                    .CountAsync(a => a.Job.EmployerId == userId && 
                                    a.AppliedAt.Date == date);
                applicationsTrend.Add(new ChartDataPoint
                {
                    Label = date.ToString("dd/MM"),
                    Value = count
                });
            }

            // Application status distribution
            var statusDistribution = await _context.Applications
                .Where(a => a.Job.EmployerId == userId)
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var chartData = new ChartDataViewModel
            {
                ApplicationsTrend = applicationsTrend,
                ApplicationStatusDistribution = statusDistribution
            };

            var viewModel = new EmployerDashboardViewModel
            {
                Profile = new EmployerProfileSummary
                {
                    Id = userId,
                    BusinessName = employerProfile.BusinessName,
                    BusinessType = employerProfile.BusinessType,
                    VerificationStatus = employerProfile.VerificationStatus
                },
                ActiveJobs = jobSummaries,
                RecentApplications = applicationCards,
                Subscription = subscriptionInfo,
                Stats = stats,
                ChartData = chartData
            };

            return View("Dashboard", viewModel);
        }

        [HttpGet("Applicant/{applicantId}")]
        public async Task<IActionResult> ViewApplicant(ulong applicantId, ulong? applicationId = null)
        {
            var employerId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Get applicant basic info
            var applicant = await _context.Users
                .Include(u => u.TrustScoreCache)
                .Include(u => u.JobSeekerSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(u => u.Id == applicantId && u.Role == "JOB_SEEKER");

            if (applicant == null)
                return NotFound("Không tìm thấy ứng viên");

            var trustCache = applicant.TrustScoreCache;

            var viewModel = new ApplicantProfileViewModel
            {
                ApplicantId = applicant.Id,
                DisplayName = applicant.DisplayName ?? "N/A",
                Email = applicant.Email,
                Phone = applicant.Phone,
                AvatarUrl = applicant.AvatarUrl,
                DateOfBirth = null, // Not in User entity
                City = null, // Not in User entity
                District = null, // Not in User entity
                IsVerified = applicant.VerifiedBadge,
                TrustScore = trustCache != null ? (int)trustCache.TrustScore : 0,
                TrustLevel = trustCache?.TrustLevel ?? "UNRATED",
                TotalReviews = trustCache?.TotalReviews ?? 0,
                AverageRating = trustCache?.AverageRating,
                CompletedJobs = (int)(trustCache?.CompletedJobs ?? 0),
                CancelledJobs = (int)(trustCache?.CancelledJobs ?? 0),
                CompletionRate = trustCache != null && trustCache.CompletedJobs > 0 
                    ? (decimal)trustCache.CompletedJobs / (trustCache.CompletedJobs + trustCache.CancelledJobs) * 100 
                    : 0,
                Skills = applicant.JobSeekerSkills.Select(js => new ApplicantSkillModel
                {
                    SkillName = js.Skill.Name,
                    Level = js.Level switch
                    {
                        1 => "BEGINNER",
                        2 => "INTERMEDIATE", 
                        3 => "ADVANCED",
                        4 => "EXPERT",
                        _ => "BEGINNER"
                    },
                    AddedAt = js.CreatedAt
                }).OrderByDescending(s => s.AddedAt).ToList()
            };

            // Get application context if provided
            if (applicationId.HasValue)
            {
                var application = await _context.Applications
                    .Include(a => a.Job)
                    .FirstOrDefaultAsync(a => a.Id == applicationId.Value && 
                                             a.SeekerId == applicantId && 
                                             a.Job.EmployerId == employerId);

                if (application != null)
                {
                    viewModel.ApplicationId = application.Id;
                    viewModel.ApplicationStatus = application.Status;
                    viewModel.SeekerNote = application.SeekerNote;
                    viewModel.AppliedAt = application.AppliedAt;
                }
            }

            // Get work history (completed jobs)
            var workHistory = await _context.Applications
                .Where(a => a.SeekerId == applicantId && a.Status == "COMPLETED")
                .Include(a => a.Job)
                    .ThenInclude(j => j.Employer)
                .OrderByDescending(a => a.CompletedAt)
                .Take(10)
                .ToListAsync();

            foreach (var work in workHistory)
            {
                var employerProfile = await _context.EmployerProfiles
                    .FirstOrDefaultAsync(ep => ep.UserId == work.Job.EmployerId);

                // Check if this job was reviewed by employer
                var review = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.JobId == work.JobId && 
                                             r.FromUserId == work.Job.EmployerId && 
                                             r.ToUserId == applicantId);

                viewModel.WorkHistory.Add(new WorkHistoryModel
                {
                    JobId = work.JobId,
                    JobTitle = work.Job.Title,
                    EmployerName = employerProfile?.BusinessName ?? work.Job.Employer.DisplayName ?? "N/A",
                    CompletedAt = work.CompletedAt ?? DateTime.UtcNow,
                    SalaryEarned = work.Job.SalaryMax ?? work.Job.SalaryMin,
                    WasReviewed = review != null,
                    EmployerRating = review?.Rating
                });
            }

            // Get reviews from other employers
            var reviews = await _context.Reviews
                .Where(r => r.ToUserId == applicantId)
                .Include(r => r.Job)
                .Include(r => r.FromUser)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToListAsync();

            foreach (var review in reviews)
            {
                var employerProfile = await _context.EmployerProfiles
                    .FirstOrDefaultAsync(ep => ep.UserId == review.FromUserId);

                viewModel.Reviews.Add(new ApplicantReviewModel
                {
                    JobId = review.JobId,
                    JobTitle = review.Job.Title,
                    EmployerName = employerProfile?.BusinessName ?? review.FromUser.DisplayName ?? "N/A",
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt
                });
            }

            return View("Employer/JobDetail", viewModel);
        }

        [HttpGet("Analytics")]
        public async Task<IActionResult> Analytics(string period = "30days")
        {
            var employerId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Calculate date range based on period
            var endDate = DateTime.UtcNow;
            var startDate = period switch
            {
                "7days" => endDate.AddDays(-7),
                "90days" => endDate.AddDays(-90),
                "1year" => endDate.AddYears(-1),
                _ => endDate.AddDays(-30) // default 30days
            };

            var viewModel = new EmployerAnalyticsViewModel
            {
                Period = period,
                StartDate = startDate,
                EndDate = endDate
            };

            // Key Metrics
            var totalJobs = await _context.Jobs
                .Where(j => j.EmployerId == employerId && j.CreatedAt >= startDate)
                .CountAsync();

            var activeJobs = await _context.Jobs
                .Where(j => j.EmployerId == employerId && j.Status == "OPEN")
                .CountAsync();

            var applications = await _context.Applications
                .Where(a => a.Job.EmployerId == employerId && a.AppliedAt >= startDate)
                .ToListAsync();

            var acceptedApplications = applications.Count(a => a.Status == "ACCEPTED");

            viewModel.TotalJobsPosted = totalJobs;
            viewModel.ActiveJobs = activeJobs;
            viewModel.TotalApplications = applications.Count;
            viewModel.AcceptedApplications = acceptedApplications;
            viewModel.AcceptanceRate = applications.Count > 0 
                ? (decimal)acceptedApplications / applications.Count * 100 
                : 0;

            // Calculate average response time
            var respondedApplications = applications
                .Where(a => a.UpdatedAt > a.AppliedAt && (a.Status == "ACCEPTED" || a.Status == "REJECTED"))
                .ToList();

            if (respondedApplications.Any())
            {
                var avgResponseTime = respondedApplications.Average(a => (a.UpdatedAt - a.AppliedAt).TotalHours);
                viewModel.AverageResponseTime = (decimal)avgResponseTime;
            }

            // Trending metrics (compare to previous period)
            var previousStartDate = startDate.AddDays(-(endDate - startDate).TotalDays);
            var previousApplications = await _context.Applications
                .Where(a => a.Job.EmployerId == employerId && 
                           a.AppliedAt >= previousStartDate && 
                           a.AppliedAt < startDate)
                .CountAsync();

            if (previousApplications > 0)
            {
                viewModel.ApplicationsTrend = ((decimal)applications.Count - previousApplications) / previousApplications * 100;
            }

            // Applications Over Time (daily grouping)
            viewModel.ApplicationsOverTime = applications
                .GroupBy(a => a.AppliedAt.Date)
                .Select(g => new ChartDataPoint
                {
                    Label = g.Key.ToString("dd/MM"),
                    Value = g.Count(),
                    Date = g.Key
                })
                .OrderBy(x => x.Date)
                .ToList();

            // Applications by Status
            var statusGroups = applications.GroupBy(a => a.Status).ToList();
            var statusColors = new Dictionary<string, string>
            {
                { "PENDING", "#f59e0b" },
                { "ACCEPTED", "#10b981" },
                { "REJECTED", "#ef4444" },
                { "CANCELLED", "#6b7280" },
                { "COMPLETED", "#3b82f6" }
            };

            viewModel.ApplicationsByStatus = statusGroups.Select(g => new CategoryCount
            {
                Category = g.Key,
                Count = g.Count(),
                Percentage = (decimal)g.Count() / applications.Count * 100,
                Color = statusColors.GetValueOrDefault(g.Key, "#6b7280")
            }).ToList();

            // Top Performing Jobs
            var jobPerformance = await _context.Jobs
                .Where(j => j.EmployerId == employerId && j.CreatedAt >= startDate)
                .Select(j => new
                {
                    Job = j,
                    ApplicationCount = j.Applications.Count
                })
                .OrderByDescending(x => x.ApplicationCount)
                .Take(5)
                .ToListAsync();

            viewModel.TopPerformingJobs = jobPerformance.Select(jp => new CategoryCount
            {
                Category = jp.Job.Title,
                Count = jp.ApplicationCount,
                Percentage = applications.Count > 0 ? (decimal)jp.ApplicationCount / applications.Count * 100 : 0
            }).ToList();

            // Best performing job
            var bestJob = jobPerformance.FirstOrDefault();
            if (bestJob != null)
            {
                viewModel.BestPerformingJob = new JobPerformanceModel
                {
                    JobId = bestJob.Job.Id,
                    JobTitle = bestJob.Job.Title,
                    ApplicationCount = bestJob.ApplicationCount,
                    ViewCount = 0, // Not tracked
                    ConversionRate = 0 // Would need view tracking
                };
            }

            // Additional stats
            viewModel.UniqueApplicants = applications.Select(a => a.SeekerId).Distinct().Count();
            viewModel.CompletedJobs = await _context.Jobs
                .Where(j => j.EmployerId == employerId && j.Status == "CLOSED")
                .CountAsync();

            viewModel.TotalSpent = await _context.BillingOrders
                .Where(b => b.UserId == employerId && b.Status == "COMPLETED")
                .SumAsync(b => (decimal?)b.FinalAmountVnd) ?? 0;

            return View("Employer/Analytics", viewModel);
        }

        private string GetTimeAgo(DateTime date)
        {
            var timeSpan = DateTime.UtcNow - date;
            if (timeSpan.TotalDays >= 30)
                return $"{(int)(timeSpan.TotalDays / 30)} tháng trước";
            if (timeSpan.TotalDays >= 1)
                return $"{(int)timeSpan.TotalDays} ngày trước";
            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours} giờ trước";
            if (timeSpan.TotalMinutes >= 1)
                return $"{(int)timeSpan.TotalMinutes} phút trước";
            return "Vừa xong";
        }
    }
}
