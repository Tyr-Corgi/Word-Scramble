using NameScramble.Services;
using NameScramble.Models;
using Xunit;

namespace NameScramble.Tests;

public class SimpleTest
{
    [Fact]
    public async Task TestWordGenerationService()
    {
        // Arrange
        var validationService = new ValidationService();
        var wordDictionaryService = new WordDictionaryService(validationService);
        var wordGenerationService = new WordGenerationService(wordDictionaryService, validationService);

        // Act
        var result = await wordGenerationService.GenerateWordsAsync("test", 3, 3);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test", result.OriginalName);
        Assert.Equal(3, result.MinLength);
        Assert.Equal(3, result.MaxLength);
    }
}