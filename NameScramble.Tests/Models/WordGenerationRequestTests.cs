using NameScramble.Models;
using Xunit;

namespace NameScramble.Tests.Models;

/// <summary>
/// Unit tests for the WordGenerationRequest class.
/// </summary>
public class WordGenerationRequestTests
{
    [Fact]
    public void Constructor_WithRequiredProperties_InitializesCorrectly()
    {
        // Act
        var request = new WordGenerationRequest
        {
            Name = "test"
        };

        // Assert
        Assert.Equal("test", request.Name);
        Assert.Equal(3, request.MinLength); // Default value
        Assert.Equal(int.MaxValue, request.MaxLength); // Default value
    }

    [Fact]
    public void Properties_SetAndGet_WorkCorrectly()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "test",
            MinLength = 3,
            MaxLength = 6
        };

        // Assert
        Assert.Equal("test", request.Name);
        Assert.Equal(3, request.MinLength);
        Assert.Equal(6, request.MaxLength);
    }

    [Theory]
    [InlineData("", 0, 0)]
    [InlineData("test", 3, 6)]
    [InlineData("JessicaTyler", 2, 8)]
    public void Constructor_WithValues_InitializesCorrectly(string name, int minLength, int maxLength)
    {
        // Act
        var request = new WordGenerationRequest
        {
            Name = name,
            MinLength = minLength,
            MaxLength = maxLength
        };

        // Assert
        Assert.Equal(name, request.Name);
        Assert.Equal(minLength, request.MinLength);
        Assert.Equal(maxLength, request.MaxLength);
    }
}
