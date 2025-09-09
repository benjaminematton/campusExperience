using CampusExperiences.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CampusExperiences.Infrastructure.Tests.Services;

public class StripePaymentsServiceTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly Mock<ILogger<StripePaymentsService>> _loggerMock;
    private readonly StripePaymentsService _service;

    public StripePaymentsServiceTests()
    {
        _configurationMock = new Mock<IConfiguration>();
        _loggerMock = new Mock<ILogger<StripePaymentsService>>();

        // Setup configuration
        _configurationMock.Setup(x => x["STRIPE_SECRET_KEY"]).Returns("sk_test_fake_key_for_testing");
        _configurationMock.Setup(x => x["STRIPE_WEBHOOK_SECRET"]).Returns("whsec_fake_secret_for_testing");

        _service = new StripePaymentsService(_configurationMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void Constructor_WithMissingStripeSecretKey_ShouldThrowException()
    {
        // Arrange
        var configMock = new Mock<IConfiguration>();
        configMock.Setup(x => x["STRIPE_SECRET_KEY"]).Returns((string?)null);

        // Act & Assert
        var action = () => new StripePaymentsService(configMock.Object, _loggerMock.Object);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("STRIPE_SECRET_KEY is not configured");
    }

    [Fact]
    public void Constructor_WithMissingWebhookSecret_ShouldThrowException()
    {
        // Arrange
        var configMock = new Mock<IConfiguration>();
        configMock.Setup(x => x["STRIPE_SECRET_KEY"]).Returns("sk_test_fake_key");
        configMock.Setup(x => x["STRIPE_WEBHOOK_SECRET"]).Returns((string?)null);

        // Act & Assert
        var action = () => new StripePaymentsService(configMock.Object, _loggerMock.Object);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("STRIPE_WEBHOOK_SECRET is not configured");
    }

    [Fact]
    public async Task CreatePaymentIntentAsync_WithInvalidAmount_ShouldReturnFailure()
    {
        // Act
        var result = await _service.CreatePaymentIntentAsync(
            Guid.NewGuid(),
            -100, // Invalid negative amount
            "usd",
            "acct_fake_account",
            50);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Payment processing error");
    }
}
