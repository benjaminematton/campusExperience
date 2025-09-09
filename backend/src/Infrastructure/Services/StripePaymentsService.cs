using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;

namespace CampusExperiences.Infrastructure.Services;

public class StripePaymentsService : IPaymentsService
{
    private readonly ILogger<StripePaymentsService> _logger;
    private readonly string _webhookSecret;

    public StripePaymentsService(
        IConfiguration configuration,
        ILogger<StripePaymentsService> logger)
    {
        _logger = logger;
        
        var secretKey = configuration["STRIPE_SECRET_KEY"] 
            ?? throw new InvalidOperationException("STRIPE_SECRET_KEY is not configured");
        
        _webhookSecret = configuration["STRIPE_WEBHOOK_SECRET"] 
            ?? throw new InvalidOperationException("STRIPE_WEBHOOK_SECRET is not configured");

        StripeConfiguration.ApiKey = secretKey;
    }

    public async Task<Result<string>> CreatePaymentIntentAsync(
        Guid bookingId,
        int amountCents,
        string currency,
        string destinationAccountId,
        int applicationFeeCents,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var service = new PaymentIntentService();
            
            var options = new PaymentIntentCreateOptions
            {
                Amount = amountCents,
                Currency = currency.ToLowerInvariant(),
                Metadata = new Dictionary<string, string>
                {
                    ["booking_id"] = bookingId.ToString()
                },
                TransferData = new PaymentIntentTransferDataOptions
                {
                    Destination = destinationAccountId
                },
                ApplicationFeeAmount = applicationFeeCents,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true
                }
            };

            var paymentIntent = await service.CreateAsync(options, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Created PaymentIntent {PaymentIntentId} for booking {BookingId}", 
                paymentIntent.Id, bookingId);

            return Result.Success(paymentIntent.ClientSecret);
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe error creating payment intent for booking {BookingId}", bookingId);
            return Result.Failure<string>($"Payment processing error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating payment intent for booking {BookingId}", bookingId);
            return Result.Failure<string>("Failed to create payment intent");
        }
    }

    public async Task<Result> HandleWebhookAsync(
        string payload,
        string signature,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var stripeEvent = EventUtility.ConstructEvent(payload, signature, _webhookSecret);

            _logger.LogInformation("Processing Stripe webhook event {EventType} with ID {EventId}", 
                stripeEvent.Type, stripeEvent.Id);

            switch (stripeEvent.Type)
            {
                case Events.PaymentIntentSucceeded:
                    await HandlePaymentIntentSucceeded(stripeEvent, cancellationToken);
                    break;

                case Events.PaymentIntentPaymentFailed:
                    await HandlePaymentIntentFailed(stripeEvent, cancellationToken);
                    break;

                case Events.PaymentIntentCanceled:
                    await HandlePaymentIntentCanceled(stripeEvent, cancellationToken);
                    break;

                default:
                    _logger.LogDebug("Unhandled webhook event type: {EventType}", stripeEvent.Type);
                    break;
            }

            return Result.Success();
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe webhook signature verification failed");
            return Result.Failure("Invalid webhook signature");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing webhook");
            return Result.Failure("Webhook processing failed");
        }
    }

    private async Task HandlePaymentIntentSucceeded(Event stripeEvent, CancellationToken cancellationToken)
    {
        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        if (paymentIntent?.Metadata?.TryGetValue("booking_id", out var bookingIdStr) == true 
            && Guid.TryParse(bookingIdStr, out var bookingId))
        {
            _logger.LogInformation("Payment succeeded for booking {BookingId}, PaymentIntent {PaymentIntentId}", 
                bookingId, paymentIntent.Id);

            // Here you would typically publish a domain event or use MediatR to handle the booking confirmation
            // For now, we'll just log it as this would require circular dependencies
            // In a real implementation, you might use a message bus or domain events
        }
    }

    private async Task HandlePaymentIntentFailed(Event stripeEvent, CancellationToken cancellationToken)
    {
        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        if (paymentIntent?.Metadata?.TryGetValue("booking_id", out var bookingIdStr) == true 
            && Guid.TryParse(bookingIdStr, out var bookingId))
        {
            _logger.LogWarning("Payment failed for booking {BookingId}, PaymentIntent {PaymentIntentId}", 
                bookingId, paymentIntent.Id);

            // Handle payment failure - might want to release held seats, etc.
        }
    }

    private async Task HandlePaymentIntentCanceled(Event stripeEvent, CancellationToken cancellationToken)
    {
        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
        if (paymentIntent?.Metadata?.TryGetValue("booking_id", out var bookingIdStr) == true 
            && Guid.TryParse(bookingIdStr, out var bookingId))
        {
            _logger.LogInformation("Payment canceled for booking {BookingId}, PaymentIntent {PaymentIntentId}", 
                bookingId, paymentIntent.Id);

            // Handle payment cancellation
        }
    }
}
