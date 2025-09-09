using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Queries.Bookings;

public record BookingDto(
    Guid Id,
    Guid ExperienceId,
    string ExperienceTitle,
    DateTime ExperienceStartAt,
    DateTime ExperienceEndAt,
    string ExperienceLocation,
    int Quantity,
    decimal TotalAmountCents,
    decimal DiscountAmountCents,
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

public record GetBookingByIdQuery(Guid BookingId) : IRequest<Result<BookingDto>>;

public class GetBookingByIdQueryValidator : AbstractValidator<GetBookingByIdQuery>
{
    public GetBookingByIdQueryValidator()
    {
        RuleFor(x => x.BookingId)
            .NotEmpty();
    }
}

public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, Result<BookingDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBookingByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<BookingDto>> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Experience)
                .Where(b => b.Id == request.BookingId && !b.IsDeleted)
                .Select(b => new BookingDto(
                    b.Id,
                    b.ExperienceId,
                    b.Experience.Title,
                    b.Experience.StartAt,
                    b.Experience.EndAt,
                    b.Experience.Location,
                    b.Quantity,
                    b.TotalAmount.ToCents(),
                    b.DiscountAmount.ToCents(),
                    b.TotalAmount.Currency,
                    b.Status.ToString(),
                    b.PaymentIntentId,
                    b.QrCodeUrl,
                    b.ConfirmedAt,
                    b.CancelledAt,
                    b.CancellationReason,
                    b.IsCheckedIn,
                    b.CheckedInAt,
                    b.CreatedAt))
                .FirstOrDefaultAsync(cancellationToken);

            if (booking == null)
            {
                return Result.Failure<BookingDto>("Booking not found");
            }

            return Result.Success(booking);
        }
        catch (Exception ex)
        {
            return Result.Failure<BookingDto>($"Failed to get booking: {ex.Message}");
        }
    }
}
