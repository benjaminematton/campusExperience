using System.ComponentModel.DataAnnotations;

namespace CampusExperiences.Api.Models;

// Business models
public record CreateBusinessRequest(
    [Required] string Name,
    [Required] string Description,
    [Required] [EmailAddress] string ContactEmail,
    [Required] string ContactPhone,
    [Required] Guid InstitutionId,
    string? Website = null,
    string? LogoUrl = null);

// Experience models
public record CreateExperienceRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] string Category,
    [Required] [Range(1, 10000)] int Capacity,
    [Required] [Range(0, double.MaxValue)] decimal PriceAmount,
    [Required] [StringLength(3, MinimumLength = 3)] string Currency,
    [Required] DateTime StartAt,
    [Required] DateTime EndAt,
    [Required] string Location,
    bool HasStudentDiscount = false,
    [Range(0, 100)] decimal StudentDiscountPercentage = 0,
    string? Instructions = null);

public record UpdateExperienceRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] string Category,
    [Required] [Range(1, 10000)] int Capacity,
    [Required] [Range(0, double.MaxValue)] decimal PriceAmount,
    [Required] [StringLength(3, MinimumLength = 3)] string Currency,
    [Required] DateTime StartAt,
    [Required] DateTime EndAt,
    [Required] string Location,
    bool HasStudentDiscount = false,
    [Range(0, 100)] decimal StudentDiscountPercentage = 0,
    string? Instructions = null);

// Booking models
public record CreateBookingRequest(
    [Required] Guid ExperienceId,
    [Required] [Range(1, 10)] int Quantity);

public record BookingResponse(
    Guid Id,
    Guid ExperienceId,
    string ExperienceTitle,
    DateTime ExperienceStartAt,
    DateTime ExperienceEndAt,
    string ExperienceLocation,
    int Quantity,
    int TotalCents,
    int DiscountCents,
    string Currency,
    string Status,
    string? PaymentIntentId,
    string? QrCodeUrl,
    DateTime? ConfirmedAt,
    DateTime? CancelledAt,
    string? CancellationReason,
    bool IsCheckedIn,
    DateTime? CheckedInAt,
    DateTime CreatedAt);

// Payment models
public record CreatePaymentIntentRequest(
    [Required] Guid BookingId);

public record CreatePaymentIntentResponse(
    string ClientSecret);

// Review models
public record CreateReviewRequest(
    [Required] Guid ExperienceId,
    [Required] Guid BookingId,
    [Required] [Range(1, 5)] int Rating,
    [Required] string Comment,
    bool IsAnonymous = false);

// Check-in models
public record CheckInRequest(
    [Required] string QrSignature);

// Common response models
public record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Error = null,
    Dictionary<string, string[]>? ValidationErrors = null);

public static class ApiResponse
{
    public static ApiResponse<T> Success<T>(T data) => new(true, data);
    
    public static ApiResponse<T> Failure<T>(string error) => new(false, default, error);
    
    public static ApiResponse<T> ValidationFailure<T>(Dictionary<string, string[]> errors) => 
        new(false, default, "Validation failed", errors);
}
