namespace NameScramble.Configuration;

/// <summary>
/// Application-wide constants and configuration values.
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// UI-related constants.
    /// </summary>
    public static class UI
    {
        public const int MaxNameLength = 20;
        public const int MinWordLength = 2;
        public const int MaxWordLength = 8;
        public const int ProcessingDelayMs = 500;
    }
    
    /// <summary>
    /// Word generation constants.
    /// </summary>
    public static class WordGeneration
    {
        public const int DefaultMinLength = 3;
        public const int DefaultMaxLength = int.MaxValue;
    }
    
    /// <summary>
    /// Validation constants.
    /// </summary>
    public static class Validation
    {
        public const int MinNameLength = 2;
        public const int MaxNameLength = 50;
    }
}
