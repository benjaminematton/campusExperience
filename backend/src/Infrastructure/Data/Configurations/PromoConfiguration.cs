using CampusExperiences.Domain.Entities;
using CampusExperiences.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class PromoConfiguration : IEntityTypeConfiguration<Promo>
{
    public void Configure(EntityTypeBuilder<Promo> builder)
    {
        builder.ToTable("promos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(p => p.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Value)
            .HasPrecision(18, 2)
            .IsRequired();

        // DateRange value object
        builder.OwnsOne(p => p.ValidityPeriod, period =>
        {
            period.Property(d => d.StartDate)
                .HasColumnName("valid_from")
                .IsRequired();
            
            period.Property(d => d.EndDate)
                .HasColumnName("valid_until")
                .IsRequired();
        });

        // Money value objects
        builder.OwnsOne(p => p.MaxDiscountAmount, amount =>
        {
            amount.Property(a => a.Amount)
                .HasColumnName("max_discount_amount")
                .HasPrecision(18, 2);
            
            amount.Property(a => a.Currency)
                .HasColumnName("max_discount_currency")
                .HasMaxLength(3);
        });

        builder.OwnsOne(p => p.MinOrderAmount, amount =>
        {
            amount.Property(a => a.Amount)
                .HasColumnName("min_order_amount")
                .HasPrecision(18, 2);
            
            amount.Property(a => a.Currency)
                .HasColumnName("min_order_currency")
                .HasMaxLength(3);
        });

        builder.Property(p => p.UsageLimit)
            .IsRequired();

        builder.Property(p => p.UsedCount)
            .HasDefaultValue(0);

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.Property(p => p.IsDeleted)
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(p => p.Code).IsUnique();
        builder.HasIndex(p => p.ExperienceId);
        builder.HasIndex(p => p.BusinessId);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => p.IsDeleted);

        // Global query filter for soft delete
        builder.HasQueryFilter(p => !p.IsDeleted);

        // Navigation properties
        builder.HasOne(p => p.Experience)
            .WithMany()
            .HasForeignKey(p => p.ExperienceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Business)
            .WithMany()
            .HasForeignKey(p => p.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
