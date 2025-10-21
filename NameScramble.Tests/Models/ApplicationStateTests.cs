using NameScramble.Models;
using NameScramble.Configuration;
using Xunit;

namespace NameScramble.Tests.Models;

/// <summary>
/// Unit tests for the ApplicationState class.
/// </summary>
public class ApplicationStateTests
{
    [Fact]
    public void Constructor_DefaultValues_InitializesCorrectly()
    {
        // Act
        var state = new ApplicationState();

        // Assert
        Assert.Equal(string.Empty, state.UserName);
        Assert.Equal(2, state.MinWordLength); // Default from AppConstants
        Assert.Null(state.CurrentResult);
        Assert.False(state.IsGenerating);
        Assert.False(state.HasSearched);
        Assert.Null(state.ErrorMessage);
    }

    [Fact]
    public void Properties_SetAndGet_WorkCorrectly()
    {
        // Arrange
        var state = new ApplicationState();
        var result = new WordGenerationResult 
        { 
            OriginalName = "test",
            Words = new List<string>()
        };

        // Act
        state.UserName = "John";
        state.MinWordLength = 3;
        state.CurrentResult = result;
        state.IsGenerating = true;
        state.HasSearched = true;
        state.ErrorMessage = "Test error";

        // Assert
        Assert.Equal("John", state.UserName);
        Assert.Equal(3, state.MinWordLength);
        Assert.Equal(result, state.CurrentResult);
        Assert.True(state.IsGenerating);
        Assert.True(state.HasSearched);
        Assert.Equal("Test error", state.ErrorMessage);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("a", false)] // Too short
    [InlineData("ab", true)] // Minimum valid length
    [InlineData("John", true)]
    [InlineData("JessicaTyler", true)]
    [InlineData("VeryLongNameThatExceedsLimit", false)] // Too long
    public void IsValidInput_WithDifferentNames_ReturnsCorrectResult(string userName, bool expectedValid)
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = userName,
            MinWordLength = 2
        };

        // Act
        var isValid = state.IsValidInput;

        // Assert
        Assert.Equal(expectedValid, isValid);
    }

    [Theory]
    [InlineData(1, false)] // Too small
    [InlineData(2, true)] // Valid
    [InlineData(5, true)] // Valid
    [InlineData(8, true)] // Valid
    [InlineData(9, false)] // Too large
    public void IsValidInput_WithDifferentMinWordLengths_ReturnsCorrectResult(int minWordLength, bool expectedValid)
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = "John",
            MinWordLength = minWordLength
        };

        // Act
        var isValid = state.IsValidInput;

        // Assert
        Assert.Equal(expectedValid, isValid);
    }

    [Fact]
    public void Reset_ResetsAllProperties()
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = "John",
            MinWordLength = 5,
            CurrentResult = new WordGenerationResult 
            { 
                OriginalName = "test",
                Words = new List<string>()
            },
            IsGenerating = true,
            HasSearched = true,
            ErrorMessage = "Test error"
        };

        // Act
        state.Reset();

        // Assert
        Assert.Equal(string.Empty, state.UserName);
        Assert.Equal(2, state.MinWordLength); // Default value
        Assert.Null(state.CurrentResult);
        Assert.False(state.IsGenerating);
        Assert.False(state.HasSearched);
        Assert.Null(state.ErrorMessage);
    }

    [Fact]
    public void IsValidInput_WithValidData_ReturnsTrue()
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = "John",
            MinWordLength = 3
        };

        // Act
        var isValid = state.IsValidInput;

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void IsValidInput_WithWhitespaceName_ReturnsFalse()
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = "   ",
            MinWordLength = 3
        };

        // Act
        var isValid = state.IsValidInput;

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void IsValidInput_WithNullName_ReturnsFalse()
    {
        // Arrange
        var state = new ApplicationState
        {
            UserName = null!,
            MinWordLength = 3
        };

        // Act
        var isValid = state.IsValidInput;

        // Assert
        Assert.False(isValid);
    }
}
