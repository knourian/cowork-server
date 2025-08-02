using System.Collections.ObjectModel;

using Shouldly;

namespace CoWork.Framework.Tests.Extensions;

public class CollectionExtensionsTest
{
    [Fact]
    public void HasChild_NullList_ReturnsFalse()
    {
        // Arrange
        IList<string> nullList = null;

        // Act
        bool result = nullList.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_EmptyList_ReturnsFalse()
    {
        // Arrange
        IList<string> emptyList = new List<string>();

        // Act
        bool result = emptyList.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_NonEmptyList_ReturnsTrue()
    {
        // Arrange
        IList<string> nonEmptyList = new List<string> { "item1", "item2" };

        // Act
        bool result = nonEmptyList.HasChild();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void HasChild_SingleElementList_ReturnsTrue()
    {
        // Arrange
        IList<string> singleElementList = new List<string> { "item1" };

        // Act
        bool result = singleElementList.HasChild();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void HasChild_EmptyCollection_ReturnsFalse()
    {
        // Arrange
        var collection = new List<int>();

        // Act
        var result = collection.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_NullCollection_ReturnsFalse()
    {
        // Arrange
        ICollection<int> collection = null;

        // Act
        var result = collection.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_NonEmptyCollection_ReturnsTrue()
    {
        // Arrange
        var collection = new List<int> { 1, 2, 3 };

        // Act
        var result = collection.HasChild();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void HasChild_NullSource_ReturnsFalse()
    {
        // Arrange
        IEnumerable<int> source = null;

        // Act
        var result = source.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_EmptySource_ReturnsFalse()
    {
        // Arrange
        var source = Enumerable.Empty<int>();

        // Act
        var result = source.HasChild();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void HasChild_NonEmptySource_ReturnsTrue()
    {
        // Arrange
        var source = new[] { 1, 2, 3 };

        // Act
        var result = source.HasChild();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void HasChild_SourceWithSingleElement_ReturnsTrue()
    {
        // Arrange
        var source = new[] { 1 };

        // Act
        var result = source.HasChild();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_NullType_ReturnsFalse()
    {
        // Arrange
        Type source = null;

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void IsCollectionType_NonGenericType_ReturnsFalse()
    {
        // Arrange
        var source = typeof(string);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void IsCollectionType_ListType_ReturnsTrue()
    {
        // Arrange
        var source = typeof(List<int>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_HashSetType_ReturnsTrue()
    {
        // Arrange
        var source = typeof(HashSet<int>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_CollectionType_ReturnsTrue()
    {
        // Arrange
        var source = typeof(Collection<int>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_ICollectionType_ReturnsTrue()
    {
        // Arrange
        var source = typeof(ICollection<int>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_IEnumerableType_ReturnsTrue()
    {
        // Arrange
        var source = typeof(IEnumerable<int>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsCollectionType_OtherGenericType_ReturnsFalse()
    {
        // Arrange
        var source = typeof(Dictionary<int, string>);

        // Act
        var result = source.IsCollectionType();

        // Assert
        result.ShouldBeFalse();
    }
}