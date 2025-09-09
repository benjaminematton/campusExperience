using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using CampusExperiences.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Commands.Businesses;

public record CreateBusinessCommand(
    string Name,
    string Description,
    string ContactEmail,
    string ContactPhone,
    Guid InstitutionId,
    string? Website = null,
    string? LogoUrl = null) : IRequest<Result<Guid>>;

public class CreateBusinessCommandValidator : AbstractValidator<CreateBusinessCommand>
{
    public CreateBusinessCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.ContactEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(254);

        RuleFor(x => x.ContactPhone)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.InstitutionId)
            .NotEmpty();

        RuleFor(x => x.Website)
            .Must(BeValidUrl)
            .When(x => !string.IsNullOrEmpty(x.Website))
            .WithMessage("Website must be a valid URL");

        RuleFor(x => x.LogoUrl)
            .Must(BeValidUrl)
            .When(x => !string.IsNullOrEmpty(x.LogoUrl))
            .WithMessage("Logo URL must be a valid URL");
    }

    private static bool BeValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}

public class CreateBusinessCommandHandler : IRequestHandler<CreateBusinessCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateBusinessCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateBusinessCommand request, CancellationToken cancellationToken)
    {
        // Check if institution exists
        var institutionExists = await _context.Institutions
            .AnyAsync(i => i.Id == request.InstitutionId && i.IsActive, cancellationToken);

        if (!institutionExists)
        {
            return Result.Failure<Guid>("Institution not found or inactive");
        }

        // Check if business with same email already exists
        var emailExists = await _context.Businesses
            .AnyAsync(b => b.ContactEmail == request.ContactEmail && !b.IsDeleted, cancellationToken);

        if (emailExists)
        {
            return Result.Failure<Guid>("A business with this email already exists");
        }

        try
        {
            var business = Business.Create(
                request.Name,
                request.Description,
                request.ContactEmail,
                request.ContactPhone,
                request.InstitutionId,
                request.Website,
                request.LogoUrl);

            _context.Businesses.Add(business);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(business.Id);
        }
        catch (Exception ex)
        {
            return Result.Failure<Guid>($"Failed to create business: {ex.Message}");
        }
    }
}
