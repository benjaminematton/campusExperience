using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Quantity)
            .IsRequired();

        // Money value objects
        builder.OwnsOne(b => b.TotalAmount, amount =>
        {
            amount.Property(a => a.Amount)
                .HasColumnName("total_amount")
                .HasPrecision(18, 2);
            
            amount.Property(a => a.Currency)
                .HasColumnName("total_currency")
                .HasMaxLength(3);
        });

        builder.OwnsOne(b => b.DiscountAmount, amount =>
        {
            amount.Property(a => a.Amount)
                .HasColumnName("discount_amount")
                .HasPrecision(18, 2);
            
            amount.Property(a => a.Currency)
                .HasColumnName("discount_currency")
                .HasMaxLength(3);
        });

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.PaymentIntentId)
            .HasMaxLength(100);

        builder.Property(b => b.QrCodeUrl)
            .HasMaxLength(500);

        builder.Property(b => b.CancellationReason)
            .HasMaxLength(500);

        builder.Property(b => b.IsCheckedIn)
            .HasDefaultValue(false);

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.UpdatedAt);

        builder.Property(b => b.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(b => b.RowVersion)
            .IsRowVersion();

        // Indexes
        builder.HasIndex(b => b.ExperienceId);
        builder.HasIndex(b => b.StudentId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.PaymentIntentId);
        builder.HasIndex(b => b.IsDeleted);
        builder.HasIndex(b => b.CreatedAt);

        // Global query filter for soft delete
        builder.HasQueryFilter(b => !b.IsDeleted);

        // Navigation properties
        builder.HasOne(b => b.Experience)
            .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.ExperienceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Student)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => b.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
