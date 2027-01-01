using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Infrastructure.Data.Configuration;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("organizations");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedOnAdd();

        builder.Property(o => o.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(o => o.Industry)
            .HasMaxLength(100);

        builder.Property(o => o.Website)
            .HasMaxLength(255);
    }
}
