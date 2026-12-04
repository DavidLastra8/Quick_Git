using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using QuickGit.Core;

namespace QuickGit.Git
{
    /// <summary>
    /// Git branch name rules (git check-ref-format):
    /// no spaces or ~ ^ : ? * [ \, no "..", "@{" or "//", must not start with "-" or ".",
    /// must not end with "/", "." or ".lock".
    /// </summary>
    public sealed class GitBranchNameSanitizer : INameSanitizer
    {
        private const string ForbiddenChars = "~^:?*[\\";

        public string SanitizeWhileTyping(string raw)
        {
            var text = TextNormalizer.RemoveDiacritics(raw);
            var builder = new StringBuilder(text.Length);

            foreach (var c in text)
            {
                // Letters from other alphabets (Cyrillic...) stay while typing; Sanitize() turns them into Latin.
                var invalid = char.IsWhiteSpace(c) || char.IsControl(c) || ForbiddenChars.IndexOf(c) >= 0 || (c > 127 && !char.IsLetter(c));
                builder.Append(invalid ? '-' : c);
            }

            return builder.ToString();
        }

        public string Sanitize(string raw)
        {
            var text = SanitizeWhileTyping(TextNormalizer.ToLatin(raw));
            text = new string(text.Select(c => c > 127 ? '-' : c).ToArray()); // Letters with no Latin form (e.g. Chinese).

            text = Regex.Replace(text, "-{2,}", "-");
            text = Regex.Replace(text, @"\.{2,}", ".");
            text = Regex.Replace(text, "/{2,}", "/");
            text = text.Replace("@{", "@-");

            // Each segment between "/" cannot start with "." or end with "." or ".lock".
            var segments = text.Split('/')
                .Select(SanitizeSegment)
                .Where(s => s.Length > 0);

            text = string.Join("/", segments).Trim('-');
            return text == "@" ? string.Empty : text;
        }

        private static string SanitizeSegment(string segment)
        {
            segment = segment.Trim('-').TrimStart('.');
            while (segment.EndsWith(".lock")) segment = segment.Substring(0, segment.Length - 5);
            return segment.TrimEnd('.', '-');
        }
    }
}
