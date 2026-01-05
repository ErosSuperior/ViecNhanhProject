using MediatR;

namespace ViecNhanh.Application.Features.Applications.ApplyToJob;

public record ApplyToJobCommand(long JobId, long SeekerId, string? Note) : IRequest<ApplyToJobResponse>;

public class ApplyToJobResponse
{
    public long ApplicationId { get; set; }
    public string Message { get; set; } = string.Empty;
}

