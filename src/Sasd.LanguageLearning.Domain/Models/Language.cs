using Sasd.LanguageLearning.Domain.Common;

namespace Sasd.LanguageLearning.Domain.Models;

/// <summary>
/// Represents a human language that can be used as source language, target language, or interface language.
/// </summary>
public sealed class Language : Entity
{
    /// <summary>
    /// Creates a new language definition.
    /// </summary>
    /// <param name="isoCode">IETF/ISO-like code, for example <c>en</c>, <c>de</c>, or <c>en-US</c>.</param>
    /// <param name="displayName">Name shown in the application UI.</param>
    /// <param name="nativeName">Name of the language in the language itself.</param>
    /// <param name="isRightToLeft">Whether the writing direction is right-to-left.</param>
    public Language(string isoCode, string displayName, string nativeName, bool isRightToLeft = false)
    {
        IsoCode = NormalizeIsoCode(isoCode);
        DisplayName = Guard.NotWhiteSpace(displayName, nameof(displayName));
        NativeName = Guard.NotWhiteSpace(nativeName, nameof(nativeName));
        IsRightToLeft = isRightToLeft;
    }

    /// <summary>
    /// Creates a language from persisted data.
    /// </summary>
    public Language(Guid id, DateTimeOffset createdAt, string isoCode, string displayName, string nativeName, bool isRightToLeft)
        : base(id, createdAt)
    {
        IsoCode = NormalizeIsoCode(isoCode);
        DisplayName = Guard.NotWhiteSpace(displayName, nameof(displayName));
        NativeName = Guard.NotWhiteSpace(nativeName, nameof(nativeName));
        IsRightToLeft = isRightToLeft;
    }

    /// <summary>
    /// Gets the normalized language code.
    /// </summary>
    public string IsoCode { get; private set; }

    /// <summary>
    /// Gets the display name shown to the user.
    /// </summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// Gets the native language name.
    /// </summary>
    public string NativeName { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this language uses right-to-left writing.
    /// </summary>
    public bool IsRightToLeft { get; private set; }

    /// <summary>
    /// Updates visible language metadata.
    /// </summary>
    public void Rename(string displayName, string nativeName, DateTimeOffset changedAt)
    {
        DisplayName = Guard.NotWhiteSpace(displayName, nameof(displayName));
        NativeName = Guard.NotWhiteSpace(nativeName, nameof(nativeName));
        Touch(changedAt);
    }

    private static string NormalizeIsoCode(string value)
    {
        return Guard.NotWhiteSpace(value, nameof(value)).ToLowerInvariant();
    }
}
