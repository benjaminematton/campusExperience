using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Entities;

public class Review : BaseEntity
{
    public int Rating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public bool IsAnonymous { get; private set; }
    public bool IsApproved { get; private set; } = false;
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedBy { get; private set; }

    // Navigation properties
    public Guid ExperienceId { get; private set; }
    public Experience Experience { get; private set; } = null!;

    public Guid StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public Guid BookingId { get; private set; }
    public Booking Booking { get; private set; } = null!;

    private Review() { } // EF Core constructor

    public static Review Create(
        Guid experienceId,
        Guid studentId,
        Guid bookingId,
        int rating,
        string comment,
        bool isAnonymous = false)
    {
        if (experienceId == Guid.Empty)
            throw new ArgumentException("Experience ID cannot be empty", nameof(experienceId));

        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID cannot be empty", nameof(studentId));

        if (bookingId == Guid.Empty)
            throw new ArgumentException("Booking ID cannot be empty", nameof(bookingId));

        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(rating));

        if (string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException("Comment cannot be null or empty", nameof(comment));

        return new Review
        {
            ExperienceId = experienceId,
            StudentId = studentId,
            BookingId = bookingId,
            Rating = rating,
            Comment = comment,
            IsAnonymous = isAnonymous
        };
    }

    public void UpdateReview(int rating, string comment, bool isAnonymous = false)
    {
        if (IsApproved)
            throw new InvalidOperationException("Cannot update approved review");

        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(rating));

        if (string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException("Comment cannot be null or empty", nameof(comment));

        Rating = rating;
        Comment = comment;
        IsAnonymous = isAnonymous;
        MarkAsUpdated();
    }

    public void Approve(Guid approvedBy)
    {
        if (IsApproved)
            throw new InvalidOperationException("Review is already approved");

        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedBy = approvedBy;
        MarkAsUpdated();
    }

    public void Unapprove()
    {
        IsApproved = false;
        ApprovedAt = null;
        ApprovedBy = null;
        MarkAsUpdated();
    }
}
