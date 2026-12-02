using System.Globalization;
using System.Text;

namespace QuickGit.Core
{
    /// <summary>
    /// Automatically fixes names that break a set of rules (branches, repositories...).
    /// Each kind of name has its own implementation (SRP) and the presenter only knows
    /// this interface (DIP), so new rules can be added without touching it (OCP).
    /// </summary>
    public interface INameSanitizer
    {
        /// <summary>
        /// "Live" fix while typing: replaces character by character without changing the
        /// text length, so the cursor does not jump (e.g. "my branch" → "my-branch").
        /// </summary>
        string SanitizeWhileTyping(string raw);

        /// <summary>Full, final fix, applied right before the name is used.</summary>
        string Sanitize(string raw);
    }

    public static class TextNormalizer
    {
        // Russian Cyrillic → Latin (simple, readable romanization: щ → shch, я → ya, ь → removed).
        private static readonly System.Collections.Generic.Dictionary<char, string> Cyrillic =
            new System.Collections.Generic.Dictionary<char, string>
            {
                ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['е'] = "e", ['ё'] = "e",
                ['ж'] = "zh", ['з'] = "z", ['и'] = "i", ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m",
                ['н'] = "n", ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['у'] = "u",
                ['ф'] = "f", ['х'] = "kh", ['ц'] = "ts", ['ч'] = "ch", ['ш'] = "sh", ['щ'] = "shch",
                ['ъ'] = "", ['ы'] = "y", ['ь'] = "", ['э'] = "e", ['ю'] = "yu", ['я'] = "ya"
            };

        /// <summary>
        /// Latin letters only, for names that must be ASCII (git branches, GitHub repositories):
        /// "Новая Ветка" → "Novaya Vetka", "Menú" → "Menu". Changes the length, so it is only
        /// used for the final name, never while typing.
        /// </summary>
        public static string ToLatin(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            var builder = new StringBuilder(text.Length);
            foreach (var c in text)
            {
                var lower = char.ToLowerInvariant(c);
                if (!Cyrillic.TryGetValue(lower, out var latin))
                {
                    builder.Append(c);
                    continue;
                }

                // Keep the capital: "Я" → "Ya".
                builder.Append(c != lower && latin.Length > 0 ? char.ToUpperInvariant(latin[0]) + latin.Substring(1) : latin);
            }

            return RemoveDiacritics(builder.ToString());
        }

        /// <summary>"Café Menú" → "Cafe Menu". Keeps the length of precomposed characters.</summary>
        public static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            var builder = new StringBuilder(text.Length);
            foreach (var c in text)
            {
                var decomposed = c.ToString().Normalize(NormalizationForm.FormD);
                var baseChar = decomposed[0];
                builder.Append(CharUnicodeInfo.GetUnicodeCategory(baseChar) == UnicodeCategory.NonSpacingMark ? c : baseChar);
            }

            return builder.ToString();
        }
    }
}
