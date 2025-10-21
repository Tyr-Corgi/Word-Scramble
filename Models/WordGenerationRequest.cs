namespace NameScramble.Models;

/// <summary>
/// Represents a request to generate words from a name with specific criteria.
/// </summary>
public record WordGenerationRequest
{
    /// <summary>
    /// The name to generate words from.
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// Minimum word length to include in results.
    /// </summary>
    public int MinLength { get; init; } = 3;
    
    /// <summary>
    /// Maximum word length to include in results.
    /// </summary>
    public int MaxLength { get; init; } = int.MaxValue;
}



