using CampusExperiences.Application.Commands.Businesses;
using CampusExperiences.Domain.Entities;
using CampusExperiences.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusExperiences.Application.Tests.Commands;

public class CreateBusinessCommandTestsSimple
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateBusiness()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var handler = new CreateBusinessCommandHandler(context);

        var institution = Institution.Create("Test University", "Description", "123 Main St", "City", "State", "Country", "12345");
        context.Institutions.Add(institution);
        await context.SaveChangesAsync();

        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "test@example.com",
            "123-456-7890",
            institution.Id,
            "https://test.com",
            "https://logo.com/logo.png");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        var business = await context.Businesses.FindAsync(result.Value);
        business.Should().NotBeNull();
        business!.Name.Should().Be("Test Business");
        business.ContactEmail.Should().Be("test@example.com");
    }

    [Fact]
    public async Task Handle_InstitutionNotFound_ShouldReturnFailure()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var handler = new CreateBusinessCommandHandler(context);

        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "test@example.com",
            "123-456-7890",
            Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Institution not found or inactive");
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ShouldReturnFailure()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var handler = new CreateBusinessCommandHandler(context);

        var institution = Institution.Create("Test University", "Description", "123 Main St", "City", "State", "Country", "12345");
        context.Institutions.Add(institution);

        var existingBusiness = Business.Create("Existing Business", "Description", "test@example.com", "123-456-7890", institution.Id);
        context.Businesses.Add(existingBusiness);
        
        await context.SaveChangesAsync();

        var command = new CreateBusinessCommand(
            "Test Business",
            "Test Description",
            "test@example.com", // Same email
            "123-456-7890",
            institution.Id);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("A business with this email already exists");
    }
}
