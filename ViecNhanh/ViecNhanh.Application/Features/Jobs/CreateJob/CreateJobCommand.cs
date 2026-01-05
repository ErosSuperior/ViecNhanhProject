using MediatR;
using ViecNhanh.Application.DTOs.Jobs;

namespace ViecNhanh.Application.Features.Jobs.CreateJob;

public record CreateJobCommand(CreateJobRequest Request, long EmployerId) : IRequest<CreateJobResponse>;

public class CreateJobResponse
{
    public long JobId { get; set; }
    public string Message { get; set; } = string.Empty;
}

