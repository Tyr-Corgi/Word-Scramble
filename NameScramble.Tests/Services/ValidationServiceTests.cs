using NameScramble.Services;
using NameScramble.Models;
using NameScramble.Configuration;
using Xunit;

namespace NameScramble.Tests.Services;

/// <summary>
/// Unit tests for the ValidationService class.
/// </summary>
public class ValidationServiceTests
{
    private readonly ValidationService _validationService;

    public ValidationServiceTests()
    {
        _validationService = new ValidationService();
    }

    [Fact]
    public void ValidateWordGenerationRequest_ValidRequest_ReturnsValidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "John",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_EmptyName_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Name is required.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_WhitespaceName_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "   ",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Name is required.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_NameTooShort_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "A",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains($"Name must be at least {AppConstants.Validation.MinNameLength} characters long.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_NameTooLong_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = new string('A', AppConstants.Validation.MaxNameLength + 1),
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains($"Name cannot exceed {AppConstants.Validation.MaxNameLength} characters.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_NameWithNumbers_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "John123",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("I'm sorry but numbers will not work here", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_NameWithSpecialCharacters_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "John@Smith",
            MinLength = 3,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Name can only contain letters.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_MinLengthTooSmall_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "John",
            MinLength = 1,
            MaxLength = 6
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains($"Minimum word length must be at least {AppConstants.WordGeneration.DefaultMinLength}.", result.Errors);
    }

    [Fact]
    public void ValidateWordGenerationRequest_MaxLengthLessThanMinLength_ReturnsInvalidResult()
    {
        // Arrange
        var request = new WordGenerationRequest
        {
            Name = "John",
            MinLength = 5,
            MaxLength = 3
        };

        // Act
        var result = _validationService.ValidateWordGenerationRequest(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Maximum word length cannot be less than minimum word length.", result.Errors);
    }

    [Fact]
    public void SanitizeName_ValidName_ReturnsLowercaseLettersOnly()
    {
        // Arrange
        var name = "John123@Smith!";

        // Act
        var result = _validationService.SanitizeName(name);

        // Assert
        Assert.Equal("johnsmith", result);
    }

    [Fact]
    public void SanitizeName_EmptyString_ReturnsEmptyString()
    {
        // Arrange
        var name = "";

        // Act
        var result = _validationService.SanitizeName(name);

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void SanitizeName_WhitespaceOnly_ReturnsEmptyString()
    {
        // Arrange
        var name = "   ";

        // Act
        var result = _validationService.SanitizeName(name);

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void SanitizeName_MixedCase_ReturnsLowercase()
    {
        // Arrange
        var name = "JoHnSmItH";

        // Act
        var result = _validationService.SanitizeName(name);

        // Assert
        Assert.Equal("johnsmith", result);
    }
}
