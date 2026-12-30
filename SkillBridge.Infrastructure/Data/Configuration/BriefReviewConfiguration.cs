using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class BriefReviewConfiguration : IEntityTypeConfiguration<BriefReview>
{
    public void Configure(EntityTypeBuilder<BriefReview> builder)
    {
        builder.ToTable("briefReviews");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.ProjectId);

        builder.Property(r => r.CoordinatorId);

        builder.Property(r => r.Decision)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.Comment);

        builder.Property(r => r.DecidedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasOne(r => r.Project)
            .WithMany(p => p.BriefReviews)
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Coordinator)
            .WithMany(u => u.BriefReviews)
            .HasForeignKey(r => r.CoordinatorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
