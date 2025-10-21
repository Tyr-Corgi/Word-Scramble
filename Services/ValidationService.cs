using NameScramble.Configuration;

namespace NameScramble.Services;

/// <summary>
/// Service for validating user input and business rules.
/// </summary>
public class ValidationService
{
    /// <summary>
    /// Validates a word generation request.
    /// </summary>
    /// <param name="request">The request to validate</param>
    /// <returns>Validation result with any error messages</returns>
    public ValidationResult ValidateWordGenerationRequest(Models.WordGenerationRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Name is required.");
        }
        else
        {
            var cleanName = SanitizeName(request.Name);
            
            if (cleanName.Length < AppConstants.Validation.MinNameLength)
            {
                errors.Add($"Name must be at least {AppConstants.Validation.MinNameLength} characters long.");
            }
            
            if (cleanName.Length > AppConstants.Validation.MaxNameLength)
            {
                errors.Add($"Name cannot exceed {AppConstants.Validation.MaxNameLength} characters.");
            }
            
            // Check if the input contains numbers specifically
            if (request.Name.Any(char.IsDigit))
            {
                errors.Add("I'm sorry but numbers will not work here");
            }
            else if (!request.Name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errors.Add("Name can only contain letters and spaces.");
            }
        }

        if (request.MinLength < AppConstants.WordGeneration.DefaultMinLength)
        {
            errors.Add($"Minimum word length must be at least {AppConstants.WordGeneration.DefaultMinLength}.");
        }

        if (request.MaxLength < request.MinLength)
        {
            errors.Add("Maximum word length cannot be less than minimum word length.");
        }

        return new ValidationResult
        {
            IsValid = errors.Count == 0,
            Errors = errors
        };
    }

    /// <summary>
    /// Sanitizes a name by removing non-alphabetic characters and converting to lowercase.
    /// </summary>
    /// <param name="name">The name to sanitize</param>
    /// <returns>Sanitized name</returns>
    public string SanitizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        return new string(name.Where(char.IsLetter).ToArray()).ToLowerInvariant();
    }

    /// <summary>
    /// Sanitizes a name while preserving spaces for multi-name support.
    /// </summary>
    /// <param name="name">The name to sanitize</param>
    /// <returns>Sanitized name with spaces preserved</returns>
    public string SanitizeNameWithSpaces(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        return new string(name.Where(c => char.IsLetter(c) || char.IsWhiteSpace(c)).ToArray())
            .ToLowerInvariant()
            .Trim();
    }
}

/// <summary>
/// Represents the result of a validation operation.
/// </summary>
public record ValidationResult
{
    public bool IsValid { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = new List<string>();
}


