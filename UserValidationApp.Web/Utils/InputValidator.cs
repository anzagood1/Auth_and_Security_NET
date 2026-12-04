using System.Text.RegularExpressions;

namespace UserValidationApp.Web.Utils;

public static class InputValidator
{
    /// <summary>
    /// Removes potentially dangerous SQL and XSS patterns.
    /// </summary>
    public static string Sanitize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove script tags
        input = Regex.Replace(
            input,
            @"<script[^>]*>.*?</script>",
            string.Empty,
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Remove HTML tags
        input = Regex.Replace(input, @"<[^>]+>", string.Empty);

        // Remove common SQL injection characters/keywords
        input = Regex.Replace(
            input,
            @"('|;|--|\bDROP\b|\bDELETE\b|\bINSERT\b|\bUPDATE\b|\bSELECT\b|\bEXEC\b)",
            string.Empty,
            RegexOptions.IgnoreCase);

        return input.Trim();
    }

    public static bool ContainsDangerousInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        return Regex.IsMatch(
            input,
            @"(<script|--|;|'|\bDROP\b|\bDELETE\b|\bINSERT\b|\bUPDATE\b|\bSELECT\b|\bEXEC\b)",
            RegexOptions.IgnoreCase);
    }
}
