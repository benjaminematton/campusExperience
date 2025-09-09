using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace CampusExperiences.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _database;
    private readonly ILogger<RedisCacheService> _logger;

    public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
    {
        _database = redis.GetDatabase();
        _logger = logger;
    }

    public async Task<Result<T?>> GetAsync<T>(string key, CancellationToken cancellationToken = default) 
        where T : class
    {
        try
        {
            var value = await _database.StringGetAsync(key);
            
            if (!value.HasValue)
            {
                return Result.Success<T?>(null);
            }

            var deserializedValue = JsonSerializer.Deserialize<T>(value!);
            return Result.Success(deserializedValue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting value from cache for key {Key}", key);
            return Result.Failure<T?>($"Failed to get cached value: {ex.Message}");
        }
    }

    public async Task<Result> SetAsync<T>(
        string key, 
        T value, 
        TimeSpan? expiration = null, 
        CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var serializedValue = JsonSerializer.Serialize(value);
            var success = await _database.StringSetAsync(key, serializedValue, expiration);
            
            if (!success)
            {
                return Result.Failure("Failed to set cache value");
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache value for key {Key}", key);
            return Result.Failure($"Failed to set cached value: {ex.Message}");
        }
    }

    public async Task<Result> RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _database.KeyDeleteAsync(key);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache value for key {Key}", key);
            return Result.Failure($"Failed to remove cached value: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _database.KeyExistsAsync(key);
            return Result.Success(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if cache key exists {Key}", key);
            return Result.Failure<bool>($"Failed to check cache key existence: {ex.Message}");
        }
    }

    public async Task<Result<bool>> TryHoldSeatsAsync(
        Guid experienceId, 
        int quantity, 
        TimeSpan holdDuration, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var holdKey = $"seat_hold:{experienceId}";
            var currentHoldValue = await _database.StringGetAsync(holdKey);
            
            int currentlyHeld = 0;
            if (currentHoldValue.HasValue)
            {
                int.TryParse(currentHoldValue, out currentlyHeld);
            }

            // Use a Lua script to atomically check and increment
            const string luaScript = @"
                local holdKey = KEYS[1]
                local quantity = tonumber(ARGV[1])
                local expiration = tonumber(ARGV[2])
                
                local currentHold = redis.call('GET', holdKey)
                local currentHoldNum = 0
                
                if currentHold then
                    currentHoldNum = tonumber(currentHold) or 0
                end
                
                local newHold = currentHoldNum + quantity
                redis.call('SET', holdKey, newHold, 'EX', expiration)
                
                return 1
            ";

            var result = await _database.ScriptEvaluateAsync(
                luaScript, 
                new RedisKey[] { holdKey }, 
                new RedisValue[] { quantity, (int)holdDuration.TotalSeconds });

            return Result.Success(result.ToString() == "1");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error holding seats for experience {ExperienceId}", experienceId);
            return Result.Failure<bool>($"Failed to hold seats: {ex.Message}");
        }
    }

    public async Task<Result> ReleaseSeatsAsync(
        Guid experienceId, 
        int quantity, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var holdKey = $"seat_hold:{experienceId}";
            
            const string luaScript = @"
                local holdKey = KEYS[1]
                local quantity = tonumber(ARGV[1])
                
                local currentHold = redis.call('GET', holdKey)
                local currentHoldNum = 0
                
                if currentHold then
                    currentHoldNum = tonumber(currentHold) or 0
                end
                
                local newHold = math.max(0, currentHoldNum - quantity)
                
                if newHold > 0 then
                    redis.call('SET', holdKey, newHold, 'KEEPTTL')
                else
                    redis.call('DEL', holdKey)
                end
                
                return 1
            ";

            await _database.ScriptEvaluateAsync(
                luaScript, 
                new RedisKey[] { holdKey }, 
                new RedisValue[] { quantity });

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error releasing seats for experience {ExperienceId}", experienceId);
            return Result.Failure($"Failed to release seats: {ex.Message}");
        }
    }

    public async Task<Result<bool>> TrySetIdempotencyKeyAsync(
        string key, 
        string value, 
        TimeSpan expiration, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _database.StringSetAsync(key, value, expiration, When.NotExists);
            return Result.Success(success);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting idempotency key {Key}", key);
            return Result.Failure<bool>($"Failed to set idempotency key: {ex.Message}");
        }
    }

    public async Task<Result<string?>> GetIdempotencyResultAsync(
        string key, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var value = await _database.StringGetAsync(key);
            return Result.Success<string?>(value.HasValue ? value.ToString() : null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting idempotency result for key {Key}", key);
            return Result.Failure<string?>($"Failed to get idempotency result: {ex.Message}");
        }
    }
}
