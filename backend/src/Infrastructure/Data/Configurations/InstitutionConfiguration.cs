using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        builder.ToTable("institutions");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(i => i.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(i => i.Address)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(i => i.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.State)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.Country)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.PostalCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(i => i.Website)
            .HasMaxLength(500);

        builder.Property(i => i.LogoUrl)
            .HasMaxLength(500);

        builder.Property(i => i.CreatedAt)
            .IsRequired();

        builder.Property(i => i.UpdatedAt);

        builder.Property(i => i.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(i => i.IsActive)
            .HasDefaultValue(true);

        // Indexes
        builder.HasIndex(i => i.Name);
        builder.HasIndex(i => new { i.City, i.State, i.Country });
        builder.HasIndex(i => i.IsDeleted);
        builder.HasIndex(i => i.IsActive);

        // Global query filter for soft delete
        builder.HasQueryFilter(i => !i.IsDeleted);

        // Navigation properties
        builder.HasMany(i => i.Businesses)
            .WithOne(b => b.Institution)
            .HasForeignKey(b => b.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.Students)
            .WithOne(s => s.Institution)
            .HasForeignKey(s => s.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
