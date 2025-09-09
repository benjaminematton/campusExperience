using CampusExperiences.Domain.Common;
using CampusExperiences.Domain.ValueObjects;

namespace CampusExperiences.Domain.Entities;

public class Experience : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public int BookedSeats { get; private set; } = 0;
    public Money Price { get; private set; } = Money.Zero("USD");
    public bool HasStudentDiscount { get; private set; }
    public decimal StudentDiscountPercentage { get; private set; }
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string? Instructions { get; private set; }
    public bool IsActive { get; private set; } = true;
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // Navigation properties
    public Guid BusinessId { get; private set; }
    public Business Business { get; private set; } = null!;

    private readonly List<ImageRef> _images = new();
    public IReadOnlyCollection<ImageRef> Images => _images.AsReadOnly();

    private readonly List<Booking> _bookings = new();
    public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

    private readonly List<Review> _reviews = new();
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

    public int AvailableSeats => Capacity - BookedSeats;
    public bool HasAvailableSeats => AvailableSeats > 0;
    public bool IsUpcoming => StartAt > DateTime.UtcNow;
    public bool IsInProgress => DateTime.UtcNow >= StartAt && DateTime.UtcNow <= EndAt;
    public bool IsCompleted => DateTime.UtcNow > EndAt;

    private Experience() { } // EF Core constructor

    public static Experience Create(
        string title,
        string description,
        string category,
        int capacity,
        Money price,
        DateTime startAt,
        DateTime endAt,
        string location,
        Guid businessId,
        bool hasStudentDiscount = false,
        decimal studentDiscountPercentage = 0,
        string? instructions = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty", nameof(title));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty", nameof(description));

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be null or empty", nameof(category));

        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero", nameof(capacity));

        if (startAt <= DateTime.UtcNow)
            throw new ArgumentException("Start time must be in the future", nameof(startAt));

        if (endAt <= startAt)
            throw new ArgumentException("End time must be after start time", nameof(endAt));

        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be null or empty", nameof(location));

        if (businessId == Guid.Empty)
            throw new ArgumentException("Business ID cannot be empty", nameof(businessId));

        if (hasStudentDiscount && (studentDiscountPercentage <= 0 || studentDiscountPercentage > 100))
            throw new ArgumentException("Student discount percentage must be between 0 and 100", nameof(studentDiscountPercentage));

        return new Experience
        {
            Title = title,
            Description = description,
            Category = category,
            Capacity = capacity,
            Price = price,
            StartAt = startAt,
            EndAt = endAt,
            Location = location,
            BusinessId = businessId,
            HasStudentDiscount = hasStudentDiscount,
            StudentDiscountPercentage = studentDiscountPercentage,
            Instructions = instructions
        };
    }

    public void UpdateDetails(
        string title,
        string description,
        string category,
        int capacity,
        Money price,
        DateTime startAt,
        DateTime endAt,
        string location,
        bool hasStudentDiscount = false,
        decimal studentDiscountPercentage = 0,
        string? instructions = null)
    {
        if (IsCompleted)
            throw new InvalidOperationException("Cannot update completed experience");

        if (BookedSeats > 0 && capacity < BookedSeats)
            throw new InvalidOperationException("Cannot reduce capacity below current bookings");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty", nameof(title));

        Title = title;
        Description = description;
        Category = category;
        Capacity = capacity;
        Price = price;
        StartAt = startAt;
        EndAt = endAt;
        Location = location;
        HasStudentDiscount = hasStudentDiscount;
        StudentDiscountPercentage = studentDiscountPercentage;
        Instructions = instructions;
        MarkAsUpdated();
    }

    public void AddImage(ImageRef image)
    {
        if (_images.Count >= 10) // Limit to 10 images
            throw new InvalidOperationException("Cannot add more than 10 images to an experience");

        _images.Add(image);
        MarkAsUpdated();
    }

    public void RemoveImage(ImageRef image)
    {
        _images.Remove(image);
        MarkAsUpdated();
    }

    public bool CanReserveSeats(int quantity)
    {
        return IsActive && IsUpcoming && AvailableSeats >= quantity;
    }

    public void ReserveSeats(int quantity)
    {
        if (!CanReserveSeats(quantity))
            throw new InvalidOperationException("Cannot reserve the requested number of seats");

        BookedSeats += quantity;
        MarkAsUpdated();
    }

    public void ReleaseSeats(int quantity)
    {
        if (quantity > BookedSeats)
            throw new InvalidOperationException("Cannot release more seats than are booked");

        BookedSeats -= quantity;
        MarkAsUpdated();
    }

    public Money CalculatePrice(int quantity, bool isStudent)
    {
        var unitPrice = Price;
        
        if (isStudent && HasStudentDiscount)
        {
            var discountAmount = unitPrice.Multiply(StudentDiscountPercentage / 100);
            unitPrice = unitPrice.Subtract(discountAmount);
        }

        return unitPrice.Multiply(quantity);
    }

    public void Deactivate()
    {
        if (BookedSeats > 0)
            throw new InvalidOperationException("Cannot deactivate experience with active bookings");

        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
    }

    public void AddReview(Review review)
    {
        _reviews.Add(review);
    }
}
