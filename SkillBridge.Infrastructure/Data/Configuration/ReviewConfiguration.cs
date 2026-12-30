using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.SubmissionId);

        builder.HasIndex(r => r.SubmissionId)
            .IsUnique();

        builder.Property(r => r.MentorId);

        builder.Property(r => r.Decision)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.Feedback)
            .IsRequired();

        builder.Property(r => r.ReviewedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasOne(r => r.Submission)
            .WithOne(s => s.Review)
            .HasForeignKey<Review>(r => r.SubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Mentor)
            .WithMany(m => m.Reviews)
            .HasForeignKey(r => r.MentorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
