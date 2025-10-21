using NameScramble.Models;
using Xunit;

namespace NameScramble.Tests.Models;

/// <summary>
/// Unit tests for the WordGenerationResult class.
/// </summary>
public class WordGenerationResultTests
{
    [Fact]
    public void Constructor_WithRequiredProperties_InitializesCorrectly()
    {
        // Act
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string>()
        };

        // Assert
        Assert.Equal("test", result.OriginalName);
        Assert.NotNull(result.Words);
        Assert.Empty(result.Words);
        Assert.Equal(0, result.MinLength);
        Assert.Equal(0, result.MaxLength);
        Assert.False(result.HasWords);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void Properties_SetAndGet_WorkCorrectly()
    {
        // Arrange
        var words = new List<string> { "cat", "act", "at" };
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = words,
            MinLength = 2,
            MaxLength = 4
        };

        // Assert
        Assert.Equal("test", result.OriginalName);
        Assert.Equal(words, result.Words);
        Assert.Equal(2, result.MinLength);
        Assert.Equal(4, result.MaxLength);
    }

    [Fact]
    public void HasWords_WithWords_ReturnsTrue()
    {
        // Arrange
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string> { "cat", "act" }
        };

        // Act
        var hasWords = result.HasWords;

        // Assert
        Assert.True(hasWords);
    }

    [Fact]
    public void HasWords_WithoutWords_ReturnsFalse()
    {
        // Arrange
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string>()
        };

        // Act
        var hasWords = result.HasWords;

        // Assert
        Assert.False(hasWords);
    }

    [Fact]
    public void Count_WithWords_ReturnsCorrectCount()
    {
        // Arrange
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string> { "cat", "act", "at" }
        };

        // Act
        var count = result.Count;

        // Assert
        Assert.Equal(3, count);
    }

    [Fact]
    public void Count_WithoutWords_ReturnsZero()
    {
        // Arrange
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string>()
        };

        // Act
        var count = result.Count;

        // Assert
        Assert.Equal(0, count);
    }

    [Theory]
    [InlineData(new string[] { }, false, 0)]
    [InlineData(new string[] { "cat" }, true, 1)]
    [InlineData(new string[] { "cat", "act", "at" }, true, 3)]
    public void Properties_WithDifferentWordLists_WorkCorrectly(
        string[] words, 
        bool expectedHasWords, 
        int expectedCount)
    {
        // Arrange
        var result = new WordGenerationResult
        {
            OriginalName = "test",
            Words = new List<string>(words)
        };

        // Act & Assert
        Assert.Equal(expectedHasWords, result.HasWords);
        Assert.Equal(expectedCount, result.Count);
    }
}
