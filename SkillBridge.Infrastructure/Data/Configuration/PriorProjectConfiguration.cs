using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class PriorProjectConfiguration : IEntityTypeConfiguration<PriorProject>
{
    public void Configure(EntityTypeBuilder<PriorProject> builder)
    {
        builder.ToTable("priorProjects");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.StudentId);

        builder.Property(p => p.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Description);

        builder.HasOne(p => p.Student)
            .WithMany(s => s.PriorProjects)
            .HasForeignKey(p => p.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Skills)
            .WithMany(s => s.PriorProjects)
            .UsingEntity<Dictionary<string, object>>(
                "priorProjectSkills",
                right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<PriorProject>().WithMany().HasForeignKey("PriorProjectId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("PriorProjectId", "SkillId"));
    }
}
