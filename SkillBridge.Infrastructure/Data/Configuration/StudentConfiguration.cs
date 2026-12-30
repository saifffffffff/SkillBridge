using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("studentProfiles");
        builder.HasKey(s => s.UserId);

        builder.Property(s => s.UserId)
            .ValueGeneratedNever();

        builder.Property(s => s.UniversityNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(s => s.UniversityNumber)
            .IsUnique();

        builder.Property(s => s.Major)
            .HasMaxLength(100);

        builder.Property(s => s.AvailableFrom);

        builder.Property(s => s.AvailableTo);

        builder.Property(s => s.WeeklyHours);

        builder.Property(s => s.Interests)
            .HasMaxLength(500);

        builder.HasOne(s => s.User)
            .WithOne(u => u.Student)
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
