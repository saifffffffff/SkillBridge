using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Enums;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
{
    public void Configure(EntityTypeBuilder<TaskEntity> builder)
    {
        builder.ToTable("tasks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.Property(t => t.MilestoneId);

        builder.Property(t => t.AssigneeId);

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasDefaultValue(TaskType.Regular)
            .IsRequired();

        builder.Property(t => t.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.AcceptanceCriteria)
            .IsRequired();

        builder.Property(t => t.Deadline)
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasDefaultValue(global::SkillBridge.Domain.Enums.TaskStatus.Todo)
            .IsRequired();

        builder.HasOne(t => t.Milestone)
            .WithMany(m => m.Tasks)
            .HasForeignKey(t => t.MilestoneId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Assignee)
            .WithMany(m => m.Tasks)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
