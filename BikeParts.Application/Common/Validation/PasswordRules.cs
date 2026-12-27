using System.Text.RegularExpressions;

namespace BikeParts.Application.Common.Validation;

public static partial class PasswordRules
{
    public const int MinLength = 8;

    public static bool IsStrong(string? password) =>
        !string.IsNullOrWhiteSpace(password)
        && password.Length >= MinLength
        && LetterRegex().IsMatch(password)
        && DigitRegex().IsMatch(password);

    [GeneratedRegex("[A-Za-z]")]
    private static partial Regex LetterRegex();

    [GeneratedRegex("[0-9]")]
    private static partial Regex DigitRegex();
}
