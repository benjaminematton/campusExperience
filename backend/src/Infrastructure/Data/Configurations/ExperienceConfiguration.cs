using CampusExperiences.Domain.Entities;
using CampusExperiences.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        builder.ToTable("experiences");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(e => e.Category)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.Capacity)
            .IsRequired();

        builder.Property(e => e.BookedSeats)
            .HasDefaultValue(0);

        // Money value object
        builder.OwnsOne(e => e.Price, price =>
        {
            price.Property(p => p.Amount)
                .HasColumnName("price_amount")
                .HasPrecision(18, 2);
            
            price.Property(p => p.Currency)
                .HasColumnName("price_currency")
                .HasMaxLength(3);
        });

        builder.Property(e => e.HasStudentDiscount)
            .HasDefaultValue(false);

        builder.Property(e => e.StudentDiscountPercentage)
            .HasPrecision(5, 2)
            .HasDefaultValue(0);

        builder.Property(e => e.StartAt)
            .IsRequired();

        builder.Property(e => e.EndAt)
            .IsRequired();

        builder.Property(e => e.Location)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.Instructions)
            .HasMaxLength(1000);

        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        builder.Property(e => e.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(e => e.RowVersion)
            .IsRowVersion();

        // Images as JSON
        builder.OwnsMany(e => e.Images, images =>
        {
            images.ToJson();
            images.Property(i => i.Url).IsRequired();
            images.Property(i => i.AltText);
            images.Property(i => i.Width);
            images.Property(i => i.Height);
        });

        // Indexes
        builder.HasIndex(e => e.Title);
        builder.HasIndex(e => e.Category);
        builder.HasIndex(e => e.StartAt);
        builder.HasIndex(e => e.BusinessId);
        builder.HasIndex(e => e.IsActive);
        builder.HasIndex(e => e.IsDeleted);
        builder.HasIndex(e => new { e.StartAt, e.EndAt });

        // Global query filter for soft delete
        builder.HasQueryFilter(e => !e.IsDeleted);

        // Navigation properties
        builder.HasOne(e => e.Business)
            .WithMany(b => b.Experiences)
            .HasForeignKey(e => e.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Bookings)
            .WithOne(b => b.Experience)
            .HasForeignKey(b => b.ExperienceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Reviews)
            .WithOne(r => r.Experience)
            .HasForeignKey(r => r.ExperienceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
