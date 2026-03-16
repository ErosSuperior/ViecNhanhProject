using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Features.Jobs
{
    public class CreateJobCommand : IRequest<CreateJobResponse>
    {
        public ulong EmployerId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ulong? CategoryId { get; set; }
        public string JobType { get; set; } = null!; // HOURLY or SHIFT
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public DateTime? ShiftStart { get; set; }
        public DateTime? ShiftEnd { get; set; }
        public uint PositionsAvailable { get; set; } = 1;
        public string? AddressText { get; set; }
        public bool IsFlashJob { get; set; }
        public DateTime? FlashDeadlineAt { get; set; }
    }

    public class CreateJobResponse
    {
        public ulong JobId { get; set; }
        public string Message { get; set; } = null!;
    }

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
            // Verify employer exists
            var employer = await _userRepository.GetByIdAsync(request.EmployerId);
            if (employer == null || employer.Role != "EMPLOYER")
            {
                throw new InvalidOperationException("Invalid employer");
            }

            // TODO: Check subscription limits

            // Create job
            var job = new Job
            {
                EmployerId = request.EmployerId,
                CategoryId = request.CategoryId,
                Title = request.Title,
                Description = request.Description,
                JobType = request.JobType,
                SalaryMin = request.SalaryMin,
                SalaryMax = request.SalaryMax,
                SalaryUnit = "VND",
                ShiftStart = request.ShiftStart,
                ShiftEnd = request.ShiftEnd,
                PositionsAvailable = request.PositionsAvailable,
                PositionsFilled = 0,
                AddressText = request.AddressText,
                IsFlashJob = request.IsFlashJob,
                FlashDeadlineAt = request.FlashDeadlineAt,
                Status = "OPEN",
                ModerationStatus = "UNDER_REVIEW",
                IsScamSuspected = false,
                EmployerVerified = employer.VerifiedBadge,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            };

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            return new CreateJobResponse
            {
                JobId = job.Id,
                Message = "Job posted successfully"
            };
        }
    }
}
