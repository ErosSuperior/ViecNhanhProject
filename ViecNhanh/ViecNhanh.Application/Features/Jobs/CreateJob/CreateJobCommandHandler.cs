using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Application.Features.Jobs.CreateJob;

public class CreateJobCommandHandler : IRequestHandler<CreateJobCommand, CreateJobResponse>
{
    private readonly IJobRepository _jobRepository;
    private readonly IUserRepository _userRepository;

    public CreateJobCommandHandler(IJobRepository jobRepository, IUserRepository userRepository)
    {
        _jobRepository = jobRepository;
        _userRepository = userRepository;
    }

    public async Task<CreateJobResponse> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var req = request.Request;

        // Get employer
        var employer = await _userRepository.GetWithProfileAsync(request.EmployerId, cancellationToken);
        if (employer == null)
        {
            throw new InvalidOperationException("Employer not found");
        }

        // Check subscription limits (simplified for now)
        // await _subscriptionService.CheckCanPostJobAsync(employer.Id);

        // Create job
        var location = new Location(req.Location.Lat, req.Location.Lng);
        var job = new Job(
            employer.Id,
            req.Title,
            req.Description,
            req.JobType,
            location,
            req.PositionsAvailable,
            employer.VerifiedBadge);

        if (req.SalaryMin.HasValue)
        {
            // Would set salary using Money value object
            // job.SetSalary(new Money(req.SalaryMin.Value), new Money(req.SalaryMax ?? req.SalaryMin.Value));
        }

        await _jobRepository.AddAsync(job, cancellationToken);
        await _jobRepository.SaveChangesAsync(cancellationToken);

        return new CreateJobResponse
        {
            JobId = job.Id,
            Message = "Job posted successfully"
        };
    }
}

