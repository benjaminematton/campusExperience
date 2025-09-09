using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusExperiences.Infrastructure.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Email)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(s => s.Phone)
            .HasMaxLength(20);

        builder.Property(s => s.StudentId)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.GraduationYear)
            .IsRequired();

        builder.Property(s => s.Major)
            .HasMaxLength(200);

        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt);

        builder.Property(s => s.IsDeleted)
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(s => s.Email).IsUnique();
        builder.HasIndex(s => new { s.StudentId, s.InstitutionId }).IsUnique();
        builder.HasIndex(s => s.InstitutionId);
        builder.HasIndex(s => s.IsDeleted);
        builder.HasIndex(s => s.IsActive);

        // Global query filter for soft delete
        builder.HasQueryFilter(s => !s.IsDeleted);

        // Navigation properties
        builder.HasOne(s => s.Institution)
            .WithMany(i => i.Students)
            .HasForeignKey(s => s.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Bookings)
            .WithOne(b => b.Student)
            .HasForeignKey(b => b.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Reviews)
            .WithOne(r => r.Student)
            .HasForeignKey(r => r.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
