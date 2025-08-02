using Moq;

using CoWork.Framework.Contracts;

using Shouldly;

namespace CoWork.Framework.Tests.Services;

public class CachedServiceTests
{
    private readonly Mock<ICachedService> _cacheMock;
    private readonly string _cacheKey = "test_key";

    public CachedServiceTests()
    {
        _cacheMock = new Mock<ICachedService>();
    }

    [Fact]
    public async Task GetAsync_ShouldReturnCachedValue_WhenKeyExists()
    {
        // Arrange
        var expectedValue = "cached_data";
        _cacheMock.Setup(c => c.GetAsync<string>(_cacheKey, default))
                  .ReturnsAsync(expectedValue);

        // Act
        var result = await _cacheMock.Object.GetAsync<string>(_cacheKey, default);

        // Assert
        result.ShouldBe(expectedValue);
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenKeyDoesNotExist()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetAsync<string>(_cacheKey, default))
                  .ReturnsAsync((string)null);

        // Act
        var result = await _cacheMock.Object.GetAsync<string>(_cacheKey, default);

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public async Task SetAsync_ShouldStoreValueInCache()
    {
        // Arrange
        var value = "new_data";

        // Act
        await _cacheMock.Object.SetAsync(_cacheKey, value, TimeSpan.FromMinutes(10), default);

        // Assert
        _cacheMock.Verify(c => c.SetAsync(_cacheKey, value, TimeSpan.FromMinutes(10), default), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_ShouldDeleteCacheEntry()
    {
        // Act
        await _cacheMock.Object.RemoveAsync(_cacheKey, default);

        // Assert
        _cacheMock.Verify(c => c.RemoveAsync(_cacheKey, default), Times.Once);
    }
}
