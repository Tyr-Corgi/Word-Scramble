using NameScramble.Models;

namespace NameScramble.Services;

/// <summary>
/// Interface for word dictionary and generation services.
/// </summary>
public interface IWordDictionaryService
{
    /// <summary>
    /// Generates all possible English words that can be formed from the letters in the given name.
    /// </summary>
    /// <param name="request">The word generation request</param>
    /// <returns>Result containing the generated words</returns>
    Task<WordGenerationResult> GenerateWordsAsync(WordGenerationRequest request);
    
    /// <summary>
    /// Gets the count of words in the dictionary.
    /// </summary>
    int DictionarySize { get; }
    
    /// <summary>
    /// Checks if a word exists in the dictionary.
    /// </summary>
    /// <param name="word">The word to check</param>
    /// <returns>True if the word exists, false otherwise</returns>
    bool IsValidWord(string word);
}



