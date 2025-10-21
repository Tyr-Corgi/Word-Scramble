using NameScramble.Data;
using NameScramble.Models;

namespace NameScramble.Services;

/// <summary>
/// Service that provides English word dictionary and word generation functionality.
/// Contains a comprehensive list of English words for generating words from name letters.
/// </summary>
public class WordDictionaryService : IWordDictionaryService
{
    private readonly HashSet<string> _wordDictionary;
    private readonly ValidationService _validationService;

    public WordDictionaryService(ValidationService validationService)
    {
        _validationService = validationService;
        _wordDictionary = WordDictionaryData.GetWordDictionary();
    }

    /// <summary>
    /// Generates all possible English words that can be formed from the letters in the given name.
    /// </summary>
    /// <param name="request">The word generation request</param>
    /// <returns>Result containing the generated words</returns>
    public async Task<WordGenerationResult> GenerateWordsAsync(WordGenerationRequest request)
    {
        // Check if the name contains spaces (multi-name)
        if (request.Name.Contains(' '))
        {
            return await GenerateWordsFromMultipleNamesAsync(request);
        }

        // Validate the request
        var validationResult = _validationService.ValidateWordGenerationRequest(request);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid request: {string.Join(", ", validationResult.Errors)}");
        }

        // Sanitize the name
        var cleanName = _validationService.SanitizeName(request.Name);
        
        if (cleanName.Length < request.MinLength)
        {
            return new WordGenerationResult
            {
                OriginalName = request.Name,
                Words = new List<string>(),
                MinLength = request.MinLength,
                MaxLength = request.MaxLength
            };
        }

        // For very long names, use a more efficient approach
        if (cleanName.Length > 10)
        {
            return await GenerateWordsEfficientlyAsync(cleanName, request);
        }

        var generatedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        // Generate all possible combinations of letters
        GenerateWordCombinations(cleanName, "", generatedWords, request.MinLength, request.MaxLength);
        
        // Filter to only include words that exist in our dictionary
        var validWords = generatedWords
            .Where(word => _wordDictionary.Contains(word))
            .OrderBy(word => word.Length)
            .ThenBy(word => word)
            .ToList();

