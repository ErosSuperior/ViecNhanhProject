using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Infrastructure.Persistence.Configurations;

public class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("notification_templates");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.TemplateKey)
            .HasColumnName("template_key")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(t => t.TitleTemplate)
            .HasColumnName("title_template")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(t => t.BodyTemplate)
            .HasColumnName("body_template")
            .HasColumnType("TEXT")
            .IsRequired();

        builder.Property(t => t.Type)
            .HasColumnName("type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Channels)
            .HasColumnName("channels")
            .HasMaxLength(100)
            .IsRequired()
            .HasDefaultValue("IN_APP");

        builder.Property(t => t.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        // Indexes
        builder.HasIndex(t => t.TemplateKey).IsUnique().HasDatabaseName("uq_noti_template_key");
        builder.HasIndex(t => new { t.IsActive, t.Type }).HasDatabaseName("idx_noti_template_active");
    }
}

