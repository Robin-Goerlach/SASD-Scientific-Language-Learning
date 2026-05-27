namespace Sasd.LanguageLearning.Infrastructure.Persistence;

/// <summary>
/// Converts domain values to storage-friendly representations.
/// </summary>
internal static class SqliteValueConverter
{
    /// <summary>
    /// Converts a GUID to the string format used in SQLite tables.
    /// </summary>
    public static string FromGuid(Guid value) => value.ToString("D");

    /// <summary>
    /// Parses a stored GUID value.
    /// </summary>
    public static Guid ToGuid(string value) => Guid.Parse(value);

    /// <summary>
    /// Converts a timestamp to an ISO string.
    /// </summary>
    public static string FromDateTimeOffset(DateTimeOffset value) => value.UtcDateTime.ToString("O");

    /// <summary>
    /// Parses an ISO timestamp.
    /// </summary>
    public static DateTimeOffset ToDateTimeOffset(string value) => DateTimeOffset.Parse(value).ToUniversalTime();
}
