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

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects", table =>
        {
            table.HasCheckConstraint("ck_projects_duration_weeks", "\"DurationWeeks\" > 0");
            table.HasCheckConstraint("ck_projects_capacity", "\"Capacity\" > 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.EmployerId);

        builder.Property(p => p.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Description)
            .IsRequired();

        builder.Property(p => p.DurationWeeks)
            .IsRequired();

        builder.Property(p => p.Capacity)
            .IsRequired();

        builder.Property(p => p.ExpectedOutputs)
            .IsRequired();

        builder.Property(p => p.WeeklyHours);

        builder.Property(p => p.MentorshipCommitment)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasDefaultValue(ProjectStatus.Draft)
            .IsRequired();

        builder.Property(p => p.ExpiresAt);

        builder.Property(p => p.FinalEvaluation);

        builder.Property(p => p.CompletionStatus)
            .HasConversion<string>();

        builder.Property(p => p.CompletionRequestedAt);

        builder.Property(p => p.CompletionCoordinatorId);

        builder.Property(p => p.CoordinatorComment);

        builder.Property(p => p.CompletedAt);

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasOne(p => p.Employer)
            .WithMany(m => m.Projects)
            .HasForeignKey(p => p.EmployerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.CompletionCoordinator)
            .WithMany(u => u.CoordinatedCompletionProjects)
            .HasForeignKey(p => p.CompletionCoordinatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Skills)
            .WithMany(s => s.Projects)
            .UsingEntity<Dictionary<string, object>>(
                "projectSkills",
                right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Project>().WithMany().HasForeignKey("ProjectId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("ProjectId", "SkillId"));
    }
}
