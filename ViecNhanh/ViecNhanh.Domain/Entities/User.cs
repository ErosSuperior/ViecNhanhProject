using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("users")]
[Index("DeletedAt", Name = "idx_users_deleted")]
[Index("Role", Name = "idx_users_role")]
[Index("Status", Name = "idx_users_status")]
[Index("Email", Name = "uq_users_email", IsUnique = true)]
[Index("Phone", Name = "uq_users_phone", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("email")]
    public string Email { get; set; } = null!;

    [Column("phone")]
    [StringLength(30)]
    public string? Phone { get; set; }

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("role")]
    [StringLength(20)]
    public string Role { get; set; } = null!;

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("display_name")]
    [StringLength(120)]
    public string? DisplayName { get; set; }

    [Column("avatar_url")]
    [StringLength(500)]
    public string? AvatarUrl { get; set; }

    [Column("email_verified")]
    public bool EmailVerified { get; set; }

    [Column("phone_verified")]
    public bool PhoneVerified { get; set; }

    [Column("verified_badge")]
    public bool VerifiedBadge { get; set; }

    [Column("verified_at", TypeName = "datetime")]
    public DateTime? VerifiedAt { get; set; }

    [Column("last_login_at", TypeName = "datetime")]
    public DateTime? LastLoginAt { get; set; }

    [Column("last_login_ip")]
    [StringLength(45)]
    public string? LastLoginIp { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [Column("deleted_at", TypeName = "datetime")]
    public DateTime? DeletedAt { get; set; }

    [InverseProperty("Seeker")]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [InverseProperty("ActorUser")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [InverseProperty("User")]
    public virtual ICollection<AuthLoginAttempt> AuthLoginAttempts { get; set; } = new List<AuthLoginAttempt>();

    [InverseProperty("User")]
    public virtual ICollection<AuthOtp> AuthOtps { get; set; } = new List<AuthOtp>();

    [InverseProperty("User")]
    public virtual ICollection<AuthRefreshToken> AuthRefreshTokens { get; set; } = new List<AuthRefreshToken>();

    [InverseProperty("User")]
    public virtual ICollection<BillingOrder> BillingOrders { get; set; } = new List<BillingOrder>();

    [InverseProperty("User")]
    public virtual CitizenIdentity? CitizenIdentityUser { get; set; }

    [InverseProperty("VerifiedByNavigation")]
    public virtual ICollection<CitizenIdentity> CitizenIdentityVerifiedByNavigations { get; set; } = new List<CitizenIdentity>();

    [InverseProperty("User")]
    public virtual ICollection<CouponRedemption> CouponRedemptions { get; set; } = new List<CouponRedemption>();

    [InverseProperty("User")]
    public virtual ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();

    [InverseProperty("User")]
    public virtual EmployerProfile? EmployerProfileUser { get; set; }

    [InverseProperty("VerifiedByNavigation")]
    public virtual ICollection<EmployerProfile> EmployerProfileVerifiedByNavigations { get; set; } = new List<EmployerProfile>();

    [InverseProperty("EmployerUser")]
    public virtual ICollection<EmployerRepresentative> EmployerRepresentativeEmployerUsers { get; set; } = new List<EmployerRepresentative>();

    [InverseProperty("VerifiedByNavigation")]
    public virtual ICollection<EmployerRepresentative> EmployerRepresentativeVerifiedByNavigations { get; set; } = new List<EmployerRepresentative>();

    [InverseProperty("EmployerUser")]
    public virtual ICollection<EmployerVerificationDocument> EmployerVerificationDocuments { get; set; } = new List<EmployerVerificationDocument>();

    [InverseProperty("User")]
    public virtual ICollection<JobSeekerAvailability> JobSeekerAvailabilities { get; set; } = new List<JobSeekerAvailability>();

    [InverseProperty("User")]
    public virtual JobSeekerProfile? JobSeekerProfile { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<JobSeekerSkill> JobSeekerSkills { get; set; } = new List<JobSeekerSkill>();

    [InverseProperty("Employer")]
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    [InverseProperty("User")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Reporter")]
    public virtual ICollection<Report> ReportReporters { get; set; } = new List<Report>();

    [InverseProperty("ResolvedByNavigation")]
    public virtual ICollection<Report> ReportResolvedByNavigations { get; set; } = new List<Report>();

    [InverseProperty("FromUser")]
    public virtual ICollection<Review> ReviewFromUsers { get; set; } = new List<Review>();

    [InverseProperty("ToUser")]
    public virtual ICollection<Review> ReviewToUsers { get; set; } = new List<Review>();

    [InverseProperty("User")]
    public virtual ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();

    [InverseProperty("User")]
    public virtual ICollection<SavedSearch> SavedSearches { get; set; } = new List<SavedSearch>();

    [InverseProperty("User")]
    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    [InverseProperty("User")]
    public virtual TrustScoreCache? TrustScoreCache { get; set; }

    [InverseProperty("User")]
    public virtual UserHandle? UserHandle { get; set; }
}
