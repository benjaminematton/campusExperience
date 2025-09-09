using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using CampusExperiences.Domain.Entities;
using CampusExperiences.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Commands.Bookings;

public record CreateBookingCommand(
    Guid ExperienceId,
    Guid StudentId,
    int Quantity,
    string IdempotencyKey) : IRequest<Result<Guid>>;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.ExperienceId)
            .NotEmpty();

        RuleFor(x => x.StudentId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .LessThanOrEqualTo(10);

        RuleFor(x => x.IdempotencyKey)
            .NotEmpty()
            .MaximumLength(100);
    }
}

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public CreateBookingCommandHandler(
        IApplicationDbContext context,
        ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<Result<Guid>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        // Check idempotency
        var idempotencyResult = await _cacheService.GetIdempotencyResultAsync(
            $"booking:{request.IdempotencyKey}", cancellationToken);

        if (idempotencyResult.IsSuccess && idempotencyResult.Value != null)
        {
            if (Guid.TryParse(idempotencyResult.Value, out var existingBookingId))
            {
                return Result.Success(existingBookingId);
            }
        }

        // Get experience with business and institution
        var experience = await _context.Experiences
            .Include(e => e.Business)
            .ThenInclude(b => b.Institution)
            .FirstOrDefaultAsync(e => e.Id == request.ExperienceId && !e.IsDeleted, cancellationToken);

        if (experience == null)
        {
            return Result.Failure<Guid>("Experience not found");
        }

        if (!experience.IsActive || !experience.IsUpcoming)
        {
            return Result.Failure<Guid>("Experience is not available for booking");
        }

        // Get student
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == request.StudentId && !s.IsDeleted, cancellationToken);

        if (student == null)
        {
            return Result.Failure<Guid>("Student not found");
        }

        if (!student.CanBookExperience(experience))
        {
            return Result.Failure<Guid>("Student cannot book this experience");
        }

        // Try to hold seats in Redis
        var seatHoldResult = await _cacheService.TryHoldSeatsAsync(
            request.ExperienceId,
            request.Quantity,
            TimeSpan.FromMinutes(10),
            cancellationToken);

        if (!seatHoldResult.IsSuccess || !seatHoldResult.Value)
        {
            return Result.Failure<Guid>("Unable to reserve seats - experience may be full or temporarily unavailable");
        }

        try
        {
            // Check capacity in database (double-check after Redis hold)
            if (!experience.CanReserveSeats(request.Quantity))
            {
                await _cacheService.ReleaseSeatsAsync(request.ExperienceId, request.Quantity, cancellationToken);
                return Result.Failure<Guid>("Insufficient capacity available");
            }

            // Calculate pricing
            var totalAmount = experience.CalculatePrice(request.Quantity, true); // Assume student discount applies
            var regularAmount = experience.CalculatePrice(request.Quantity, false);
            var discountAmount = regularAmount.Subtract(totalAmount);

            // Create booking
            var booking = Booking.Create(
                request.ExperienceId,
                request.StudentId,
                request.Quantity,
                totalAmount,
                discountAmount);

            // Reserve seats in database
            experience.ReserveSeats(request.Quantity);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync(cancellationToken);

            // Set idempotency result
            await _cacheService.TrySetIdempotencyKeyAsync(
                $"booking:{request.IdempotencyKey}",
                booking.Id.ToString(),
                TimeSpan.FromHours(24),
                cancellationToken);

            return Result.Success(booking.Id);
        }
        catch (Exception ex)
        {
            // Release held seats on error
            await _cacheService.ReleaseSeatsAsync(request.ExperienceId, request.Quantity, cancellationToken);
            return Result.Failure<Guid>($"Failed to create booking: {ex.Message}");
        }
    }
}
