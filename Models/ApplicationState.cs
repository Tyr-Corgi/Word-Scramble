namespace NameScramble.Models;

/// <summary>
/// Represents the current state of the word generation application.
/// </summary>
public class ApplicationState
{
    /// <summary>
    /// The current user input name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;
    
    
    /// <summary>
    /// The current word generation result.
    /// </summary>
    public WordGenerationResult? CurrentResult { get; set; }
    
    /// <summary>
    /// Whether the application is currently generating words.
    /// </summary>
    public bool IsGenerating { get; set; }
    
    /// <summary>
    /// Whether a search has been performed.
    /// </summary>
    public bool HasSearched { get; set; }
    
    /// <summary>
    /// Any error message to display.
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Whether the current input is valid for word generation.
    /// </summary>
    public bool IsValidInput => !string.IsNullOrWhiteSpace(UserName) && 
                                UserName.Length >= 3 && 
                                string.IsNullOrEmpty(ErrorMessage);
    
    /// <summary>
    /// Resets the state to initial values.
    /// </summary>
    public void Reset()
    {
        UserName = string.Empty;
        CurrentResult = null;
        IsGenerating = false;
        HasSearched = false;
        ErrorMessage = null;
    }
}
