using CampusExperiences.Application.Common;

namespace CampusExperiences.Application.Interfaces;

public interface IPaymentsService
{
    Task<Result<string>> CreatePaymentIntentAsync(
        Guid bookingId,
        int amountCents,
        string currency,
        string destinationAccountId,
        int applicationFeeCents,
        CancellationToken cancellationToken = default);

    Task<Result> HandleWebhookAsync(
        string payload,
        string signature,
        CancellationToken cancellationToken = default);
}

public record PaymentIntentResult(
    string PaymentIntentId,
    string ClientSecret);
