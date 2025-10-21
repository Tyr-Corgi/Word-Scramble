using NameScramble.Services;
using NameScramble.Models;
using Xunit;

namespace NameScramble.Tests.Integration;

/// <summary>
/// Integration tests for the complete word generation workflow.
/// </summary>
public class WordGenerationIntegrationTests
{
    private readonly ValidationService _validationService;
    private readonly WordDictionaryService _wordDictionaryService;
    private readonly WordGenerationService _wordGenerationService;

    public WordGenerationIntegrationTests()
    {
        _validationService = new ValidationService();
        _wordDictionaryService = new WordDictionaryService(_validationService);
        _wordGenerationService = new WordGenerationService(_wordDictionaryService, _validationService);
    }

    [Fact]
    public async Task CompleteWorkflow_ValidName_GeneratesWords()
    {
        // Arrange
        var name = "cat";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.True(result.HasWords);
        Assert.True(result.Count > 0);
        Assert.Contains("cat", result.Words);
    }

    [Fact]
    public async Task CompleteWorkflow_LongName_GeneratesWordsEfficiently()
    {
        // Arrange
        var name = "JessicaTyler";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.True(result.HasWords);
        Assert.True(result.Count > 0);
        // Should find common words that can be formed from the letters
        Assert.Contains("the", result.Words);
        Assert.Contains("and", result.Words);
    }

    [Fact]
    public async Task CompleteWorkflow_ExactLengthFilter_ReturnsOnlyExactLength()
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

    [Fact]
    public async Task CompleteWorkflow_ShortName_ReturnsEmptyResult()
    {
        // Arrange
        var name = "ab";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.False(result.HasWords);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public async Task CompleteWorkflow_InvalidName_HandlesGracefully()
    {
        // Arrange
        var name = "";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.False(result.HasWords);
    }

    [Theory]
    [InlineData("cat", 3, new[] { "cat", "act", "at" })]
    [InlineData("dog", 3, new[] { "dog", "god" })]
    [InlineData("test", 2, new[] { "et", "es", "st", "te" })]
    public async Task CompleteWorkflow_SpecificCases_ReturnsExpectedWords(
        string name, 
        int minLength, 
        string[] expectedWords)
    {
        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.HasWords);
        foreach (var expectedWord in expectedWords)
        {
            Assert.Contains(expectedWord, result.Words);
        }
    }

    [Fact]
    public async Task CompleteWorkflow_CaseInsensitive_WorksCorrectly()
    {
        // Arrange
        var name = "CAT";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.HasWords);
        Assert.Contains("cat", result.Words);
    }

    [Fact]
    public async Task CompleteWorkflow_WithSpecialCharacters_HandlesCorrectly()
    {
        // Arrange
        var name = "John123@Smith!";
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        // Should sanitize the name and still work
        Assert.True(result.HasWords);
    }

    [Fact]
    public async Task CompleteWorkflow_Performance_LongNameCompletesQuickly()
    {
        // Arrange
        var name = "JessicaTyler";
        var minLength = 3;
        var startTime = DateTime.UtcNow;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);
        var endTime = DateTime.UtcNow;
        var duration = endTime - startTime;

        // Assert
        Assert.NotNull(result);
        Assert.True(result.HasWords);
        // Should complete within reasonable time (less than 5 seconds)
        Assert.True(duration.TotalSeconds < 5);
    }

    [Fact]
    public async Task CompleteWorkflow_WordLengthRange_RespectsBounds()
    {
        // Arrange
        var name = "test";
        var minLength = 2;
        var maxLength = 4;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength, maxLength);

        // Assert
        Assert.NotNull(result);
        Assert.All(result.Words, word => 
        {
            Assert.True(word.Length >= minLength);
            Assert.True(word.Length <= maxLength);
        });
    }

    [Fact]
    public async Task CompleteWorkflow_EmptyResult_HandlesCorrectly()
    {
        // Arrange
        var name = "xyz"; // No common English words
        var minLength = 3;

        // Act
        var result = await _wordGenerationService.GenerateWordsAsync(name, minLength);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.OriginalName);
        Assert.False(result.HasWords);
        Assert.Equal(0, result.Count);
    }
}
