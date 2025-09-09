using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Entities;

public class Student : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string StudentId { get; private set; } = string.Empty;
    public int GraduationYear { get; private set; }
    public string? Major { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public Guid InstitutionId { get; private set; }
    public Institution Institution { get; private set; } = null!;

    private readonly List<Booking> _bookings = new();
    public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

    private readonly List<Review> _reviews = new();
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}";

    private Student() { } // EF Core constructor

    public static Student Create(
        string firstName,
        string lastName,
        string email,
        string studentId,
        int graduationYear,
        Guid institutionId,
        string? phone = null,
        string? major = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));

        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException("Student ID cannot be null or empty", nameof(studentId));

        if (graduationYear < DateTime.Now.Year)
            throw new ArgumentException("Graduation year cannot be in the past", nameof(graduationYear));

        if (institutionId == Guid.Empty)
            throw new ArgumentException("Institution ID cannot be empty", nameof(institutionId));

        return new Student
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            StudentId = studentId,
            GraduationYear = graduationYear,
            InstitutionId = institutionId,
            Phone = phone,
            Major = major
        };
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        string email,
        string? phone = null,
        string? major = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Major = major;
        MarkAsUpdated();
    }

    public void UpdateGraduationYear(int graduationYear)
    {
        if (graduationYear < DateTime.Now.Year)
            throw new ArgumentException("Graduation year cannot be in the past", nameof(graduationYear));

        GraduationYear = graduationYear;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public bool CanBookExperience(Experience experience)
    {
        if (!IsActive)
            return false;

        // Students can only book experiences at their institution
        return InstitutionId == experience.Business.InstitutionId;
    }

    public void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
        MarkAsUpdated();
    }

    public void AddReview(Review review)
    {
        _reviews.Add(review);
        MarkAsUpdated();
    }
}
