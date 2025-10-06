using System.Text;
using System.Text.RegularExpressions;

namespace DJPM.Core.Utils;

public static class SlugHelper
{
    public static string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "untitled";
        var normalized = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }
        var cleaned = sb.ToString().Normalize(NormalizationForm.FormC);
        cleaned = Regex.Replace(cleaned, "[^a-z0-9]+", "-");
        cleaned = Regex.Replace(cleaned, "-+", "-").Trim('-');
        return string.IsNullOrEmpty(cleaned) ? "untitled" : cleaned;
    }
}