        return new WordGenerationResult
        {
            OriginalName = request.Name,
            Words = validWords,
            WordsBySource = new Dictionary<string, IReadOnlyList<string>> { { request.Name, validWords } },
            NameSources = new List<string> { request.Name },
            MinLength = request.MinLength,
            MaxLength = request.MaxLength
        };
    }

    /// <summary>
    /// Generates words from multiple names (e.g., "John Smith" generates words from "John", "Smith", and "JohnSmith").
    /// </summary>
    /// <param name="request">The word generation request</param>
    /// <returns>Result containing words grouped by name source</returns>
    private async Task<WordGenerationResult> GenerateWordsFromMultipleNamesAsync(WordGenerationRequest request)
    {
        // Validate the request
        var validationResult = _validationService.ValidateWordGenerationRequest(request);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid request: {string.Join(", ", validationResult.Errors)}");
        }

        var nameSources = new List<string>();
        var wordsBySource = new Dictionary<string, IReadOnlyList<string>>();
        
        // Parse the input name into individual parts
        var nameParts = request.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        if (nameParts.Length > 1)
        {
            // Generate words for each individual name
            foreach (var name in nameParts)
            {
                var cleanName = _validationService.SanitizeName(name);
                if (cleanName.Length >= request.MinLength)
                {
                    var individualRequest = new WordGenerationRequest
                    {
                        Name = name,
                        MinLength = request.MinLength,
                        MaxLength = request.MaxLength
                    };
                    
                    try
                    {
                        var result = await GenerateWordsForSingleNameAsync(individualRequest);
                        wordsBySource[name] = result.Words;
                        nameSources.Add(name);
                    }
                    catch
                    {
                        // If individual name fails, add empty result
                        wordsBySource[name] = new List<string>();
                        nameSources.Add(name);
                    }
                }
            }
            
            // Generate words for combined name (without spaces)
            var combinedName = string.Join("", nameParts);
            var combinedRequest = new WordGenerationRequest
            {
                Name = combinedName,
                MinLength = request.MinLength,
                MaxLength = request.MaxLength
            };
            
            try
            {
                var combinedResult = await GenerateWordsForSingleNameAsync(combinedRequest);
                wordsBySource[combinedName] = combinedResult.Words;
                nameSources.Add(combinedName);
            }
            catch
            {
                // If combined name fails, add empty result
                wordsBySource[combinedName] = new List<string>();
                nameSources.Add(combinedName);
            }
        }
        else
        {
            // Single name - use existing logic
            var result = await GenerateWordsForSingleNameAsync(request);
            wordsBySource[request.Name] = result.Words;
            nameSources.Add(request.Name);
        }
        
        // Combine all words from all sources
        var allWords = wordsBySource.Values
            .SelectMany(words => words)
            .Distinct()
            .OrderBy(w => w.Length)
            .ThenBy(w => w)
            .ToList();
        
        return new WordGenerationResult
        {
            OriginalName = request.Name,
            Words = allWords,
            WordsBySource = wordsBySource,
            NameSources = nameSources,
            MinLength = request.MinLength,
            MaxLength = request.MaxLength
        };
    }

    /// <summary>
    /// Generates words for a single name (used internally to avoid recursion).
    /// </summary>
    /// <param name="request">The word generation request</param>
    /// <returns>Result containing the generated words</returns>
    private async Task<WordGenerationResult> GenerateWordsForSingleNameAsync(WordGenerationRequest request)
    {
        // Validate the request
        var validationResult = _validationService.ValidateWordGenerationRequest(request);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid request: {string.Join(", ", validationResult.Errors)}");
        }

        // Sanitize the name
        var cleanName = _validationService.SanitizeName(request.Name);
        
        if (cleanName.Length < request.MinLength)
        {
            return new WordGenerationResult
            {
                OriginalName = request.Name,
                Words = new List<string>(),
                MinLength = request.MinLength,
                MaxLength = request.MaxLength
            };
        }

        // For very long names, use a more efficient approach
        if (cleanName.Length > 10)
        {
            return await GenerateWordsEfficientlyAsync(cleanName, request);
        }

        var generatedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        // Generate all possible combinations of letters
        GenerateWordCombinations(cleanName, "", generatedWords, request.MinLength, request.MaxLength);
        
        // Filter to only include words that exist in our dictionary
        var validWords = generatedWords
            .Where(word => _wordDictionary.Contains(word))
            .OrderBy(word => word.Length)
            .ThenBy(word => word)
            .ToList();

        return new WordGenerationResult
        {
            OriginalName = request.Name,
            Words = validWords,
            MinLength = request.MinLength,
            MaxLength = request.MaxLength
        };
    }

    /// <summary>
    /// More efficient word generation for longer names by checking dictionary words against available letters.
    /// </summary>
    private async Task<WordGenerationResult> GenerateWordsEfficientlyAsync(string cleanName, WordGenerationRequest request)
    {
        var availableLetters = cleanName.ToCharArray().ToList();
        var validWords = new List<string>();

        // Instead of generating all combinations, check each dictionary word
        // to see if it can be formed from the available letters
        await Task.Run(() =>
        {
            foreach (var word in _wordDictionary)
            {
                if (word.Length < request.MinLength || word.Length > request.MaxLength)
                    continue;

                if (CanFormWord(word, availableLetters))
                {
                    validWords.Add(word);
                }
            }
        });

        return new WordGenerationResult
        {
            OriginalName = request.Name,
            Words = validWords.OrderBy(w => w.Length).ThenBy(w => w).ToList(),
            MinLength = request.MinLength,
            MaxLength = request.MaxLength
        };
    }

    /// <summary>
    /// Checks if a word can be formed from the available letters.
    /// </summary>
    private bool CanFormWord(string word, List<char> availableLetters)
    {
        var lettersCopy = new List<char>(availableLetters);
        
        foreach (char letter in word.ToLowerInvariant())
        {
            if (!lettersCopy.Remove(letter))
            {
                return false; // Letter not available
            }
        }
        
        return true;
    }

    /// <summary>
    /// Checks if a word exists in the dictionary.
    /// </summary>
    /// <param name="word">The word to check</param>
    /// <returns>True if the word exists, false otherwise</returns>
    public bool IsValidWord(string word)
    {
        return !string.IsNullOrWhiteSpace(word) && _wordDictionary.Contains(word);
    }

    /// <summary>
    /// Recursively generates all possible combinations of letters from the available letters.
    /// This is the core algorithm that finds all valid word combinations.
    /// </summary>
    /// <param name="availableLetters">Letters that can still be used</param>
    /// <param name="currentWord">Current word being built</param>
    /// <param name="generatedWords">Set to store all generated words</param>
    /// <param name="minLength">Minimum word length</param>
    /// <param name="maxLength">Maximum word length</param>
    private void GenerateWordCombinations(string availableLetters, string currentWord, 
        HashSet<string> generatedWords, int minLength, int maxLength)
    {
        // If current word meets minimum length, add it to results
        if (currentWord.Length >= minLength && currentWord.Length <= maxLength)
        {
            generatedWords.Add(currentWord);
        }

        // If we've reached maximum length, stop
        if (currentWord.Length >= maxLength)
            return;

        // Try each available letter
        for (int i = 0; i < availableLetters.Length; i++)
        {
            var letter = availableLetters[i];
            var newWord = currentWord + letter;
            
            // Create new available letters by removing the used letter
            var newAvailableLetters = availableLetters.Remove(i, 1);
            
            // Recursively generate words with the remaining letters
            GenerateWordCombinations(newAvailableLetters, newWord, generatedWords, minLength, maxLength);
        }
    }

    /// <summary>
    /// Gets the count of words in the dictionary.
    /// </summary>
    public int DictionarySize => _wordDictionary.Count;
}








