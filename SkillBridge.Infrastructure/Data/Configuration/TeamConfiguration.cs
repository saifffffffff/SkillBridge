using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("teams");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.Property(t => t.ProjectId);

        builder.HasIndex(t => t.ProjectId)
            .IsUnique();

        builder.Property(t => t.MentorId);

        builder.Property(t => t.FormedById);

        builder.Property(t => t.SharedDeliverables);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasOne(t => t.Project)
            .WithOne(p => p.Team)
            .HasForeignKey<Team>(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Mentor)
            .WithMany(m => m.MentoredTeams)
            .HasForeignKey(t => t.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.FormedBy)
            .WithMany(u => u.FormedTeams)
            .HasForeignKey(t => t.FormedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
