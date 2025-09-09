using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.ToTable("businesses");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(b => b.ContactEmail)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(b => b.ContactPhone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.Website)
            .HasMaxLength(500);

        builder.Property(b => b.LogoUrl)
            .HasMaxLength(500);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.StripeAccountId)
            .HasMaxLength(100);

        builder.Property(b => b.RejectionReason)
            .HasMaxLength(1000);

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.UpdatedAt);

        builder.Property(b => b.IsDeleted)
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(b => b.ContactEmail).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.InstitutionId);
        builder.HasIndex(b => b.IsDeleted);
        builder.HasIndex(b => b.StripeAccountId);

        // Global query filter for soft delete
        builder.HasQueryFilter(b => !b.IsDeleted);

        // Navigation properties
        builder.HasOne(b => b.Institution)
            .WithMany(i => i.Businesses)
            .HasForeignKey(b => b.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Experiences)
            .WithOne(e => e.Business)
            .HasForeignKey(e => e.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
