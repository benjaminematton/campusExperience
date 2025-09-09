using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Rating)
            .IsRequired();

        builder.Property(r => r.Comment)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(r => r.IsAnonymous)
            .HasDefaultValue(false);

        builder.Property(r => r.IsApproved)
            .HasDefaultValue(false);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        builder.Property(r => r.IsDeleted)
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(r => r.ExperienceId);
        builder.HasIndex(r => r.StudentId);
        builder.HasIndex(r => r.BookingId);
        builder.HasIndex(r => r.Rating);
        builder.HasIndex(r => r.IsApproved);
        builder.HasIndex(r => r.IsDeleted);

        // Unique constraint - one review per booking
        builder.HasIndex(r => r.BookingId).IsUnique();

        // Global query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);

        // Navigation properties
        builder.HasOne(r => r.Experience)
            .WithMany(e => e.Reviews)
            .HasForeignKey(r => r.ExperienceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Student)
            .WithMany(s => s.Reviews)
            .HasForeignKey(r => r.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Booking)
            .WithOne()
            .HasForeignKey<Review>(r => r.BookingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
