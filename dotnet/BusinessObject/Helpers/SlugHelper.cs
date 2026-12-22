using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace BusinessObject.Helpers
{
    public static class SlugHelper
    {
        public static string Generate(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "item";
            }

            var normalized = input.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(ch);
                }
            }

            var value = builder.ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd')
                .Replace('Đ', 'D')
                .ToLowerInvariant();

            value = Regex.Replace(value, "[^a-z0-9]+", "-");
            value = Regex.Replace(value, "-{2,}", "-").Trim('-');

            // Cắt theo ranh giới từ để không bao giờ cắt giữa chữ.
            const int maxLength = 100;
            if (value.Length > maxLength)
            {
                var cut = value.Substring(0, maxLength);
                var lastDash = cut.LastIndexOf('-');
                value = (lastDash > 40 ? cut.Substring(0, lastDash) : cut).TrimEnd('-');
            }

            return string.IsNullOrEmpty(value) ? "item" : value;
        }
    }
}
