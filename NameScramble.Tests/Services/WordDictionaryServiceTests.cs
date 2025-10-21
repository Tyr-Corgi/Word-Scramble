using NameScramble.Services;
using NameScramble.Models;
using Xunit;

namespace NameScramble.Tests.Services;

/// <summary>
/// Unit tests for the WordDictionaryService class.
/// </summary>
public class WordDictionaryServiceTests
{
    private readonly WordDictionaryService _wordDictionaryService;

    public WordDictionaryServiceTests()
    {
        var validationService = new ValidationService();
        _wordDictionaryService = new WordDictionaryService(validationService);
    }

    [Fact]
    public async Task GenerateWordsAsync_ValidRequest_ReturnsWords()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "cat",
            MinLength = 3,
            MaxLength = 3
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("cat", result.OriginalName);
        Assert.Equal(3, result.MinLength);
        Assert.Equal(3, result.MaxLength);
        Assert.True(result.Words.Count > 0);
        Assert.Contains("cat", result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_ShortName_ReturnsEmptyResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "ab",
            MinLength = 3,
            MaxLength = 3
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ab", result.OriginalName);
        Assert.Empty(result.Words);
    }

    [Fact]
    public async Task GenerateWordsAsync_InvalidRequest_ThrowsArgumentException()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "",
            MinLength = 3,
            MaxLength = 3
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _wordDictionaryService.GenerateWordsAsync(request));
    }

    [Fact]
    public async Task GenerateWordsAsync_LongName_UsesEfficientAlgorithm()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "JessicaTyler",
            MinLength = 3,
            MaxLength = 3
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("JessicaTyler", result.OriginalName);
        Assert.True(result.Words.Count > 0);
        // All words should be exactly 3 characters
        Assert.All(result.Words, word => Assert.Equal(3, word.Length));
    }

    [Fact]
    public async Task GenerateWordsAsync_ExactLengthFilter_ReturnsOnlyExactLength()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "test",
            MinLength = 3,
            MaxLength = 3
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.All(result.Words, word => Assert.Equal(3, word.Length));
    }

    [Fact]
    public async Task GenerateWordsAsync_DifferentLengths_ReturnsCorrectLengths()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "test",
            MinLength = 2,
            MaxLength = 4
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.All(result.Words, word => 
        {
            Assert.True(word.Length >= 2);
            Assert.True(word.Length <= 4);
        });
    }

    [Fact]
    public void IsValidWord_ValidWord_ReturnsTrue()
    {
        // Arrange
        var word = "cat";

        // Act
        var result = _wordDictionaryService.IsValidWord(word);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidWord_InvalidWord_ReturnsFalse()
    {
        // Arrange
        var word = "xyz";

        // Act
        var result = _wordDictionaryService.IsValidWord(word);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidWord_EmptyWord_ReturnsFalse()
    {
        // Arrange
        var word = "";

        // Act
        var result = _wordDictionaryService.IsValidWord(word);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidWord_NullWord_ReturnsFalse()
    {
        // Arrange
        string? word = null;

        // Act
        var result = _wordDictionaryService.IsValidWord(word);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidWord_WhitespaceWord_ReturnsFalse()
    {
        // Arrange
        var word = "   ";

        // Act
        var result = _wordDictionaryService.IsValidWord(word);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void DictionarySize_ReturnsPositiveNumber()
    {
        // Act
        var size = _wordDictionaryService.DictionarySize;

        // Assert
        Assert.True(size > 0);
    }

    [Theory]
    [InlineData("cat", 3, 3, new[] { "cat", "act", "at" })]
    [InlineData("dog", 3, 3, new[] { "dog", "god" })]
    [InlineData("test", 2, 2, new[] { "et", "es", "st", "te" })]
    public async Task GenerateWordsAsync_SpecificCases_ReturnsExpectedWords(
        string name, 
        int minLength, 
        int maxLength, 
        string[] expectedWords)
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = name,
            MinLength = minLength,
            MaxLength = maxLength
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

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
        var request = new WordGenerationRequest
        {
            Name = "CAT",
            MinLength = 3,
            MaxLength = 3
        };

        // Act
        var result = await _wordDictionaryService.GenerateWordsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("cat", result.Words);
    }
}
