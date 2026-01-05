using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Features.Applications.ApplyToJob;

public class ApplyToJobCommandHandler : IRequestHandler<ApplyToJobCommand, ApplyToJobResponse>
{
    private readonly IJobApplicationRepository _applicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IUserRepository _userRepository;

    public ApplyToJobCommandHandler(
        IJobApplicationRepository applicationRepository,
        IJobRepository jobRepository,
        IUserRepository userRepository)
    {
        _applicationRepository = applicationRepository;
        _jobRepository = jobRepository;
        _userRepository = userRepository;
    }

    public async Task<ApplyToJobResponse> Handle(ApplyToJobCommand request, CancellationToken cancellationToken)
    {
        // Check if job exists and is open
        var job = await _jobRepository.GetByIdAsync(request.JobId, cancellationToken);
        if (job == null)
        {
            throw new InvalidOperationException("Job not found");
        }

        if (job.Status != JobStatus.OPEN)
        {
            throw new InvalidOperationException("Job is not open for applications");
        }

        if (!job.HasPositionsAvailable())
        {
            throw new InvalidOperationException("Job has no available positions");
        }

        // Check if already applied
        if (await _applicationRepository.HasAlreadyAppliedAsync(request.JobId, request.SeekerId, cancellationToken))
        {
            throw new InvalidOperationException("You have already applied to this job");
        }

        // Get seeker info
        var seeker = await _userRepository.GetByIdAsync(request.SeekerId, cancellationToken);
        if (seeker == null)
        {
            throw new InvalidOperationException("User not found");
        }

        // Create application
        var application = new JobApplication(request.JobId, request.SeekerId, request.Note);
        application.SetSeekerSnapshot(seeker.DisplayName ?? seeker.Email, seeker.Phone);

        await _applicationRepository.AddAsync(application, cancellationToken);
        await _applicationRepository.SaveChangesAsync(cancellationToken);

        // Send notification to employer (would use notification service)
        // await _notificationService.NotifyEmployerAsync(job.EmployerId, "NEW_APPLICATION_RECEIVED", ...);

        return new ApplyToJobResponse
        {
            ApplicationId = application.Id,
            Message = "Application submitted successfully"
        };
    }
}

