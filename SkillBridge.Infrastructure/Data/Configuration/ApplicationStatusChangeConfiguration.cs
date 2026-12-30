using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class ApplicationStatusChangeConfiguration : IEntityTypeConfiguration<ApplicationStatusChange>
{
    public void Configure(EntityTypeBuilder<ApplicationStatusChange> builder)
    {
        builder.ToTable("applicationHistory");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .ValueGeneratedOnAdd();

        builder.Property(h => h.ApplicationId);

        builder.Property(h => h.ChangedById);

        builder.Property(h => h.NewStatus)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(h => h.Note);

        builder.Property(h => h.ChangedAt)
            .HasDefaultValueSql("SYSDATETIME()")
            .IsRequired();

        builder.HasOne(h => h.Application)
            .WithMany(a => a.StatusChanges)
            .HasForeignKey(h => h.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.ChangedBy)
            .WithMany(u => u.ApplicationStatusChanges)
            .HasForeignKey(h => h.ChangedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
