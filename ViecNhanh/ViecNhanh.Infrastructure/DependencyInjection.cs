using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ViecNhanh.Application.Interfaces;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Repositories;
using ViecNhanh.Infrastructure.Services;

namespace ViecNhanh.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database Context
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(
                    configuration.GetConnectionString("DefaultConnection"),
                    ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection")),
                    mySqlOptions => mySqlOptions.UseNetTopologySuite()
                ));

            // Hangfire with MemoryStorage (for development)
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseMemoryStorage());

            // Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IJobRepository, JobRepository>();
            services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();

            // Core Services
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISmsService, SmsService>();
            // Register FileStorageService (supports cloudinary configured in constructor)
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<ITrustScoreService, TrustScoreService>();
            services.AddSingleton<ISensitiveDataHasher, SensitiveDataHasher>();
            services.AddScoped<ISubscriptionLimitService, SubscriptionLimitService>();
            services.AddScoped<INotificationTemplateRenderer, NotificationTemplateRenderer>();
            services.AddScoped<FlashJobNotificationService>();
            services.AddScoped<IJobManagementService, JobManagementService>();
            services.AddScoped<INotificationCleanupService, NotificationCleanupService>();
            
            // External Services
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IPushNotificationService, PushNotificationService>();
            services.AddScoped<IGeocodingService, GeocodingService>();

            // Sepay Service for bank transfer verification
            services.AddHttpClient<ISepayService, SepayService>();
            
            // Background Service for automatic bank transfer verification
            services.AddHostedService<BankTransferVerificationService>();

            // Hangfire Server
            services.AddHangfireServer(options =>
            {
                options.WorkerCount = 2; // Number of concurrent jobs
            });

            // Redis Cache (optional - comment out if Redis not available)
            // services.AddStackExchangeRedisCache(options =>
            // {
            //     options.Configuration = configuration["Redis:ConnectionString"];
            //     options.InstanceName = "ViecNhanh_";
            // });

            return services;
        }
    }
}
