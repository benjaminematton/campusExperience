using CampusExperiences.Application.Common;

namespace CampusExperiences.Application.Interfaces;

public interface ISearchIndex
{
    Task<Result> IndexExperienceAsync(
        Guid experienceId,
        string title,
        string description,
        string category,
        Guid businessId,
        Guid institutionId,
        DateTime startAt,
        DateTime endAt,
        decimal price,
        string currency,
        CancellationToken cancellationToken = default);

    Task<Result> RemoveExperienceAsync(
        Guid experienceId,
        CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<Guid>>> SearchExperiencesAsync(
        string query,
        Guid? institutionId = null,
        string? category = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int skip = 0,
        int take = 20,
        CancellationToken cancellationToken = default);
}
