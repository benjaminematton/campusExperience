using Amazon.S3;
using Amazon.S3.Model;
using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CampusExperiences.Infrastructure.Services;

public class S3ImageStore : IImageStore
{
    private readonly IAmazonS3 _s3Client;
    private readonly ILogger<S3ImageStore> _logger;

    public S3ImageStore(IAmazonS3 s3Client, ILogger<S3ImageStore> logger)
    {
        _s3Client = s3Client;
        _logger = logger;
    }

    public async Task<Result<string>> UploadAsync(
        Stream imageStream, 
        string fileName, 
        string contentType, 
        string bucket, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var key = $"images/{Guid.NewGuid()}/{fileName}";
            
            var request = new PutObjectRequest
            {
                BucketName = bucket,
                Key = key,
                InputStream = imageStream,
                ContentType = contentType,
                ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256
            };

            var response = await _s3Client.PutObjectAsync(request, cancellationToken);
            
            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("Successfully uploaded image {Key} to bucket {Bucket}", key, bucket);
                return Result.Success(key);
            }

            return Result.Failure<string>("Failed to upload image to S3");
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "S3 error uploading image {FileName} to bucket {Bucket}", fileName, bucket);
            return Result.Failure<string>($"S3 upload error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image {FileName} to bucket {Bucket}", fileName, bucket);
            return Result.Failure<string>($"Failed to upload image: {ex.Message}");
        }
    }

    public async Task<Result<string>> GetSignedUrlAsync(
        string key, 
        string bucket, 
        TimeSpan expiration, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = bucket,
                Key = key,
                Expires = DateTime.UtcNow.Add(expiration),
                Verb = HttpVerb.GET
            };

            var signedUrl = await _s3Client.GetPreSignedURLAsync(request);
            
            return Result.Success(signedUrl);
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "S3 error getting signed URL for key {Key} in bucket {Bucket}", key, bucket);
            return Result.Failure<string>($"S3 signed URL error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting signed URL for key {Key} in bucket {Bucket}", key, bucket);
            return Result.Failure<string>($"Failed to get signed URL: {ex.Message}");
        }
    }

    public async Task<Result> DeleteAsync(
        string key, 
        string bucket, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new DeleteObjectRequest
            {
                BucketName = bucket,
                Key = key
            };

            var response = await _s3Client.DeleteObjectAsync(request, cancellationToken);
            
            if (response.HttpStatusCode == System.Net.HttpStatusCode.NoContent)
            {
                _logger.LogInformation("Successfully deleted image {Key} from bucket {Bucket}", key, bucket);
                return Result.Success();
            }

            return Result.Failure("Failed to delete image from S3");
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "S3 error deleting image {Key} from bucket {Bucket}", key, bucket);
            return Result.Failure($"S3 delete error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image {Key} from bucket {Bucket}", key, bucket);
            return Result.Failure($"Failed to delete image: {ex.Message}");
        }
    }
}
