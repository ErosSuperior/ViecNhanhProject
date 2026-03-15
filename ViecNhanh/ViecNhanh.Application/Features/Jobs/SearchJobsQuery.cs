using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;

namespace ViecNhanh.Application.Features.Jobs
{
    public class SearchJobsQuery : IRequest<SearchJobsResponse>
    {
        public string? Keyword { get; set; }
        public ulong? CategoryId { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double RadiusKm { get; set; } = 10;
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public bool? IsFlashJob { get; set; }
        public bool? VerifiedOnly { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class SearchJobsResponse
    {
        public List<JobDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class JobDto
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string JobType { get; set; } = null!;
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public bool IsFlashJob { get; set; }
        public string Status { get; set; } = null!;
        public bool EmployerVerified { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public EmployerDto? Employer { get; set; }
    }

    public class EmployerDto
    {
        public ulong Id { get; set; }
        public string? BusinessName { get; set; }
        public bool Verified { get; set; }
    }

    public class SearchJobsQueryHandler : IRequestHandler<SearchJobsQuery, SearchJobsResponse>
    {
        private readonly IJobRepository _jobRepository;

        public SearchJobsQueryHandler(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task<SearchJobsResponse> Handle(SearchJobsQuery request, CancellationToken cancellationToken)
        {
            if (request.Latitude.HasValue && request.Longitude.HasValue)
            {
                var (items, totalCount) = await _jobRepository.SearchNearbyWithCountAsync(
                    request.Latitude.Value,
                    request.Longitude.Value,
                    request.RadiusKm,
                    request.CategoryId,
                    request.MinSalary,
                    request.MaxSalary,
                    request.IsFlashJob,
                    request.VerifiedOnly,
                    request.Page,
                    request.PageSize
                );

                var jobDtos = items.Select(j => new JobDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    Description = j.Description,
                    JobType = j.JobType,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    PositionsAvailable = j.PositionsAvailable,
                    PositionsFilled = j.PositionsFilled,
                    IsFlashJob = j.IsFlashJob,
                    Status = j.Status,
                    EmployerVerified = j.EmployerVerified,
                    Latitude = j.Location?.Y,
                    Longitude = j.Location?.X,
                    Employer = j.Employer != null ? new EmployerDto
                    {
                        Id = j.Employer.Id,
                        BusinessName = j.Employer.EmployerProfileUser?.BusinessName,
                        Verified = j.Employer.VerifiedBadge
                    } : null
                }).ToList();

                var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

                return new SearchJobsResponse
                {
                    Items = jobDtos,
                    TotalCount = totalCount,
                    Page = request.Page,
                    PageSize = request.PageSize,
                    TotalPages = totalPages
                };
            }

            // Default: return all jobs (for now)
            var allJobs = await _jobRepository.GetAllAsync();
            var defaultDtos = allJobs.Select(j => new JobDto
            {
                Id = j.Id,
                Title = j.Title,
                Description = j.Description,
                JobType = j.JobType,
                SalaryMin = j.SalaryMin,
                SalaryMax = j.SalaryMax,
                PositionsAvailable = j.PositionsAvailable,
                PositionsFilled = j.PositionsFilled,
                IsFlashJob = j.IsFlashJob,
                Status = j.Status,
                EmployerVerified = j.EmployerVerified,
                Latitude = j.Location?.Y,
                Longitude = j.Location?.X,
            }).ToList();

            return new SearchJobsResponse
            {
                Items = defaultDtos,
                TotalCount = defaultDtos.Count,
                Page = 1,
                PageSize = defaultDtos.Count,
                TotalPages = 1
            };
        }
    }
}
