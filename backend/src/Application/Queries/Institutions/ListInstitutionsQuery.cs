using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Queries.Institutions;

public record InstitutionDto(
    Guid Id,
    string Name,
    string Description,
    string City,
    string State,
    string Country,
    string? Website,
    string? LogoUrl);

public record ListInstitutionsQuery(
    int Skip = 0,
    int Take = 50) : IRequest<Result<IReadOnlyList<InstitutionDto>>>;

public class ListInstitutionsQueryValidator : AbstractValidator<ListInstitutionsQuery>
{
    public ListInstitutionsQueryValidator()
    {
        RuleFor(x => x.Skip)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Take)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }
}

public class ListInstitutionsQueryHandler : IRequestHandler<ListInstitutionsQuery, Result<IReadOnlyList<InstitutionDto>>>
{
    private readonly IApplicationDbContext _context;

    public ListInstitutionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IReadOnlyList<InstitutionDto>>> Handle(
        ListInstitutionsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var institutions = await _context.Institutions
                .Where(i => i.IsActive && !i.IsDeleted)
                .OrderBy(i => i.Name)
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(i => new InstitutionDto(
                    i.Id,
                    i.Name,
                    i.Description,
                    i.City,
                    i.State,
                    i.Country,
                    i.Website,
                    i.LogoUrl))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<InstitutionDto>>(institutions);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<InstitutionDto>>($"Failed to list institutions: {ex.Message}");
        }
    }
}
