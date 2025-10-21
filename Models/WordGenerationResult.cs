namespace NameScramble.Models;

/// <summary>
/// Represents the result of a word generation operation.
/// </summary>
public record WordGenerationResult
{
    /// <summary>
    /// The original name used for generation.
    /// </summary>
    public required string OriginalName { get; init; }
    
    /// <summary>
    /// The list of generated words.
    /// </summary>
    public required IReadOnlyList<string> Words { get; init; }
    
    /// <summary>
    /// The minimum word length that was used.
    /// </summary>
    public int MinLength { get; init; }
    
    /// <summary>
    /// The maximum word length that was used.
    /// </summary>
    public int MaxLength { get; init; }
    
    /// <summary>
    /// Total number of words found.
    /// </summary>
    public int Count => Words.Count;
    
    /// <summary>
    /// Whether any words were found.
    /// </summary>
    public bool HasWords => Words.Count > 0;
    
    /// <summary>
    /// Words grouped by length for easier display.
    /// </summary>
    public IReadOnlyDictionary<int, IReadOnlyList<string>> WordsByLength => 
        Words.GroupBy(w => w.Length)
             .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.ToList());
    
    /// <summary>
    /// Words generated from different name combinations.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> WordsBySource { get; init; } = 
        new Dictionary<string, IReadOnlyList<string>>();
    
    /// <summary>
    /// The different name sources used for generation.
    /// </summary>
    public IReadOnlyList<string> NameSources { get; init; } = new List<string>();
}



