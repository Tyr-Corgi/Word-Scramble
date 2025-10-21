using NameScramble.Services;
using NameScramble.Models;
using NameScramble.Configuration;
using Xunit;

namespace NameScramble.Tests.Services;

/// <summary>
/// Unit tests for the WordGenerationService class.
/// </summary>
public class WordGenerationServiceTests
{
    private readonly WordGenerationService _wordGenerationService;

    public WordGenerationServiceTests()
    {
        var validationService = new ValidationService();
        var wordDictionaryService = new WordDictionaryService(validationService);
        _wordGenerationService = new WordGenerationService(wordDictionaryService, validationService);
    }

    [Fact]
    public async Task GenerateWordsAsync_ValidName_ReturnsWords()
    {
        // Arrange
        var name = "cat";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.Equal(minLength, result.MinLength);
        Assert.True(result.Words.Count > 0);
        Assert.Contains("cat", result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_EmptyName_ReturnsEmptyResult()
    {
        // Arrange
        var name = "";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.Empty(result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_ShortName_ReturnsEmptyResult()
    {
        // Arrange
        var name = "ab";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.Empty(result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_LongName_ReturnsWords()
    {
        // Arrange
        var name = "JessicaTyler";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.True(result.Words.Count > 0);
        // All words should be at least 3 characters
        Assert.All(result.Words, word => Assert.True(word.Length >= 3));
    }

    [Fact]
    public async Task GenerateWordsAsync_WithDefaultMaxLength_UsesDefaultMaxLength()
    {
        // Arrange
        var name = "test";
        var minLength = 2;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(AppConstants.UI.MaxWordLength, result.MaxLength);
    }

    [Fact]
    public async Task GenerateWordsAsync_WithCustomMaxLength_UsesCustomMaxLength()
    {
        // Arrange
        var name = "test";
        var minLength = 2;
        var maxLength = 4;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength, maxLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(maxLength, result.MaxLength);
        // All words should be within the specified range
        Assert.All(result.Words, word => 
        {
            Assert.True(word.Length >= minLength);
            Assert.True(word.Length <= maxLength);
        });
    }

    [Fact]
    public async Task GenerateWordsAsync_ExactLengthFilter_ReturnsOnlyExactLength()
    {
        // Arrange
        var name = "test";
        var minLength = 3;
        var maxLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength, maxLength);

        // Assert
        Assert.NotNull(result);
        Assert.All(result.Words, word => Assert.Equal(3, word.Length));
    }

    [Theory]
    [InlineData("cat", 3, new[] { "cat", "act", "at" })]
    [InlineData("dog", 3, new[] { "dog", "god" })]
    [InlineData("test", 2, new[] { "et", "es", "st", "te" })]
    public async Task GenerateWordsAsync_SpecificCases_ReturnsExpectedWords(
        string name, 
        int minLength, 
        string[] expectedWords)
    {
        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        foreach (var expectedWord in expectedWords)
        {
            Assert.Contains(expectedWord, result.Words);
        }
    }

    [Fact]
    public async Task GenerateWordsAsync_CaseInsensitive_WorksCorrectly()
    {
        // Arrange
        var name = "CAT";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("cat", result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_WithSpecialCharacters_HandlesCorrectly()
    {
        // Arrange
        var name = "John123@Smith!";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        // Should sanitize the name and still work
        Assert.True(result.Words.Count > 0);
    }

    [Fact]
    public async Task GenerateWordsAsync_WhitespaceName_ReturnsEmptyResult()
    {
        // Arrange
        var name = "   ";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_NullName_ReturnsEmptyResult()
    {
        // Arrange
        string? name = null;
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_InvalidMinLength_HandlesGracefully()
    {
        // Arrange
        var name = "test";
        var minLength = -1;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        // Should handle invalid input gracefully
    }

    [Fact]
    public async Task GenerateWordsAsync_InvalidMaxLength_HandlesGracefully()
    {
        // Arrange
        var name = "test";
        var minLength = 3;
        var maxLength = 1; // Less than minLength

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength, maxLength);

        // Assert
        Assert.NotNull(result);
        // Should handle invalid input gracefully
    }
}
