using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Enums;
using ApplicationEntity = SkillBridge.Domain.Entities.Opportunities.Application;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class ApplicationConfiguration : IEntityTypeConfiguration<ApplicationEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationEntity> builder)
    {
        builder.ToTable("applications");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();

        builder.Property(a => a.ProjectId);

        builder.Property(a => a.StudentId);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasDefaultValue(ApplicationStatus.Submitted)
            .IsRequired();

        builder.Property(a => a.IsEligible)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(a => a.SubmittedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasIndex(a => new { a.ProjectId, a.StudentId })
            .IsUnique();

        builder.HasOne(a => a.Project)
            .WithMany(p => p.Applications)
            .HasForeignKey(a => a.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Student)
            .WithMany(s => s.Applications)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
