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

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("teamMembers");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.TeamId);

        builder.Property(m => m.ApplicationId);

        builder.HasIndex(m => m.ApplicationId)
            .IsUnique();

        builder.Property(m => m.RoleTitle)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasDefaultValue(MemberStatus.Invited)
            .IsRequired();

        builder.Property(m => m.JoinedAt);

        builder.HasOne(m => m.Team)
            .WithMany(t => t.Members)
            .HasForeignKey(m => m.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Application)
            .WithOne(a => a.TeamMember)
            .HasForeignKey<TeamMember>(m => m.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.CompletionSkills)
            .WithMany(s => s.CompletionTeamMembers)
            .UsingEntity<Dictionary<string, object>>(
                "completionSkills",
                right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId").OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<TeamMember>().WithMany().HasForeignKey("TeamMemberId").OnDelete(DeleteBehavior.Cascade),
                join => join.HasKey("TeamMemberId", "SkillId"));
    }
}
