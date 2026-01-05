using MediatR;
using ViecNhanh.Application.DTOs.Jobs;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Features.Jobs.SearchJobs;

public record SearchJobsQuery(
    string? Keyword,
    long? CategoryId,
    double? Lat,
    double? Lng,
    int? RadiusKm,
    decimal? SalaryMin,
    JobType? JobType,
    bool? IsFlashJob,
    bool? VerifiedOnly,
    int Page,
    int PageSize) : IRequest<SearchJobsResponse>;

public class SearchJobsResponse
{
    public List<JobDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

