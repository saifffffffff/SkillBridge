using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
{
    public void Configure(EntityTypeBuilder<Milestone> builder)
    {
        builder.ToTable("milestones");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.ProjectId);

        builder.Property(m => m.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Description);

        builder.Property(m => m.DueDate)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasDefaultValue(MilestoneStatus.Pending)
            .IsRequired();

        builder.HasOne(m => m.Project)
            .WithMany(p => p.Milestones)
            .HasForeignKey(m => m.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Skills)
            .WithMany(s => s.Milestones)
            .UsingEntity<Dictionary<string, object>>(
                "milestoneSkills",
                right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Milestone>().WithMany().HasForeignKey("MilestoneId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("MilestoneId", "SkillId"));
    }
}
