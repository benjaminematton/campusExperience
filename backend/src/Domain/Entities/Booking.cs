using CampusExperiences.Domain.Common;
using CampusExperiences.Domain.ValueObjects;
using CampusExperiences.Domain.Events;

namespace CampusExperiences.Domain.Entities;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public class Booking : BaseEntity
{
    public int Quantity { get; private set; }
    public Money TotalAmount { get; private set; } = Money.Zero("USD");
    public Money DiscountAmount { get; private set; } = Money.Zero("USD");
    public BookingStatus Status { get; private set; } = BookingStatus.Pending;
    public string? PaymentIntentId { get; private set; }
    public string? QrCodeUrl { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
    public bool IsCheckedIn { get; private set; } = false;
    public DateTime? CheckedInAt { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // Navigation properties
    public Guid ExperienceId { get; private set; }
    public Experience Experience { get; private set; } = null!;

    public Guid StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public bool CanBeCancelled => Status == BookingStatus.Confirmed && !Experience.IsCompleted;
    public bool CanBeCheckedIn => Status == BookingStatus.Confirmed && Experience.IsInProgress && !IsCheckedIn;

    private Booking() { } // EF Core constructor

    public static Booking Create(
        Guid experienceId,
        Guid studentId,
        int quantity,
        Money totalAmount,
        Money discountAmount)
    {
        if (experienceId == Guid.Empty)
            throw new ArgumentException("Experience ID cannot be empty", nameof(experienceId));

        if (studentId == Guid.Empty)
            throw new ArgumentException("Student ID cannot be empty", nameof(studentId));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        if (totalAmount.Amount < 0)
            throw new ArgumentException("Total amount cannot be negative", nameof(totalAmount));

        if (discountAmount.Amount < 0)
            throw new ArgumentException("Discount amount cannot be negative", nameof(discountAmount));

        if (totalAmount.Currency != discountAmount.Currency)
            throw new ArgumentException("Total amount and discount amount must have the same currency");

        return new Booking
        {
            ExperienceId = experienceId,
            StudentId = studentId,
            Quantity = quantity,
            TotalAmount = totalAmount,
            DiscountAmount = discountAmount,
            Status = BookingStatus.Pending
        };
    }

    public void SetPaymentIntent(string paymentIntentId)
    {
        if (string.IsNullOrWhiteSpace(paymentIntentId))
            throw new ArgumentException("Payment intent ID cannot be null or empty", nameof(paymentIntentId));

        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException("Can only set payment intent for pending bookings");

        PaymentIntentId = paymentIntentId;
        MarkAsUpdated();
    }

    public void Confirm(string? qrCodeUrl = null)
    {
        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException("Can only confirm pending bookings");

        Status = BookingStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;
        QrCodeUrl = qrCodeUrl;
        MarkAsUpdated();

        AddDomainEvent(new BookingConfirmedEvent(Id, ExperienceId, StudentId, Quantity));
    }

    public void Cancel(string reason)
    {
        if (!CanBeCancelled)
            throw new InvalidOperationException("Booking cannot be cancelled");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason cannot be null or empty", nameof(reason));

        Status = BookingStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
        CancellationReason = reason;
        MarkAsUpdated();

        AddDomainEvent(new BookingCancelledEvent(Id, ExperienceId, StudentId, Quantity, reason));
    }

    public void CheckIn()
    {
        if (!CanBeCheckedIn)
            throw new InvalidOperationException("Booking cannot be checked in");

        IsCheckedIn = true;
        CheckedInAt = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public void UpdateQrCodeUrl(string qrCodeUrl)
    {
        if (string.IsNullOrWhiteSpace(qrCodeUrl))
            throw new ArgumentException("QR code URL cannot be null or empty", nameof(qrCodeUrl));

        if (Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Can only update QR code URL for confirmed bookings");

        QrCodeUrl = qrCodeUrl;
        MarkAsUpdated();
    }
}
