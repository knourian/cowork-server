using Microsoft.Extensions.Caching.Memory;

using CoWork.Framework.Contracts;
using CoWork.Infrastructure.Persistence.Caching;

using Shouldly;

namespace CoWork.Infrastructure.Tests.Services;

public class MemoryCachedServiceTests
{
    private readonly ICachedService _cachedService;
    private readonly string _cacheKey = "test_key";

    public MemoryCachedServiceTests()
    {
        var memoryCache = new MemoryCache(new MemoryCacheOptions());
        _cachedService = new InMemoryCacheService(memoryCache);
    }

    [Fact]
    public async Task GetAsync_ShouldReturnStoredValue()
    {
        // Arrange
        var expectedValue = "test_data";
        await _cachedService.SetAsync(_cacheKey, expectedValue, TimeSpan.FromMinutes(5), default);

        // Act
        var result = await _cachedService.GetAsync<string>(_cacheKey, default);

        // Assert
        result.ShouldBe(expectedValue);
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenCacheExpires()
    {
        // Arrange
        var expectedValue = "temporary_data";

        await _cachedService.SetAsync(_cacheKey, expectedValue, TimeSpan.FromMilliseconds(100), default);

        await Task.Delay(200); // Wait for expiration

        // Act
        var result = await _cachedService.GetAsync<string>(_cacheKey, default);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task RemoveAsync_ShouldRemoveCachedValue()
    {
        // Arrange
        await _cachedService.SetAsync(_cacheKey, "data", TimeSpan.FromMinutes(5), default);

        // Act
        await _cachedService.RemoveAsync(_cacheKey, default);
        var result = await _cachedService.GetAsync<string>(_cacheKey, default);

        // Assert
        result.ShouldBeNull();
    }
}

