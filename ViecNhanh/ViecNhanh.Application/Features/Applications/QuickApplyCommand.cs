using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ViecNhanh.Application.Common.Exceptions;
using ViecNhanh.Application.Interfaces.Repositories;
using ApplicationEntity = ViecNhanh.Domain.Entities.Application;

namespace ViecNhanh.Application.Features.Applications
{
    public class QuickApplyCommand : IRequest<QuickApplyResponse>
    {
        public ulong JobId { get; set; }
        public ulong SeekerId { get; set; }
        public string? SeekerNote { get; set; }
    }

    public class QuickApplyResponse
    {
        public ulong ApplicationId { get; set; }
        public ulong JobId { get; set; }
        public string Status { get; set; } = null!;
        public DateTime AppliedAt { get; set; }
        public string Message { get; set; } = null!;
    }

    public class QuickApplyCommandHandler : IRequestHandler<QuickApplyCommand, QuickApplyResponse>
    {
        private readonly IJobApplicationRepository _applicationRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IUserRepository _userRepository;

        public QuickApplyCommandHandler(
            IJobApplicationRepository applicationRepository,
            IJobRepository jobRepository,
            IUserRepository userRepository)
        {
            _applicationRepository = applicationRepository;
            _jobRepository = jobRepository;
            _userRepository = userRepository;
        }

        public async Task<QuickApplyResponse> Handle(QuickApplyCommand request, CancellationToken cancellationToken)
        {
            // Verify job exists and is open
            var job = await _jobRepository.GetByIdAsync(request.JobId);
            if (job == null)
            {
                throw new NotFoundException("Job", request.JobId);
            }

            if (job.Status != "OPEN")
            {
                throw new InvalidOperationException("Job is not accepting applications");
            }

            // Verify seeker exists
            var seeker = await _userRepository.GetByIdAsync(request.SeekerId);
            if (seeker == null || seeker.Role != "JOB_SEEKER")
            {
                throw new InvalidOperationException("Invalid job seeker");
            }

            // Check if already applied
            if (await _applicationRepository.HasAppliedAsync(request.SeekerId, request.JobId))
            {
                throw new InvalidOperationException("You have already applied to this job");
            }

            // Create application
            var application = new ApplicationEntity
            {
                JobId = request.JobId,
                SeekerId = request.SeekerId,
                Status = "PENDING",
                SeekerNote = request.SeekerNote,
                AppliedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application);
            await _applicationRepository.SaveChangesAsync();

            // TODO: Send notification to employer

            return new QuickApplyResponse
            {
                ApplicationId = application.Id,
                JobId = application.JobId,
                Status = application.Status,
                AppliedAt = application.AppliedAt,
                Message = "Application submitted successfully"
            };
        }
    }
}
