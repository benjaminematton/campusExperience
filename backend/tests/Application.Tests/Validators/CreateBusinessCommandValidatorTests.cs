using CampusExperiences.Application.Commands.Businesses;
using FluentAssertions;
using Xunit;

namespace CampusExperiences.Application.Tests.Validators;

public class CreateBusinessCommandValidatorTests
{
    private readonly CreateBusinessCommandValidator _validator;

    public CreateBusinessCommandValidatorTests()
    {
        _validator = new CreateBusinessCommandValidator();
    }

    [Fact]
    public void Validate_ValidCommand_ShouldPass()
    {
        // Arrange
        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "test@example.com",
            "123-456-7890",
            Guid.NewGuid(),
            "https://test.com",
            "https://logo.com/logo.png");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyName_ShouldFail()
    {
        // Arrange
        var command = new CreateBusinessCommand(
            "",
            "Test Description",
            "test@example.com",
            "123-456-7890",
            Guid.NewGuid());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_InvalidEmail_ShouldFail()
    {
        // Arrange
        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "invalid-email",
            "123-456-7890",
            Guid.NewGuid());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ContactEmail");
    }

    [Fact]
    public void Validate_InvalidWebsiteUrl_ShouldFail()
    {
        // Arrange
        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "test@example.com",
            "123-456-7890",
            Guid.NewGuid(),
            "not-a-url");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Website");
    }
}
