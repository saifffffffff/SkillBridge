using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class OrganizationMemberConfiguration : IEntityTypeConfiguration<OrganizationMember>
{
    public void Configure(EntityTypeBuilder<OrganizationMember> builder)
    {
        builder.ToTable("organizationMembers");
        builder.HasKey(m => m.UserId);

        builder.Property(m => m.UserId)
            .ValueGeneratedNever();

        builder.Property(m => m.OrganizationId)
            .IsRequired();

        builder.Property(m => m.CanEmploy)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(m => m.CanMentor)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(m => m.Expertise);

        builder.Property(m => m.MaxTeams)
            .HasDefaultValue(3)
            .IsRequired();

        builder.HasOne(m => m.User)
            .WithOne(u => u.OrganizationMember)
            .HasForeignKey<OrganizationMember>(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Organization)
            .WithMany(o => o.Members)
            .HasForeignKey(m => m.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
