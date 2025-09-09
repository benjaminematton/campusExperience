using CampusExperiences.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Institution> Institutions { get; }
    DbSet<Business> Businesses { get; }
    DbSet<Experience> Experiences { get; }
    DbSet<Student> Students { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Promo> Promos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
