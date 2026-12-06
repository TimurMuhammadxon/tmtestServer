namespace OnlineTesting.Application.Common;

/// <summary>
/// Uzbekistan phone-number normalization. Canonical form is E.164: +998XXXXXXXXX.
/// Accepts input with spaces, dashes, parentheses, an optional leading + or 00,
/// a bare 9-digit local number, or the 998-prefixed form Telegram sends.
/// </summary>
public static class PhoneNumbers
{
    public static string? Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var digits = new string(raw.Where(char.IsDigit).ToArray());

        // Drop an international "00" prefix if present.
        if (digits.StartsWith("00"))
            digits = digits[2..];

        // Bare local number (9 digits) → prepend country code.
        if (digits.Length == 9)
            digits = "998" + digits;

        if (digits.Length == 12 && digits.StartsWith("998"))
            return "+" + digits;

        return null;
    }

    public static bool IsValid(string? raw) => Normalize(raw) is not null;
}
