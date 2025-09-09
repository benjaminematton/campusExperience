using CampusExperiences.Application.Common;

namespace CampusExperiences.Application.Interfaces;

public interface IImageStore
{
    Task<Result<string>> UploadAsync(
        Stream imageStream,
        string fileName,
        string contentType,
        string bucket,
        CancellationToken cancellationToken = default);

    Task<Result<string>> GetSignedUrlAsync(
        string key,
        string bucket,
        TimeSpan expiration,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string key,
        string bucket,
        CancellationToken cancellationToken = default);
}
