using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Applications;
using ViecNhanh.API.ViewModels.Jobs;
using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Route("Jobs")]
    public class JobsMvcController : Controller
    {
        private readonly AppDbContext _context;

        public JobsMvcController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] JobSearchViewModel model)
        {
            var query = _context.Jobs
                .Where(j => j.Status == "OPEN")
                .Include(j => j.Employer)
                .Include(j => j.Category)
                .AsQueryable();

            // Load employer profiles separately for verified filter
            var employerIds = await query.Select(j => j.EmployerId).Distinct().ToListAsync();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            // Apply filters
            if (!string.IsNullOrEmpty(model.Keyword))
            {
                query = query.Where(j => j.Title.Contains(model.Keyword) || j.Description.Contains(model.Keyword));
            }

            if (model.CategoryId.HasValue)
            {
                query = query.Where(j => j.CategoryId == model.CategoryId.Value);
            }

            if (model.IsFlashJob.HasValue && model.IsFlashJob.Value)
            {
                query = query.Where(j => j.IsFlashJob == true && (!j.FlashDeadlineAt.HasValue || j.FlashDeadlineAt.Value > DateTime.UtcNow));
            }

            if (model.VerifiedOnly.HasValue && model.VerifiedOnly.Value)
            {
                var verifiedEmployerIds = employerProfiles
                    .Where(ep => ep.Value.VerificationStatus == "APPROVED")
                    .Select(ep => ep.Key)
                    .ToList();
                query = query.Where(j => verifiedEmployerIds.Contains(j.EmployerId));
            }

            if (!string.IsNullOrEmpty(model.JobType))
            {
                query = query.Where(j => j.JobType == model.JobType);
            }

            if (model.MinSalary.HasValue)
            {
                query = query.Where(j => j.SalaryMax >= model.MinSalary.Value || j.SalaryMin >= model.MinSalary.Value);
            }

            if (model.MaxSalary.HasValue)
            {
                query = query.Where(j => j.SalaryMin <= model.MaxSalary.Value);
            }

            // Spatial search (if location provided)
            if (model.Latitude.HasValue && model.Longitude.HasValue)
            {
                // Note: This requires spatial query - simplified for now
                // In production, use ST_Distance_Sphere or similar
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination
            var jobs = await query
                .OrderByDescending(j => j.CreatedAt)
                .Skip((model.CurrentPage - 1) * model.PageSize)
                .Take(model.PageSize)
                .ToListAsync();

            // Reload employer profiles for result set
            var resultEmployerIds = jobs.Select(j => j.EmployerId).Distinct().ToList();
            var resultEmployerProfiles = await _context.EmployerProfiles
                .Where(ep => resultEmployerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            // Map to ViewModels
            var jobCards = jobs.Select(j =>
            {
                var profile = resultEmployerProfiles.GetValueOrDefault(j.EmployerId);
                return new JobCardViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    ShortDescription = j.Description.Length > 150 ? j.Description.Substring(0, 150) + "..." : j.Description,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    SalaryDisplay = FormatSalary(j.SalaryMin, j.SalaryMax),
                    PositionsAvailable = j.PositionsAvailable,
                    PositionsFilled = j.PositionsFilled,
                    IsFlashJob = j.IsFlashJob,
                    EmployerVerified = profile?.VerificationStatus == "APPROVED",
                    EmployerName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
                    CreatedAt = j.CreatedAt,
                    TimeAgo = GetTimeAgo(j.CreatedAt)
                };
            }).ToList();

            model.Jobs = jobCards;
            model.TotalCount = totalCount;
            model.TotalPages = (int)Math.Ceiling((double)totalCount / model.PageSize);
            model.Categories = await _context.JobCategories.OrderBy(c => c.Name).ToListAsync();

            return View("~/Views/Jobs/Search.cshtml", model);
        }

        //[HttpGet("Details/{id}")]
        //public async Task<IActionResult> Details(ulong id)
        //{
        //    var job = await _context.Jobs
        //        .Include(j => j.Employer)
        //        .Include(j => j.Category)
        //        .Include(j => j.JobRequiredSkills)
        //        .ThenInclude(jrs => jrs.Skill)
        //        .Include(j => j.JobMedia)
        //        .FirstOrDefaultAsync(j => j.Id == id);

        //    if (job == null || job.Status != "OPEN")
        //    {
        //        return NotFound();
        //    }

        //    var employerProfile = await _context.EmployerProfiles
        //        .FirstOrDefaultAsync(ep => ep.UserId == job.EmployerId);

        //    var employerTrustScore = await _context.TrustScoreCaches
        //        .FirstOrDefaultAsync(t => t.UserId == job.EmployerId);

        //    var viewModel = new JobDetailsViewModel
        //    {
        //        Id = job.Id,
        //        Title = job.Title,
        //        Description = job.Description,
        //        JobType = job.JobType ?? "",
        //        SalaryMin = job.SalaryMin,
        //        SalaryMax = job.SalaryMax,
        //        SalaryDisplay = FormatSalary(job.SalaryMin, job.SalaryMax),
        //        PositionsAvailable = job.PositionsAvailable,
        //        PositionsFilled = job.PositionsFilled,
        //        IsFlashJob = job.IsFlashJob,
        //        FlashDeadlineAt = job.FlashDeadlineAt,
        //        ShiftStart = job.ShiftStart,
        //        ShiftEnd = job.ShiftEnd,
        //        CreatedAt = job.CreatedAt,
        //        TimeAgo = GetTimeAgo(job.CreatedAt),
        //        EmployerId = job.EmployerId,
        //        EmployerName = employerProfile?.BusinessName ?? job.Employer.DisplayName ?? "N/A",
        //        EmployerAvatar = job.Employer.AvatarUrl,
        //        EmployerVerified = employerProfile?.VerificationStatus == "APPROVED",
        //        EmployerTrustScore = employerTrustScore,
        //        RequiredSkills = job.JobRequiredSkills.Select(jrs => jrs.Skill).ToList(),
        //        Media = job.JobMedia.ToList()
        //    };

        //    // Get similar jobs
        //    var similarJobs = await _context.Jobs
        //        .Where(j => j.Status == "OPEN" && j.Id != id && j.CategoryId == job.CategoryId)
        //        .Include(j => j.Employer)
        //        .OrderByDescending(j => j.CreatedAt)
        //        .Take(4)
        //        .ToListAsync();

        //    var similarEmployerIds = similarJobs.Select(j => j.EmployerId).Distinct().ToList();
        //    var similarEmployerProfiles = await _context.EmployerProfiles
        //        .Where(ep => similarEmployerIds.Contains(ep.UserId))
        //        .ToDictionaryAsync(ep => ep.UserId);

        //    viewModel.SimilarJobs = similarJobs.Select(j => 
        //    {
        //        var profile = similarEmployerProfiles.GetValueOrDefault(j.EmployerId);
        //        return new JobCardViewModel
        //        {
        //            Id = j.Id,
        //            Title = j.Title,
        //            ShortDescription = j.Description.Length > 150 ? j.Description.Substring(0, 150) + "..." : j.Description,
        //            SalaryMin = j.SalaryMin,
        //            SalaryMax = j.SalaryMax,
        //            SalaryDisplay = FormatSalary(j.SalaryMin, j.SalaryMax),
        //            PositionsAvailable = j.PositionsAvailable,
        //            PositionsFilled = j.PositionsFilled,
        //            IsFlashJob = j.IsFlashJob,
        //            EmployerVerified = profile?.VerificationStatus == "APPROVED",
        //            EmployerName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
        //            CreatedAt = j.CreatedAt,
        //            TimeAgo = GetTimeAgo(j.CreatedAt)
        //        };
        //    }).ToList();

        //    // Enhanced features for logged-in users
        //    if (User.Identity?.IsAuthenticated == true)
        //    {
        //        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        //        // Check if user has applied
        //        viewModel.HasApplied = await _context.Applications
        //            .AnyAsync(a => a.JobId == id && a.SeekerId == userId);

        //        // Calculate skill match percentage
        //        var userSkills = await _context.JobSeekerSkills
        //            .Where(js => js.UserId == userId)
        //            .Select(js => js.SkillId)
        //            .ToListAsync();

        //        var requiredSkillIds = job.JobRequiredSkills.Select(jrs => jrs.SkillId).ToList();

        //        if (requiredSkillIds.Any() && userSkills.Any())
        //        {
        //            var matchingSkills = userSkills.Intersect(requiredSkillIds).Count();
        //            viewModel.SkillMatchPercentage = (int)((double)matchingSkills / requiredSkillIds.Count * 100);
        //        }
        //        else if (requiredSkillIds.Any())
        //        {
        //            viewModel.SkillMatchPercentage = 0;
        //        }

        //        // Check if job is saved
        //        viewModel.IsSaved = await _context.SavedJobs
        //            .AnyAsync(sj => sj.UserId == userId && sj.JobId == id);

        //        // TODO: Calculate estimated commute time (Google Maps Distance Matrix API)
        //        // viewModel.EstimatedCommute = await CalculateCommuteTime(...);
        //    }

        //    return View("~/Views/Jobs/Details.cshtml", viewModel);
        //}
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(ulong id)
        {
            // 1️⃣ Load job chính (KHÔNG include collection)
            var job = await _context.Jobs
                .AsNoTracking()
                .Include(j => j.Employer)
                .Include(j => j.Category)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null || job.Status != "OPEN")
                return NotFound();

            // 2️⃣ Load skills riêng
            var requiredSkills = await _context.JobRequiredSkills
                .AsNoTracking()
                .Where(x => x.JobId == id)
                .Include(x => x.Skill)
                .Select(x => x.Skill)
                .ToListAsync();

            // 3️⃣ Load media riêng
            var media = await _context.JobMedia
                .AsNoTracking()
                .Where(x => x.JobId == id)
                .ToListAsync();

            // 4️⃣ Employer profile + trust score
            var employerProfileTask = _context.EmployerProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(ep => ep.UserId == job.EmployerId);

            var employerTrustScoreTask = _context.TrustScoreCaches
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserId == job.EmployerId);

            await Task.WhenAll(employerProfileTask, employerTrustScoreTask);

            //var employerProfile = employerProfileTask.Result;
            //var employerTrustScore = employerTrustScoreTask.Result;
            var employerProfile = await _context.EmployerProfiles
    .AsNoTracking()
    .FirstOrDefaultAsync(ep => ep.UserId == job.EmployerId);

            var employerTrustScore = await _context.TrustScoreCaches
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.UserId == job.EmployerId);

            // 5️⃣ Build ViewModel (KHÔNG dùng navigation collection)
            var viewModel = new JobDetailsViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                JobType = job.JobType ?? "",
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                SalaryDisplay = FormatSalary(job.SalaryMin, job.SalaryMax),
                PositionsAvailable = job.PositionsAvailable,
                PositionsFilled = job.PositionsFilled,
                IsFlashJob = job.IsFlashJob,
                FlashDeadlineAt = job.FlashDeadlineAt,
                ShiftStart = job.ShiftStart,
                ShiftEnd = job.ShiftEnd,
                CreatedAt = job.CreatedAt,
                TimeAgo = GetTimeAgo(job.CreatedAt),
                EmployerId = job.EmployerId,
                EmployerName = employerProfile?.BusinessName ?? job.Employer.DisplayName ?? "N/A",
                EmployerAvatar = job.Employer.AvatarUrl,
                EmployerVerified = employerProfile?.VerificationStatus == "APPROVED",
                EmployerTrustScore = employerTrustScore,
                RequiredSkills = requiredSkills,
                Media = media
            };

            // 6️⃣ Similar jobs (query gọn)
            var similarJobs = await _context.Jobs
                .AsNoTracking()
                .Where(j => j.Status == "OPEN" && j.Id != id && j.CategoryId == job.CategoryId)
                .Include(j => j.Employer)
                .OrderByDescending(j => j.CreatedAt)
                .Take(4)
                .ToListAsync();

            var employerIds = similarJobs.Select(j => j.EmployerId).Distinct().ToList();

            var employerProfiles = await _context.EmployerProfiles
                .AsNoTracking()
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            viewModel.SimilarJobs = similarJobs.Select(j =>
            {
                var profile = employerProfiles.GetValueOrDefault(j.EmployerId);
                return new JobCardViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    ShortDescription = j.Description.Length > 150
                        ? j.Description[..150] + "..."
                        : j.Description,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    SalaryDisplay = FormatSalary(j.SalaryMin, j.SalaryMax),
                    PositionsAvailable = j.PositionsAvailable,
                    PositionsFilled = j.PositionsFilled,
                    IsFlashJob = j.IsFlashJob,
                    EmployerVerified = profile?.VerificationStatus == "APPROVED",
                    EmployerName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
                    CreatedAt = j.CreatedAt,
                    TimeAgo = GetTimeAgo(j.CreatedAt)
                };
            }).ToList();

            // 7️⃣ Enhanced features cho user đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                viewModel.HasApplied = await _context.Applications
                    .AsNoTracking()
                    .AnyAsync(a => a.JobId == id && a.SeekerId == userId);

                var userSkills = await _context.JobSeekerSkills
                    .AsNoTracking()
                    .Where(js => js.UserId == userId)
                    .Select(js => js.SkillId)
                    .ToListAsync();

                var requiredSkillIds = requiredSkills.Select(s => s.Id).ToList();

                if (requiredSkillIds.Any() && userSkills.Any())
                {
                    var match = userSkills.Intersect(requiredSkillIds).Count();
                    viewModel.SkillMatchPercentage =
                        (int)((double)match / requiredSkillIds.Count * 100);
                }

                viewModel.IsSaved = await _context.SavedJobs
                    .AsNoTracking()
                    .AnyAsync(sj => sj.UserId == userId && sj.JobId == id);
            }

            return View("~/Views/Jobs/Details.cshtml", viewModel);
        }



        [HttpGet("Details/{id}/QuickApply")]
        [Authorize]
        public async Task<IActionResult> QuickApplyData(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var job = await _context.Jobs
                .Include(j => j.Employer)
                .ThenInclude(e => e.EmployerProfileUser)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                return NotFound();

            var user = await _context.Users
                .Include(u => u.JobSeekerSkills)
                .ThenInclude(js => js.Skill)
                .Include(u => u.TrustScoreCache)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            var employerProfile = job.Employer.EmployerProfileUser;

            var viewModel = new QuickApplyViewModel
            {
                JobId = job.Id,
                JobTitle = job.Title,
                EmployerName = employerProfile?.BusinessName ?? job.Employer.DisplayName ?? "N/A",
                UserProfile = new UserProfileSummaryViewModel
                {
                    DisplayName = user.DisplayName ?? "",
                    Email = user.Email,
                    Phone = user.Phone,
                    AvatarUrl = user.AvatarUrl,
                    IsVerified = user.VerifiedBadge,
                    TrustScore = user.TrustScoreCache?.TrustScore,
                    Skills = user.JobSeekerSkills.Select(js => js.Skill.Name).ToList()
                }
            };

            return PartialView("_QuickApplyModal", viewModel);
        }

        private string FormatSalary(decimal? min, decimal? max)
        {
            if (!min.HasValue && !max.HasValue) return "Thỏa thuận";
            if (min.HasValue && max.HasValue)
                return $"{min.Value:N0} - {max.Value:N0} VND";
            if (min.HasValue)
                return $"Từ {min.Value:N0} VND";
            return $"Đến {max.Value:N0} VND";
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

        [HttpGet("Saved")]
        [Authorize]
        public async Task<IActionResult> Saved()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var savedJobs = await _context.SavedJobs
                .Where(sj => sj.UserId == userId)
                .Include(sj => sj.Job)
                .ThenInclude(j => j.Employer)
                .Include(sj => sj.Job)
                .ThenInclude(j => j.Category)
                .OrderByDescending(sj => sj.CreatedAt)
                .ToListAsync();

            var employerIds = savedJobs.Select(sj => sj.Job.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var viewModel = new SavedJobsViewModel
            {
                SavedJobs = savedJobs.Select(sj =>
                {
                    var profile = employerProfiles.GetValueOrDefault(sj.Job.EmployerId);
                    return new JobCardViewModel
                    {
                        Id = sj.Job.Id,
                        Title = sj.Job.Title,
                        ShortDescription = sj.Job.Description.Length > 150 ? sj.Job.Description.Substring(0, 150) + "..." : sj.Job.Description,
                        SalaryMin = sj.Job.SalaryMin,
                        SalaryMax = sj.Job.SalaryMax,
                        SalaryDisplay = FormatSalary(sj.Job.SalaryMin, sj.Job.SalaryMax),
                        PositionsAvailable = sj.Job.PositionsAvailable,
                        PositionsFilled = sj.Job.PositionsFilled,
                        IsFlashJob = sj.Job.IsFlashJob,
                        EmployerVerified = profile?.VerificationStatus == "APPROVED",
                        EmployerName = profile?.BusinessName ?? sj.Job.Employer.DisplayName ?? "N/A",
                        CreatedAt = sj.Job.CreatedAt,
                        TimeAgo = GetTimeAgo(sj.Job.CreatedAt)
                    };
                }).ToList(),
                TotalCount = savedJobs.Count
            };

            return View("~/Views/Jobs/Saved.cshtml", viewModel);
        }

        [HttpPost("ToggleSave/{jobId}")]
        [Authorize]
        public async Task<IActionResult> ToggleSave(ulong jobId)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var existing = await _context.SavedJobs
                .FirstOrDefaultAsync(sj => sj.UserId == userId && sj.JobId == jobId);

            if (existing != null)
            {
                _context.SavedJobs.Remove(existing);
                await _context.SaveChangesAsync();
                return Json(new { saved = false, message = "Đã bỏ lưu việc làm" });
            }
            else
            {
                var savedJob = new Domain.Entities.SavedJob
                {
                    UserId = userId,
                    JobId = jobId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.SavedJobs.Add(savedJob);
                await _context.SaveChangesAsync();
                return Json(new { saved = true, message = "Đã lưu việc làm" });
            }
        }

        [HttpGet("Recommended")]
        [Authorize]
        public async Task<IActionResult> Recommended()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .Include(u => u.JobSeekerSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            var userSkills = user.JobSeekerSkills.Select(js => js.SkillId).ToList();
            var userSkillNames = user.JobSeekerSkills.Select(js => js.Skill.Name).ToList();

            var viewModel = new RecommendedJobsViewModel
            {
                UserName = user.DisplayName,
                UserSkills = userSkillNames,
                PreferredLocation = "Hồ Chí Minh", // Simplified - could be from user profile
                PreferredJobType = user.JobSeekerSkills.FirstOrDefault()?.Skill.Name // Simplified
            };

            // 1. FEATURED JOBS - Flash jobs from verified employers
            var featuredJobs = await _context.Jobs
                .Where(j => j.Status == "OPEN" &&
                           j.IsFlashJob &&
                           (!j.FlashDeadlineAt.HasValue || j.FlashDeadlineAt.Value > DateTime.UtcNow))
                .Include(j => j.Employer)
                    .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.JobRequiredSkills)
                    .ThenInclude(jrs => jrs.Skill)
                .Include(j => j.Applications)
                .OrderByDescending(j => j.CreatedAt)
                .Take(6)
                .ToListAsync();

            var featuredEmployerIds = featuredJobs.Select(j => j.EmployerId).ToList();
            var featuredTrustScores = await _context.TrustScoreCaches
                .Where(ts => featuredEmployerIds.Contains(ts.UserId))
                .ToDictionaryAsync(ts => ts.UserId, ts => (int)ts.TrustScore);

            viewModel.FeaturedJobs = MapToRecommendedJobs(featuredJobs, userSkills, null, null, featuredTrustScores, "Việc làm nổi bật - Flash Job");

            // 2. SKILL MATCH JOBS - Jobs matching user skills
            var skillMatchJobs = await _context.Jobs
                .Where(j => j.Status == "OPEN" &&
                           j.JobRequiredSkills.Any(jrs => userSkills.Contains(jrs.SkillId)))
                .Include(j => j.Employer)
                    .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.JobRequiredSkills)
                    .ThenInclude(jrs => jrs.Skill)
                .Include(j => j.Applications)
                .OrderByDescending(j => j.CreatedAt)
                .Take(10)
                .ToListAsync();

            var skillMatchEmployerIds = skillMatchJobs.Select(j => j.EmployerId).ToList();
            var skillMatchTrustScores = await _context.TrustScoreCaches
                .Where(ts => skillMatchEmployerIds.Contains(ts.UserId))
                .ToDictionaryAsync(ts => ts.UserId, ts => (int)ts.TrustScore);

            viewModel.SkillMatchJobs = MapToRecommendedJobs(skillMatchJobs, userSkills, null, null, skillMatchTrustScores, "Phù hợp kỹ năng");

            // 3. LOCATION MATCH JOBS - Simplified location-based recommendations
            var locationMatchJobs = await _context.Jobs
                .Where(j => j.Status == "OPEN" && !string.IsNullOrEmpty(j.AddressText))
                .Include(j => j.Employer)
                    .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.JobRequiredSkills)
                    .ThenInclude(jrs => jrs.Skill)
                .Include(j => j.Applications)
                .OrderByDescending(j => j.CreatedAt)
                .Take(8)
                .ToListAsync();

            var locationEmployerIds = locationMatchJobs.Select(j => j.EmployerId).ToList();
            var locationTrustScores = await _context.TrustScoreCaches
                .Where(ts => locationEmployerIds.Contains(ts.UserId))
                .ToDictionaryAsync(ts => ts.UserId, ts => (int)ts.TrustScore);

            viewModel.LocationMatchJobs = MapToRecommendedJobs(locationMatchJobs, userSkills, null, null, locationTrustScores, "Gần bạn");

            // 4. RECENT VIEWED JOBS - Based on job views (simplified - using saved jobs as proxy)
            var recentViewedJobs = await _context.SavedJobs
                .Where(sj => sj.UserId == userId)
                .Include(sj => sj.Job)
                    .ThenInclude(j => j.Employer)
                        .ThenInclude(e => e.EmployerProfileUser)
                .Include(sj => sj.Job)
                    .ThenInclude(j => j.JobRequiredSkills)
                        .ThenInclude(jrs => jrs.Skill)
                .Include(sj => sj.Job)
                    .ThenInclude(j => j.Applications)
                .OrderByDescending(sj => sj.CreatedAt)
                .Take(5)
                .Select(sj => sj.Job)
                .ToListAsync();

            var recentEmployerIds = recentViewedJobs.Select(j => j.EmployerId).ToList();
            var recentTrustScores = await _context.TrustScoreCaches
                .Where(ts => recentEmployerIds.Contains(ts.UserId))
                .ToDictionaryAsync(ts => ts.UserId, ts => (int)ts.TrustScore);

            viewModel.RecentViewedJobs = MapToRecommendedJobs(recentViewedJobs, userSkills, null, null, recentTrustScores, "Đã xem gần đây");

            return View("~/Views/Jobs/Recommended.cshtml", viewModel);
        }

        private List<RecommendedJobModel> MapToRecommendedJobs(
            List<Job> jobs,
            List<ulong> userSkills,
            decimal? userLat,
            decimal? userLon,
            Dictionary<ulong, int> trustScores,
            string matchReason)
        {
            return jobs.Select(j =>
            {
                var profile = j.Employer.EmployerProfileUser;
                var requiredSkillIds = j.JobRequiredSkills.Select(jrs => jrs.SkillId).ToList();
                var matchingSkills = userSkills.Intersect(requiredSkillIds).ToList();
                var skillMatchPercentage = requiredSkillIds.Any()
                    ? (int)((double)matchingSkills.Count / requiredSkillIds.Count * 100)
                    : 0;

                // Distance calculation removed (requires geo coordinates on User and Job entities)

                return new RecommendedJobModel
                {
                    JobId = j.Id,
                    Title = j.Title,
                    CompanyName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
                    CompanyLogo = j.Employer.AvatarUrl,
                    Location = j.AddressText,
                    JobType = j.JobType ?? "FULL_TIME",
                    SalaryRange = FormatSalary(j.SalaryMin, j.SalaryMax),
                    IsFlashJob = j.IsFlashJob,
                    IsVerified = profile?.VerificationStatus == "APPROVED",
                    PostedAt = j.CreatedAt,
                    SkillMatchPercentage = skillMatchPercentage,
                    DistanceKm = null, // Requires geo coordinates
                    MatchedSkills = j.JobRequiredSkills
                        .Where(jrs => matchingSkills.Contains(jrs.SkillId))
                        .Select(jrs => jrs.Skill.Name)
                        .ToList(),
                    MatchReason = matchReason,
                    ApplicantCount = j.Applications.Count,
                    TrustScore = trustScores.GetValueOrDefault(j.EmployerId)
                };
            }).ToList();
        }
    }
}
