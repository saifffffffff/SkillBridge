using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class SkillEvidenceConfiguration : IEntityTypeConfiguration<SkillEvidence>
{
    public void Configure(EntityTypeBuilder<SkillEvidence> builder)
    {
        builder.ToTable("skillEvidence");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.StudentId);

        builder.Property(e => e.SkillId);

        builder.Property(e => e.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.Url)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(e => e.StudentSkill)
            .WithMany(ss => ss.SkillEvidences)
            .HasForeignKey(e => new { e.StudentId, e.SkillId })
            .OnDelete(DeleteBehavior.Cascade);
    }
}
