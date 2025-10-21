using NameScramble.Configuration;
using NameScramble.Models;

namespace NameScramble.Services;

/// <summary>
/// High-level service that orchestrates word generation operations.
/// This service handles the business logic and coordinates between different components.
/// </summary>
public class WordGenerationService
{
    private readonly IWordDictionaryService _wordDictionaryService;
    private readonly ValidationService _validationService;

    public WordGenerationService(IWordDictionaryService wordDictionaryService, ValidationService validationService)
    {
        _wordDictionaryService = wordDictionaryService;
        _validationService = validationService;
    }

    /// <summary>
    /// Generates words from a name with proper validation and error handling.
    /// </summary>
    /// <param name="name">The name to generate words from</param>
    /// <returns>Result of the word generation operation</returns>
    public async Task<WordGenerationResult> GenerateWordsAsync(string name)
    {
        var request = new WordGenerationRequest
        {
            Name = name,
            MinLength = 3,
            MaxLength = 8
        };

        try
        {
            return await _wordDictionaryService.GenerateWordsAsync(request);
        }
        catch (ArgumentException)
        {
            // Return empty result for validation errors
            return new WordGenerationResult
            {
                OriginalName = name,
                Words = new List<string>(),
                MinLength = 3,
                MaxLength = 8
            };
        }
    }

    /// <summary>
    /// Validates user input for word generation.
    /// </summary>
    /// <param name="name">The name to validate</param>
    /// <returns>Validation result</returns>
    public ValidationResult ValidateInput(string name)
    {
        var request = new WordGenerationRequest
        {
            Name = name,
            MinLength = 3,
            MaxLength = 8
        };

        return _validationService.ValidateWordGenerationRequest(request);
    }
}
