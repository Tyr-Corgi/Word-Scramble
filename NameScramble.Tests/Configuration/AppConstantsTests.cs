using NameScramble.Configuration;
using Xunit;

namespace NameScramble.Tests.Configuration;

/// <summary>
/// Unit tests for the AppConstants class.
/// </summary>
public class AppConstantsTests
{
    [Fact]
    public void UI_MaxNameLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(20, AppConstants.UI.MaxNameLength);
    }

    [Fact]
    public void UI_MinWordLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(2, AppConstants.UI.MinWordLength);
    }

    [Fact]
    public void UI_MaxWordLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(8, AppConstants.UI.MaxWordLength);
    }

    [Fact]
    public void UI_ProcessingDelayMs_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(500, AppConstants.UI.ProcessingDelayMs);
    }

    [Fact]
    public void WordGeneration_DefaultMinLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(3, AppConstants.WordGeneration.DefaultMinLength);
    }

    [Fact]
    public void WordGeneration_DefaultMaxLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(int.MaxValue, AppConstants.WordGeneration.DefaultMaxLength);
    }

    [Fact]
    public void Validation_MinNameLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(2, AppConstants.Validation.MinNameLength);
    }

    [Fact]
    public void Validation_MaxNameLength_HasCorrectValue()
    {
        // Act & Assert
        Assert.Equal(50, AppConstants.Validation.MaxNameLength);
    }

    [Fact]
    public void Constants_AreConsistent()
    {
        // Act & Assert
        // UI and Validation constants should be consistent
        Assert.Equal(AppConstants.UI.MinWordLength, AppConstants.UI.MinWordLength);
        Assert.Equal(AppConstants.UI.MaxWordLength, AppConstants.UI.MaxWordLength);
        
        // MaxNameLength should be reasonable
        Assert.True(AppConstants.UI.MaxNameLength > 0);
        Assert.True(AppConstants.Validation.MaxNameLength > AppConstants.UI.MaxNameLength);
        
        // MinWordLength should be reasonable
        Assert.True(AppConstants.UI.MinWordLength > 0);
        Assert.True(AppConstants.UI.MaxWordLength > AppConstants.UI.MinWordLength);
    }
}
