using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Domain.Entities;
using ApplicationEntity = ViecNhanh.Domain.Entities.Application;

namespace ViecNhanh.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApplicationEntity> Applications { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AuthLoginAttempt> AuthLoginAttempts { get; set; }

    public virtual DbSet<AuthOtp> AuthOtps { get; set; }

    public virtual DbSet<AuthRefreshToken> AuthRefreshTokens { get; set; }

    public virtual DbSet<BillingOrder> BillingOrders { get; set; }

    public virtual DbSet<BillingPayment> BillingPayments { get; set; }

    public virtual DbSet<CitizenIdentity> CitizenIdentities { get; set; }

    public virtual DbSet<CitizenIdentityDocument> CitizenIdentityDocuments { get; set; }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<CouponRedemption> CouponRedemptions { get; set; }

    public virtual DbSet<DeviceToken> DeviceTokens { get; set; }

    public virtual DbSet<EmployerProfile> EmployerProfiles { get; set; }

    public virtual DbSet<EmployerRepresentative> EmployerRepresentatives { get; set; }

    public virtual DbSet<EmployerVerificationDocument> EmployerVerificationDocuments { get; set; }

    public virtual DbSet<FeatureDefinition> FeatureDefinitions { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobCategory> JobCategories { get; set; }

    public virtual DbSet<JobMedium> JobMedia { get; set; }

    public virtual DbSet<JobRequiredSkill> JobRequiredSkills { get; set; }

    public virtual DbSet<JobSeekerAvailability> JobSeekerAvailabilities { get; set; }

    public virtual DbSet<JobSeekerProfile> JobSeekerProfiles { get; set; }

    public virtual DbSet<JobSeekerSkill> JobSeekerSkills { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<PlanFeature> PlanFeatures { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<ReportEvidence> ReportEvidences { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<SavedJob> SavedJobs { get; set; }

    public virtual DbSet<SavedSearch> SavedSearches { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<SubscriptionUsage> SubscriptionUsages { get; set; }

    public virtual DbSet<TrustScoreCache> TrustScoreCaches { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserHandle> UserHandles { get; set; }
    public virtual DbSet<Slidebar> Slidebars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<ApplicationEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AppliedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Status).HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Job).WithMany(p => p.Applications).HasConstraintName("fk_app_job");

            entity.HasOne(d => d.Seeker).WithMany(p => p.Applications).HasConstraintName("fk_app_seeker");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.ActorUser).WithMany(p => p.AuditLogs)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_audit_actor");
        });

        modelBuilder.Entity<AuthLoginAttempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User).WithMany(p => p.AuthLoginAttempts)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_login_attempts_user");
        });

        modelBuilder.Entity<AuthOtp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.MaxAttempts).HasDefaultValueSql("'5'");
            entity.Property(e => e.OtpHash).IsFixedLength();

            entity.HasOne(d => d.User).WithMany(p => p.AuthOtps)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_otp_user");
        });

        modelBuilder.Entity<AuthRefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.IssuedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TokenHash).IsFixedLength();

            entity.HasOne(d => d.User).WithMany(p => p.AuthRefreshTokens).HasConstraintName("fk_refresh_user");
        });

        modelBuilder.Entity<BillingOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Currency).HasDefaultValueSql("'VND'");
            entity.Property(e => e.Status).HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Coupon).WithMany(p => p.BillingOrders)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_order_coupon");

            entity.HasOne(d => d.Plan).WithMany(p => p.BillingOrders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_order_plan");

            entity.HasOne(d => d.Subscription).WithMany(p => p.BillingOrders)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_order_sub");

            entity.HasOne(d => d.User).WithMany(p => p.BillingOrders).HasConstraintName("fk_order_user");
        });

        modelBuilder.Entity<BillingPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Status).HasDefaultValueSql("'INIT'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Order).WithMany(p => p.BillingPayments).HasConstraintName("fk_pay_order");
        });

        modelBuilder.Entity<CitizenIdentity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CccdHash).IsFixedLength();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Nationality).HasDefaultValueSql("'Việt Nam'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.VerificationStatus).HasDefaultValueSql("'PENDING'");

            entity.HasOne(d => d.User).WithOne(p => p.CitizenIdentityUser).HasConstraintName("fk_cccd_user");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.CitizenIdentityVerifiedByNavigations)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_cccd_verified_by");
        });

        modelBuilder.Entity<CitizenIdentityDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.CitizenIdentity).WithMany(p => p.CitizenIdentityDocuments).HasConstraintName("fk_cccd_docs_identity");
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<CouponRedemption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.RedeemedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Coupon).WithMany(p => p.CouponRedemptions).HasConstraintName("fk_coupon_red_coupon");

            entity.HasOne(d => d.User).WithMany(p => p.CouponRedemptions).HasConstraintName("fk_coupon_red_user");
        });

        modelBuilder.Entity<DeviceToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.User).WithMany(p => p.DeviceTokens).HasConstraintName("fk_device_user");
        });

        modelBuilder.Entity<EmployerProfile>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.HasIndex(e => e.BusinessLocation, "spx_emp_location")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 32 })
                .HasAnnotation("MySql:SpatialIndex", true);

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.BusinessLocation).HasAnnotation("MySql:SpatialReferenceSystemId", 4326);
            entity.Property(e => e.BusinessRegNoHash).IsFixedLength();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TaxCodeHash).IsFixedLength();
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.VerificationStatus).HasDefaultValueSql("'UNVERIFIED'");

            entity.HasOne(d => d.User).WithOne(p => p.EmployerProfileUser).HasConstraintName("fk_emp_profile_user");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.EmployerProfileVerifiedByNavigations)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_emp_verified_by");
        });

        modelBuilder.Entity<EmployerRepresentative>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CccdHash).IsFixedLength();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.VerificationStatus).HasDefaultValueSql("'PENDING'");

            entity.HasOne(d => d.EmployerUser).WithMany(p => p.EmployerRepresentativeEmployerUsers).HasConstraintName("fk_emp_rep_employer");

            entity.HasOne(d => d.VerifiedByNavigation).WithMany(p => p.EmployerRepresentativeVerifiedByNavigations)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_emp_rep_verified_by");
        });

        modelBuilder.Entity<EmployerVerificationDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.EmployerUser).WithMany(p => p.EmployerVerificationDocuments).HasConstraintName("fk_emp_docs_employer");
        });

        modelBuilder.Entity<FeatureDefinition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.Location, "spx_jobs_location")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 32 })
                .HasAnnotation("MySql:SpatialIndex", true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Location).HasAnnotation("MySql:SpatialReferenceSystemId", 4326);
            entity.Property(e => e.ModerationStatus).HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.PositionsAvailable).HasDefaultValueSql("'1'");
            entity.Property(e => e.SalaryUnit).HasDefaultValueSql("'VND'");
            entity.Property(e => e.Status).HasDefaultValueSql("'OPEN'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Category).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_jobs_category");

            entity.HasOne(d => d.Employer).WithMany(p => p.Jobs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_jobs_employer");
        });

        modelBuilder.Entity<JobCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<JobMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Job).WithMany(p => p.JobMedia).HasConstraintName("fk_job_media_job");
        });

        modelBuilder.Entity<JobRequiredSkill>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.SkillId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Job).WithMany(p => p.JobRequiredSkills).HasConstraintName("fk_job_req_job");

            entity.HasOne(d => d.Skill).WithMany(p => p.JobRequiredSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_job_req_skill");
        });

        modelBuilder.Entity<JobSeekerAvailability>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User).WithMany(p => p.JobSeekerAvailabilities).HasConstraintName("fk_js_avail_user");
        });

        modelBuilder.Entity<JobSeekerProfile>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.BaseLocation).HasAnnotation("MySql:SpatialReferenceSystemId", 4326);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsAvailable).HasDefaultValueSql("'1'");
            entity.Property(e => e.PreferredRadiusKm).HasDefaultValueSql("'5'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User).WithOne(p => p.JobSeekerProfile).HasConstraintName("fk_js_profile_user");
        });

        modelBuilder.Entity<JobSeekerSkill>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.SkillId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Skill).WithMany(p => p.JobSeekerSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_js_skill_skill");

            entity.HasOne(d => d.User).WithMany(p => p.JobSeekerSkills).HasConstraintName("fk_js_skill_user");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.TemplateKeyNavigation).WithMany(p => p.Notifications)
                .HasPrincipalKey(p => p.TemplateKey)
                .HasForeignKey(d => d.TemplateKey)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_noti_template");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications).HasConstraintName("fk_noti_user");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Channels).HasDefaultValueSql("'IN_APP'");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.PeriodCount).HasDefaultValueSql("'1'");
            entity.Property(e => e.TargetRole).HasDefaultValueSql("'EMPLOYER'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<PlanFeature>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.FeatureKeyNavigation).WithMany(p => p.PlanFeatures)
                .HasPrincipalKey(p => p.FeatureKey)
                .HasForeignKey(d => d.FeatureKey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_plan_features_feature");

            entity.HasOne(d => d.Plan).WithMany(p => p.PlanFeatures).HasConstraintName("fk_plan_features_plan");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Status).HasDefaultValueSql("'OPEN'");

            entity.HasOne(d => d.Reporter).WithMany(p => p.ReportReporters).HasConstraintName("fk_reports_reporter");

            entity.HasOne(d => d.ResolvedByNavigation).WithMany(p => p.ReportResolvedByNavigations)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reports_resolver");
        });

        modelBuilder.Entity<ReportEvidence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Report).WithMany(p => p.ReportEvidences).HasConstraintName("fk_report_evidence_report");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.FromUser).WithMany(p => p.ReviewFromUsers).HasConstraintName("fk_reviews_from");

            entity.HasOne(d => d.Job).WithMany(p => p.Reviews).HasConstraintName("fk_reviews_job");

            entity.HasOne(d => d.ToUser).WithMany(p => p.ReviewToUsers).HasConstraintName("fk_reviews_to");
        });

        modelBuilder.Entity<SavedJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Job).WithMany(p => p.SavedJobs).HasConstraintName("fk_saved_jobs_job");

            entity.HasOne(d => d.User).WithMany(p => p.SavedJobs).HasConstraintName("fk_saved_jobs_user");
        });

        modelBuilder.Entity<SavedSearch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).ValueGeneratedOnAddOrUpdate();

            entity.HasOne(d => d.User).WithMany(p => p.SavedSearches).HasConstraintName("fk_saved_searches_user_id");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Status).HasDefaultValueSql("'ACTIVE'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Plan).WithMany(p => p.Subscriptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sub_plan");

            entity.HasOne(d => d.User).WithMany(p => p.Subscriptions).HasConstraintName("fk_sub_user");
        });

        modelBuilder.Entity<SubscriptionUsage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Subscription).WithMany(p => p.SubscriptionUsages).HasConstraintName("fk_usage_sub");
        });

        modelBuilder.Entity<TrustScoreCache>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.LastCalculatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TrustLevel).HasDefaultValueSql("'NEUTRAL'");
            entity.Property(e => e.TrustScore).HasDefaultValueSql("'50.00'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User).WithOne(p => p.TrustScoreCache).HasConstraintName("fk_trust_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Status).HasDefaultValueSql("'ACTIVE'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<UserHandle>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.User).WithOne(p => p.UserHandle).HasConstraintName("fk_user_handles_user");
        });

        modelBuilder.Entity<Slidebar>(entity =>
        {
            entity.ToTable("slidebars");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
            entity.Property(e => e.ImageUrl).HasColumnName("image_url").HasMaxLength(512).IsRequired();
            entity.Property(e => e.LinkUrl).HasColumnName("link_url").HasMaxLength(512);
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
