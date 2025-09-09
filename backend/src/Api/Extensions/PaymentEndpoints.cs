using CampusExperiences.Api.Models;
using CampusExperiences.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusExperiences.Api.Extensions;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/payments")
            .WithTags("Payments")
            .WithOpenApi();

        group.MapPost("intent", CreatePaymentIntent)
            .WithName("CreatePaymentIntent")
            .WithSummary("Create a payment intent for a booking")
            .RequireAuthorization("Student")
            .Produces<ApiResponse<CreatePaymentIntentResponse>>(200)
            .Produces<ApiResponse<CreatePaymentIntentResponse>>(400)
            .Produces(401)
            .Produces(403);

        group.MapPost("webhooks/stripe", HandleStripeWebhook)
            .WithName("HandleStripeWebhook")
            .WithSummary("Handle Stripe webhook events")
            .AllowAnonymous()
            .Produces<ApiResponse<object>>(200)
            .Produces<ApiResponse<object>>(400);
    }

    private static async Task<IResult> CreatePaymentIntent(
        [FromBody] CreatePaymentIntentRequest request,
        [FromServices] IMediator mediator,
        [FromServices] IApplicationDbContext context,
        [FromServices] IPaymentsService paymentsService,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var studentIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(studentIdClaim, out var studentId))
        {
            return Results.BadRequest(ApiResponse.Failure<CreatePaymentIntentResponse>("Invalid student ID"));
        }

        // Get booking with experience and business
        var booking = await context.Bookings
            .Include(b => b.Experience)
            .ThenInclude(e => e.Business)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId && b.StudentId == studentId && !b.IsDeleted, cancellationToken);

        if (booking == null)
        {
            return Results.NotFound(ApiResponse.Failure<CreatePaymentIntentResponse>("Booking not found"));
        }

        if (booking.Status != CampusExperiences.Domain.Entities.BookingStatus.Pending)
        {
            return Results.BadRequest(ApiResponse.Failure<CreatePaymentIntentResponse>("Booking is not in pending status"));
        }

        if (string.IsNullOrEmpty(booking.Experience.Business.StripeAccountId))
        {
            return Results.BadRequest(ApiResponse.Failure<CreatePaymentIntentResponse>("Business Stripe account not configured"));
        }

        // Calculate application fee (e.g., 5% of total amount)
        var applicationFeeAmount = (int)(booking.TotalAmount.ToCents() * 0.05m);

        var result = await paymentsService.CreatePaymentIntentAsync(
            booking.Id,
            booking.TotalAmount.ToCents(),
            booking.TotalAmount.Currency.ToLowerInvariant(),
            booking.Experience.Business.StripeAccountId,
            applicationFeeAmount,
            cancellationToken);

        if (result.IsSuccess)
        {
            // Update booking with payment intent ID
            booking.SetPaymentIntent(result.Value.Split('_')[0] + "_" + result.Value.Split('_')[1]); // Extract PI ID from client secret
            await context.SaveChangesAsync(cancellationToken);

            var response = new CreatePaymentIntentResponse(result.Value);
            return Results.Ok(ApiResponse.Success(response));
        }

        return Results.BadRequest(ApiResponse.Failure<CreatePaymentIntentResponse>(result.Error));
    }

    private static async Task<IResult> HandleStripeWebhook(
        [FromServices] IPaymentsService paymentsService,
        [FromHeader(Name = "Stripe-Signature")] string? signature,
        HttpContext context)
    {
        if (string.IsNullOrEmpty(signature))
        {
            return Results.BadRequest(ApiResponse.Failure<object>("Missing Stripe signature"));
        }

        using var reader = new StreamReader(context.Request.Body);
        var payload = await reader.ReadToEndAsync();

        var result = await paymentsService.HandleWebhookAsync(payload, signature, context.RequestAborted);

        if (result.IsSuccess)
        {
            return Results.Ok(ApiResponse.Success<object>(new { Message = "Webhook processed successfully" }));
        }

        return Results.BadRequest(ApiResponse.Failure<object>(result.Error));
    }
}
