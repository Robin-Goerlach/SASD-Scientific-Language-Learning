namespace Sasd.LanguageLearning.Domain.Common;

/// <summary>
/// Small helper class for validating constructor and method arguments.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Ensures that a string value is not null, empty, or whitespace.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="parameterName">Name of the parameter for exception diagnostics.</param>
    /// <returns>The trimmed value.</returns>
    /// <exception cref="ArgumentException">Thrown when the value is empty.</exception>
    public static string NotWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("The value must not be empty.", parameterName);
        }

        return value.Trim();
    }

    /// <summary>
    /// Ensures that a numeric value is not negative.
    /// </summary>
    public static int NotNegative(int value, string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The value must not be negative.");
        }

        return value;
    }
}
