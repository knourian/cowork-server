using Shouldly;

namespace CoWork.Framework.Tests.Extensions;

public class CommonExtensionsTest
{
    [Fact]
    public void IsNull_NullObject_ReturnsTrue()
    {
        // Arrange
        object nullObject = null;

        // Act
        var result = nullObject.IsNull();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsNull_NonNullObject_ReturnsFalse()
    {
        // Arrange
        var nonNullObject = new object();

        // Act
        var result = nonNullObject.IsNull();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void IsNullOrEmpty_NullString_ReturnsTrue()
    {
        // Arrange
        string nullString = null;

        // Act
        var result = nullString.IsNullOrEmpty();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsNullOrEmpty_EmptyString_ReturnsTrue()
    {
        // Arrange
        var emptyString = string.Empty;

        // Act
        var result = emptyString.IsNullOrEmpty();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsNullOrEmpty_NonEmptyString_ReturnsFalse()
    {
        // Arrange
        var nonEmptyString = "Hello, World!";

        // Act
        var result = nonEmptyString.IsNullOrEmpty();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void IsNullOrEmpty_WhitespaceString_ReturnsFalse()
    {
        // Arrange
        var whitespaceString = "   ";

        // Act
        var result = whitespaceString.IsNullOrEmpty();

        // Assert
        result.ShouldBeFalse();
    }
}