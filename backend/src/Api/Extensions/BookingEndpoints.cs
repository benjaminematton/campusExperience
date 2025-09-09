using CampusExperiences.Api.Models;
using CampusExperiences.Application.Commands.Bookings;
using CampusExperiences.Application.Queries.Bookings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace CampusExperiences.Api.Extensions;

public static class BookingEndpoints
{
    public static void MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/bookings")
            .WithTags("Bookings")
            .WithOpenApi();

        group.MapPost("", CreateBooking)
            .WithName("CreateBooking")
            .WithSummary("Create a new booking (Student only)")
            .RequireAuthorization("Student")
            .RequireRateLimiting("bookings")
            .Produces<ApiResponse<Guid>>(201)
            .Produces<ApiResponse<Guid>>(400)
            .Produces(401)
            .Produces(403)
            .Produces(429);

        group.MapGet("{id:guid}", GetBookingById)
            .WithName("GetBookingById")
            .WithSummary("Get booking by ID")
            .RequireAuthorization()
            .Produces<ApiResponse<BookingResponse>>()
            .Produces<ApiResponse<BookingResponse>>(404)
            .Produces(401);

        group.MapGet("/me", GetMyBookings)
            .WithName("GetMyBookings")
            .WithSummary("Get current user's bookings")
            .RequireAuthorization("Student")
            .Produces<ApiResponse<IReadOnlyList<BookingResponse>>>()
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> CreateBooking(
        [FromBody] CreateBookingRequest request,
        [FromServices] IMediator mediator,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return Results.BadRequest(ApiResponse.Failure<Guid>("Idempotency-Key header is required"));
        }

        var studentIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(studentIdClaim, out var studentId))
        {
            return Results.BadRequest(ApiResponse.Failure<Guid>("Invalid student ID"));
        }

        var command = new CreateBookingCommand(
            request.ExperienceId,
            studentId,
            request.Quantity,
            idempotencyKey);

        var result = await mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/v1/bookings/{result.Value}",
                ApiResponse.Success(result.Value));
        }

        return Results.BadRequest(ApiResponse.Failure<Guid>(result.Error));
    }

    private static async Task<IResult> GetBookingById(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var query = new GetBookingByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            var booking = result.Value;
            var response = new BookingResponse(
                booking.Id,
                booking.ExperienceId,
                booking.ExperienceTitle,
                booking.ExperienceStartAt,
                booking.ExperienceEndAt,
                booking.ExperienceLocation,
                booking.Quantity,
                (int)booking.TotalAmountCents,
                (int)booking.DiscountAmountCents,
                booking.Currency,
                booking.Status,
                booking.PaymentIntentId,
                booking.QrCodeUrl,
                booking.ConfirmedAt,
                booking.CancelledAt,
                booking.CancellationReason,
                booking.IsCheckedIn,
                booking.CheckedInAt,
                booking.CreatedAt);

            return Results.Ok(ApiResponse.Success(response));
        }

        return Results.NotFound(ApiResponse.Failure<BookingResponse>(result.Error));
    }

    private static async Task<IResult> GetMyBookings(
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var studentIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(studentIdClaim, out var studentId))
        {
            return Results.BadRequest(ApiResponse.Failure<IReadOnlyList<BookingResponse>>("Invalid student ID"));
        }

        // This would require implementing ListMyBookingsQuery
        return Results.Ok(ApiResponse.Success<IReadOnlyList<BookingResponse>>(new List<BookingResponse>()));
    }
}
