using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using CampusExperiences.Domain.Entities;
using CampusExperiences.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Commands.Experiences;

public record CreateExperienceCommand(
    string Title,
    string Description,
    string Category,
    int Capacity,
    decimal PriceAmount,
    string Currency,
    DateTime StartAt,
    DateTime EndAt,
    string Location,
    Guid BusinessId,
    bool HasStudentDiscount = false,
    decimal StudentDiscountPercentage = 0,
    string? Instructions = null) : IRequest<Result<Guid>>;

public class CreateExperienceCommandValidator : AbstractValidator<CreateExperienceCommand>
{
    public CreateExperienceCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(x => x.Category)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Capacity)
            .GreaterThan(0)
            .LessThanOrEqualTo(10000);

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Currency)
            .NotEmpty()
            .Length(3);

        RuleFor(x => x.StartAt)
            .GreaterThan(DateTime.UtcNow);

        RuleFor(x => x.EndAt)
            .GreaterThan(x => x.StartAt);

        RuleFor(x => x.Location)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.BusinessId)
            .NotEmpty();

        RuleFor(x => x.StudentDiscountPercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.HasStudentDiscount);

        RuleFor(x => x.Instructions)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Instructions));
    }
}

public class CreateExperienceCommandHandler : IRequestHandler<CreateExperienceCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISearchIndex _searchIndex;

    public CreateExperienceCommandHandler(
        IApplicationDbContext context,
        ISearchIndex searchIndex)
    {
        _context = context;
        _searchIndex = searchIndex;
    }

    public async Task<Result<Guid>> Handle(CreateExperienceCommand request, CancellationToken cancellationToken)
    {
        // Check if business exists and can create experiences
        var business = await _context.Businesses
            .Include(b => b.Institution)
            .FirstOrDefaultAsync(b => b.Id == request.BusinessId && !b.IsDeleted, cancellationToken);

        if (business == null)
        {
            return Result.Failure<Guid>("Business not found");
        }

        if (!business.CanCreateExperiences())
        {
            return Result.Failure<Guid>("Business is not approved or does not have Stripe account configured");
        }

        try
        {
            var price = Money.Create(request.PriceAmount, request.Currency);
            
            var experience = Experience.Create(
                request.Title,
                request.Description,
                request.Category,
                request.Capacity,
                price,
                request.StartAt,
                request.EndAt,
                request.Location,
                request.BusinessId,
                request.HasStudentDiscount,
                request.StudentDiscountPercentage,
                request.Instructions);

            _context.Experiences.Add(experience);
            await _context.SaveChangesAsync(cancellationToken);

            // Index the experience for search
            await _searchIndex.IndexExperienceAsync(
                experience.Id,
                experience.Title,
                experience.Description,
                experience.Category,
                experience.BusinessId,
                business.InstitutionId,
                experience.StartAt,
                experience.EndAt,
                experience.Price.Amount,
                experience.Price.Currency,
                cancellationToken);

            return Result.Success(experience.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure<Guid>($"Failed to create experience: {ex.Message}");
        }
    }
}
