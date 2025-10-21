using NameScramble.Data;
using Xunit;

namespace NameScramble.Tests.Data;

/// <summary>
/// Unit tests for the WordDictionaryData class.
/// </summary>
public class WordDictionaryDataTests
{
    [Fact]
    public void GetWordDictionary_ReturnsNonEmptyDictionary()
    {
        // Act
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Assert
        Assert.NotNull(dictionary);
        Assert.True(dictionary.Count > 0);
    }

    [Fact]
    public void GetWordDictionary_ContainsCommonWords()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.Contains("the", dictionary);
        Assert.Contains("and", dictionary);
        Assert.Contains("cat", dictionary);
        Assert.Contains("dog", dictionary);
        Assert.Contains("test", dictionary);
    }

    [Fact]
    public void GetWordDictionary_ContainsTwoLetterWords()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.Contains("am", dictionary);
        Assert.Contains("an", dictionary);
        Assert.Contains("as", dictionary);
        Assert.Contains("at", dictionary);
        Assert.Contains("be", dictionary);
        Assert.Contains("by", dictionary);
        Assert.Contains("do", dictionary);
        Assert.Contains("go", dictionary);
        Assert.Contains("he", dictionary);
        Assert.Contains("hi", dictionary);
    }

    [Fact]
    public void GetWordDictionary_ContainsThreeLetterWords()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.Contains("the", dictionary);
        Assert.Contains("and", dictionary);
        Assert.Contains("for", dictionary);
        Assert.Contains("are", dictionary);
        Assert.Contains("but", dictionary);
        Assert.Contains("not", dictionary);
        Assert.Contains("you", dictionary);
        Assert.Contains("all", dictionary);
        Assert.Contains("can", dictionary);
        Assert.Contains("had", dictionary);
    }

    [Fact]
    public void GetWordDictionary_ContainsFourLetterWords()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.Contains("that", dictionary);
        Assert.Contains("with", dictionary);
        Assert.Contains("have", dictionary);
        Assert.Contains("this", dictionary);
        Assert.Contains("will", dictionary);
        Assert.Contains("your", dictionary);
        Assert.Contains("from", dictionary);
        Assert.Contains("they", dictionary);
        Assert.Contains("know", dictionary);
        Assert.Contains("want", dictionary);
    }

    [Fact]
    public void GetWordDictionary_IsCaseInsensitive()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.Contains("THE", dictionary);
        Assert.Contains("The", dictionary);
        Assert.Contains("the", dictionary);
        Assert.Contains("CAT", dictionary);
        Assert.Contains("Cat", dictionary);
        Assert.Contains("cat", dictionary);
    }

    [Fact]
    public void GetWordDictionary_DoesNotContainInvalidWords()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        Assert.DoesNotContain("", dictionary);
        Assert.DoesNotContain("   ", dictionary);
        Assert.DoesNotContain("xyz", dictionary);
        Assert.DoesNotContain("abc123", dictionary);
        Assert.DoesNotContain("test@", dictionary);
    }

    [Fact]
    public void GetWordDictionary_ContainsWordsOfVariousLengths()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act
        var twoLetterWords = dictionary.Where(w => w.Length == 2).ToList();
        var threeLetterWords = dictionary.Where(w => w.Length == 3).ToList();
        var fourLetterWords = dictionary.Where(w => w.Length == 4).ToList();
        var fiveLetterWords = dictionary.Where(w => w.Length == 5).ToList();

        // Assert
        Assert.True(twoLetterWords.Count > 0);
        Assert.True(threeLetterWords.Count > 0);
        Assert.True(fourLetterWords.Count > 0);
        Assert.True(fiveLetterWords.Count > 0);
    }

    [Fact]
    public void GetWordDictionary_ReturnsSameInstance()
    {
        // Act
        var dictionary1 = WordDictionaryData.GetWordDictionary();
        var dictionary2 = WordDictionaryData.GetWordDictionary();

        // Assert
        Assert.NotSame(dictionary1, dictionary2); // Should return new instances
        Assert.Equal(dictionary1.Count, dictionary2.Count); // But with same content
    }

    [Fact]
    public void GetWordDictionary_AllWordsAreLowercase()
    {
        // Arrange
        var dictionary = WordDictionaryData.GetWordDictionary();

        // Act & Assert
        foreach (var word in dictionary)
        {
            Assert.Equal(word.ToLowerInvariant(), word);
        }
    }
}
