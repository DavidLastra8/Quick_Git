using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using QuickGit.Core;

namespace QuickGit.GitHub
{
    /// <summary>GitHub repository name rules: only A-Z, a-z, 0-9, '.', '-' and '_' (max. 100).</summary>
    public sealed class GitHubRepositoryNameSanitizer : INameSanitizer
    {
        private const int MaxLength = 100;

        public string SanitizeWhileTyping(string raw)
        {
            var text = TextNormalizer.RemoveDiacritics(raw);
            var builder = new StringBuilder(text.Length);

            // Letters from other alphabets (Cyrillic...) stay while typing; Sanitize() turns them into Latin.
            foreach (var c in text)
                builder.Append(IsAllowed(c) || (c > 127 && char.IsLetter(c)) ? c : '-');

            return builder.ToString();
        }

        public string Sanitize(string raw)
        {
            var latin = new string(SanitizeWhileTyping(TextNormalizer.ToLatin(raw)).Select(c => IsAllowed(c) ? c : '-').ToArray());
            var text = Regex.Replace(latin, "-{2,}", "-").Trim('-', '.');
            if (text.Length > MaxLength) text = text.Substring(0, MaxLength).TrimEnd('-', '.');
            return text;
        }

        private static bool IsAllowed(char c) =>
            (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '_';
    }
}
