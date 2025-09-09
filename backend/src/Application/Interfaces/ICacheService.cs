using CampusExperiences.Application.Common;

namespace CampusExperiences.Application.Interfaces;

public interface ICacheService
{
    Task<Result<T?>> GetAsync<T>(
        string key,
        CancellationToken cancellationToken = default) where T : class;

    Task<Result> SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default) where T : class;

    Task<Result> RemoveAsync(
        string key,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsAsync(
        string key,
        CancellationToken cancellationToken = default);

    // Seat hold operations
    Task<Result<bool>> TryHoldSeatsAsync(
        Guid experienceId,
        int quantity,
        TimeSpan holdDuration,
        CancellationToken cancellationToken = default);

    Task<Result> ReleaseSeatsAsync(
        Guid experienceId,
        int quantity,
        CancellationToken cancellationToken = default);

    // Idempotency operations
    Task<Result<bool>> TrySetIdempotencyKeyAsync(
        string key,
        string value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    Task<Result<string?>> GetIdempotencyResultAsync(
        string key,
        CancellationToken cancellationToken = default);
}
