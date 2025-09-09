using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Queries.Experiences;

public record ExperienceDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    int Capacity,
    int AvailableSeats,
    decimal PriceAmount,
    string Currency,
    DateTime StartAt,
    DateTime EndAt,
    string Location,
    bool HasStudentDiscount,
    decimal StudentDiscountPercentage,
    string BusinessName,
    IReadOnlyList<string> ImageUrls);

public record ListExperiencesQuery(
    Guid? InstitutionId = null,
    string? Query = null,
    DateTime? Date = null,
    string? Category = null,
    int Skip = 0,
    int Take = 20) : IRequest<Result<IReadOnlyList<ExperienceDto>>>;

public class ListExperiencesQueryValidator : AbstractValidator<ListExperiencesQuery>
{
    public ListExperiencesQueryValidator()
    {
        RuleFor(x => x.Skip)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Take)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);

        RuleFor(x => x.Query)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Query));

        RuleFor(x => x.Category)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Category));
    }
}

public class ListExperiencesQueryHandler : IRequestHandler<ListExperiencesQuery, Result<IReadOnlyList<ExperienceDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ISearchIndex _searchIndex;

    public ListExperiencesQueryHandler(
        IApplicationDbContext context,
        ISearchIndex searchIndex)
    {
        _context = context;
        _searchIndex = searchIndex;
    }

    public async Task<Result<IReadOnlyList<ExperienceDto>>> Handle(
        ListExperiencesQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            IQueryable<Guid> experienceIds;

            // Use search index if query is provided
            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                var searchResult = await _searchIndex.SearchExperiencesAsync(
                    request.Query,
                    request.InstitutionId,
                    request.Category,
                    request.Date,
                    request.Date?.AddDays(1),
                    request.Skip,
                    request.Take,
                    cancellationToken);

                if (!searchResult.IsSuccess)
                {
                    return Result.Failure<IReadOnlyList<ExperienceDto>>(searchResult.Error);
                }

                experienceIds = searchResult.Value.AsQueryable();
            }
            else
            {
                // Direct database query
                var query = _context.Experiences
                    .Where(e => e.IsActive && !e.IsDeleted && e.IsUpcoming);

                if (request.InstitutionId.HasValue)
                {
                    query = query.Where(e => e.Business.InstitutionId == request.InstitutionId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.Category))
                {
                    query = query.Where(e => e.Category == request.Category);
                }

                if (request.Date.HasValue)
                {
                    var startOfDay = request.Date.Value.Date;
                    var endOfDay = startOfDay.AddDays(1);
                    query = query.Where(e => e.StartAt >= startOfDay && e.StartAt < endOfDay);
                }

                experienceIds = query
                    .OrderBy(e => e.StartAt)
                    .Skip(request.Skip)
                    .Take(request.Take)
                    .Select(e => e.Id);
            }

            var experiences = await _context.Experiences
                .Include(e => e.Business)
                .Where(e => experienceIds.Contains(e.Id))
                .Select(e => new ExperienceDto(
                    e.Id,
                    e.Title,
                    e.Description,
                    e.Category,
                    e.Capacity,
                    e.AvailableSeats,
                    e.Price.Amount,
                    e.Price.Currency,
                    e.StartAt,
                    e.EndAt,
                    e.Location,
                    e.HasStudentDiscount,
                    e.StudentDiscountPercentage,
                    e.Business.Name,
                    e.Images.Select(i => i.Url).ToList()))
                .ToListAsync(cancellationToken);

            return Result.Success<IReadOnlyList<ExperienceDto>>(experiences);
        }
        catch (Exception ex)
        {
            return Result.Failure<IReadOnlyList<ExperienceDto>>($"Failed to list experiences: {ex.Message}");
        }
    }
}
