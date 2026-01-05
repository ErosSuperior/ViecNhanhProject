using Microsoft.EntityFrameworkCore;
using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // User Management
    public DbSet<User> Users => Set<User>();
    public DbSet<UserHandle> UserHandles => Set<UserHandle>();
    
    // Job Seeker
    public DbSet<JobSeekerProfile> JobSeekerProfiles => Set<JobSeekerProfile>();
    public DbSet<JobSeekerSkill> JobSeekerSkills => Set<JobSeekerSkill>();
    public DbSet<JobSeekerAvailability> JobSeekerAvailability => Set<JobSeekerAvailability>();
    
    // Employer
    public DbSet<EmployerProfile> EmployerProfiles => Set<EmployerProfile>();
    public DbSet<EmployerRepresentative> EmployerRepresentatives => Set<EmployerRepresentative>();
    public DbSet<EmployerVerificationDocument> EmployerVerificationDocuments => Set<EmployerVerificationDocument>();
    
    // Identity Verification
    public DbSet<CitizenIdentity> CitizenIdentities => Set<CitizenIdentity>();
    public DbSet<CitizenIdentityDocument> CitizenIdentityDocuments => Set<CitizenIdentityDocument>();
    
    // Jobs
    public DbSet<JobCategory> JobCategories => Set<JobCategory>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobRequiredSkill> JobRequiredSkills => Set<JobRequiredSkill>();
    public DbSet<JobMedia> JobMedia => Set<JobMedia>();
    
    // Applications & Reviews
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Review> Reviews => Set<Review>();
    
    // Trust Score
    public DbSet<TrustScoreCache> TrustScoreCache => Set<TrustScoreCache>();
    
    // Reports
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ReportEvidence> ReportEvidence => Set<ReportEvidence>();
    
    // Notifications
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<Notification> Notifications => Set<Notification>();
    
    // Subscriptions & Billing
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<FeatureDefinition> FeatureDefinitions => Set<FeatureDefinition>();
    public DbSet<PlanFeature> PlanFeatures => Set<PlanFeature>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SubscriptionUsage> SubscriptionUsages => Set<SubscriptionUsage>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponRedemption> CouponRedemptions => Set<CouponRedemption>();
    public DbSet<BillingOrder> BillingOrders => Set<BillingOrder>();
    public DbSet<BillingPayment> BillingPayments => Set<BillingPayment>();
    
    // Security
    public DbSet<AuthRefreshToken> AuthRefreshTokens => Set<AuthRefreshToken>();
    public DbSet<AuthOtp> AuthOtps => Set<AuthOtp>();
    public DbSet<AuthLoginAttempt> AuthLoginAttempts => Set<AuthLoginAttempt>();
    public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
    
    // Audit
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global query filters for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(u => u.DeletedAt == null);
        modelBuilder.Entity<Job>().HasQueryFilter(j => j.DeletedAt == null);

        // Enum to string conversions
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<User>()
            .Property(u => u.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Job>()
            .Property(j => j.JobType)
            .HasConversion<string>();

        modelBuilder.Entity<Job>()
            .Property(j => j.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Job>()
            .Property(j => j.ModerationStatus)
            .HasConversion<string>();

        modelBuilder.Entity<JobApplication>()
            .Property(a => a.Status)
            .HasConversion<string>();

        modelBuilder.Entity<EmployerProfile>()
            .Property(e => e.EmployerLegalType)
            .HasConversion<string>();

        modelBuilder.Entity<EmployerProfile>()
            .Property(e => e.VerificationStatus)
            .HasConversion<string>();

        modelBuilder.Entity<CitizenIdentity>()
            .Property(c => c.Gender)
            .HasConversion<string>();

        modelBuilder.Entity<CitizenIdentity>()
            .Property(c => c.VerificationStatus)
            .HasConversion<string>();

        modelBuilder.Entity<TrustScoreCache>()
            .Property(t => t.Role)
            .HasConversion<string>();

        modelBuilder.Entity<TrustScoreCache>()
            .Property(t => t.TrustLevel)
            .HasConversion<string>();

        modelBuilder.Entity<Report>()
            .Property(r => r.TargetType)
            .HasConversion<string>();

        modelBuilder.Entity<Report>()
            .Property(r => r.Category)
            .HasConversion<string>();

        modelBuilder.Entity<Report>()
            .Property(r => r.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Plan>()
            .Property(p => p.TargetRole)
            .HasConversion<string>();

        modelBuilder.Entity<Plan>()
            .Property(p => p.BillingPeriod)
            .HasConversion<string>();

        modelBuilder.Entity<Subscription>()
            .Property(s => s.Status)
            .HasConversion<string>();

        modelBuilder.Entity<BillingOrder>()
            .Property(o => o.Status)
            .HasConversion<string>();

        modelBuilder.Entity<BillingPayment>()
            .Property(p => p.Provider)
            .HasConversion<string>();

        modelBuilder.Entity<BillingPayment>()
            .Property(p => p.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Coupon>()
            .Property(c => c.DiscountType)
            .HasConversion<string>();

        modelBuilder.Entity<FeatureDefinition>()
            .Property(f => f.ValueType)
            .HasConversion<string>();

        modelBuilder.Entity<PlanFeature>()
            .Property(f => f.ValueType)
            .HasConversion<string>();

        modelBuilder.Entity<NotificationTemplate>()
            .Property(n => n.Type)
            .HasConversion<string>();

        modelBuilder.Entity<NotificationTemplate>()
            .Property(n => n.Channels)
            .HasConversion<string>();

        modelBuilder.Entity<Notification>()
            .Property(n => n.Type)
            .HasConversion<string>();

        modelBuilder.Entity<AuthOtp>()
            .Property(o => o.Channel)
            .HasConversion<string>();

        modelBuilder.Entity<AuthOtp>()
            .Property(o => o.Purpose)
            .HasConversion<string>();

        modelBuilder.Entity<DeviceToken>()
            .Property(d => d.Platform)
            .HasConversion<string>();

        modelBuilder.Entity<EmployerRepresentative>()
            .Property(r => r.VerificationStatus)
            .HasConversion<string>();

        modelBuilder.Entity<CitizenIdentityDocument>()
            .Property(d => d.DocumentType)
            .HasConversion<string>();

        modelBuilder.Entity<EmployerVerificationDocument>()
            .Property(d => d.DocumentType)
            .HasConversion<string>();

        modelBuilder.Entity<JobMedia>()
            .Property(m => m.MediaType)
            .HasConversion<string>();

        // Value Object configurations
        ConfigureValueObjects(modelBuilder);
    }

    private void ConfigureValueObjects(ModelBuilder modelBuilder)
    {
        // Location Value Object (for Job Seeker base location)
        modelBuilder.Entity<JobSeekerProfile>()
            .OwnsOne(p => p.BaseLocation, location =>
            {
                location.Property(l => l.Latitude).HasColumnName("base_location_lat");
                location.Property(l => l.Longitude).HasColumnName("base_location_lng");
            });

        // Location Value Object (for Employer business location)
        modelBuilder.Entity<EmployerProfile>()
            .OwnsOne(p => p.BusinessLocation, location =>
            {
                location.Property(l => l.Latitude).HasColumnName("business_location_lat").IsRequired();
                location.Property(l => l.Longitude).HasColumnName("business_location_lng").IsRequired();
            });

        // Location Value Object (for Job location)
        modelBuilder.Entity<Job>()
            .OwnsOne(j => j.Location, location =>
            {
                location.Property(l => l.Latitude).HasColumnName("location_lat").IsRequired();
                location.Property(l => l.Longitude).HasColumnName("location_lng").IsRequired();
            });

        // Money Value Objects for Job
        modelBuilder.Entity<Job>()
            .OwnsOne(j => j.SalaryMin, money =>
            {
                money.Property(m => m.Amount).HasColumnName("salary_min").HasPrecision(12, 2);
                money.Property(m => m.Currency).HasColumnName("salary_unit").HasMaxLength(10);
            });

        modelBuilder.Entity<Job>()
            .OwnsOne(j => j.SalaryMax, money =>
            {
                money.Property(m => m.Amount).HasColumnName("salary_max").HasPrecision(12, 2);
                money.Property(m => m.Currency).HasColumnName("salary_unit").HasMaxLength(10);
            });

        // Money Value Objects for Plan
        modelBuilder.Entity<Plan>()
            .OwnsOne(p => p.Price, money =>
            {
                money.Property(m => m.Amount).HasColumnName("price_vnd").HasPrecision(12, 2).IsRequired();
                money.Property(m => m.Currency).HasMaxLength(5).HasDefaultValue("VND");
            });

        // Money Value Objects for Billing Order
        modelBuilder.Entity<BillingOrder>()
            .OwnsOne(o => o.Amount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("amount_vnd").HasPrecision(12, 2).IsRequired();
                money.Property(m => m.Currency).HasColumnName("currency").HasMaxLength(5);
            });

        modelBuilder.Entity<BillingOrder>()
            .OwnsOne(o => o.Discount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("discount_vnd").HasPrecision(12, 2).IsRequired();
                money.Property(m => m.Currency).HasColumnName("currency").HasMaxLength(5);
            });

        modelBuilder.Entity<BillingOrder>()
            .OwnsOne(o => o.FinalAmount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("final_amount_vnd").HasPrecision(12, 2).IsRequired();
                money.Property(m => m.Currency).HasColumnName("currency").HasMaxLength(5);
            });

        // Money for Billing Payment
        modelBuilder.Entity<BillingPayment>()
            .OwnsOne(p => p.Amount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("amount_vnd").HasPrecision(12, 2).IsRequired();
                money.Property(m => m.Currency).HasMaxLength(5).HasDefaultValue("VND");
            });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update timestamps
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.GetType().GetProperty("UpdatedAt")?.SetValue(entry.Entity, DateTime.UtcNow);
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
