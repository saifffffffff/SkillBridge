using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;
using SkillBridge.Domain.Enums;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
{
    public void Configure(EntityTypeBuilder<Submission> builder)
    {
        builder.ToTable("submissions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        builder.Property(s => s.TaskId);

        builder.Property(s => s.VersionNo)
            .IsRequired();

        builder.Property(s => s.ProgressNote);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasDefaultValue(SubmissionStatus.Draft)
            .IsRequired();

        builder.Property(s => s.IsLate)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(s => s.SubmittedAt);

        builder.HasIndex(s => new { s.TaskId, s.VersionNo })
            .IsUnique();

        builder.HasOne(s => s.Task)
            .WithMany(t => t.Submissions)
            .HasForeignKey(s => s.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
