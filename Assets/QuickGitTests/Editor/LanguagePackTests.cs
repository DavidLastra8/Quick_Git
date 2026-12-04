using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using QuickGit.Localization;

namespace QuickGit.Tests
{
    /// <summary>
    /// Checks every language pack against English. Run them from Window > General > Test Runner > EditMode.
    /// A red test names the text (TextId) to fix.
    /// </summary>
    public sealed class LanguagePackTests
    {
        private static readonly Regex Placeholder = new Regex(@"\{(\d+)[}|]");
        private static readonly Regex PluralToken = new Regex(@"\{\d+\|([^{}]*)\}");

        private static readonly ILanguagePack English = new EnglishPack();
        private static IEnumerable<TextId> AllIds => Enum.GetValues(typeof(TextId)).Cast<TextId>();

        private static IEnumerable<ILanguagePack> Packs() => Localizer.DefaultPacks();

        [TestCaseSource(nameof(Packs))]
        public void HasEveryText(ILanguagePack pack)
        {
            var missing = AllIds.Where(id => !pack.Texts.ContainsKey(id)).ToList();
            Assert.IsEmpty(missing, $"{pack.NativeName}: missing texts: {string.Join(", ", missing)}");
        }

        [TestCaseSource(nameof(Packs))]
        public void HasNoEmptyText(ILanguagePack pack)
        {
            var empty = pack.Texts.Where(pair => string.IsNullOrWhiteSpace(pair.Value)).Select(pair => pair.Key).ToList();
            Assert.IsEmpty(empty, $"{pack.NativeName}: empty texts: {string.Join(", ", empty)}");
        }

        [TestCaseSource(nameof(Packs))]
        public void KeepsTheSamePlaceholdersAsEnglish(ILanguagePack pack)
        {
            var wrong = AllIds
                .Where(id => pack.Texts.ContainsKey(id) && !Holes(pack.Texts[id]).SetEquals(Holes(English.Texts[id])))
                .Select(id => $"{id} (English uses {string.Join(", ", Holes(English.Texts[id]).Select(h => "{" + h + "}"))})")
                .ToList();
            Assert.IsEmpty(wrong, $"{pack.NativeName}: {{0}}, {{1}}... must stay the same as in English:\n" + string.Join("\n", wrong));
        }

        [TestCaseSource(nameof(Packs))]
        public void PluralsHaveEveryForm(ILanguagePack pack)
        {
            var wrong = pack.Texts
                .Where(pair => PluralToken.Matches(pair.Value).Cast<Match>().Any(m => m.Groups[1].Value.Split('|').Length != pack.PluralFormCount))
                .Select(pair => pair.Key)
                .ToList();
            Assert.IsEmpty(wrong, $"{pack.NativeName}: plurals need {pack.PluralFormCount} forms, e.g. {{0|...|...}}: {string.Join(", ", wrong)}");
        }

        [TestCaseSource(nameof(Packs))]
        public void EveryTextCanBeFormatted(ILanguagePack pack)
        {
            var localizer = new Localizer(pack.Language);
            var broken = new List<string>();
            foreach (var id in AllIds)
            {
                var holes = Holes(English.Texts[id]);
                var args = Enumerable.Range(0, holes.Count == 0 ? 0 : holes.Max(int.Parse) + 1).Select(i => (object)(i + 2)).ToArray();
                try { localizer.Get(id, args); }
                catch (FormatException) { broken.Add(id.ToString()); }
            }

            Assert.IsEmpty(broken, $"{pack.NativeName}: broken braces {{ }}: {string.Join(", ", broken)}");
        }

        /// <summary>Not an error: lists what is still in English, so the translator knows what is left.</summary>
        [TestCaseSource(nameof(Packs))]
        public void ReportsUntranslatedTexts(ILanguagePack pack)
        {
            if (pack.Language == Language.English) Assert.Pass("English is the reference.");

            var english = AllIds.Where(id => pack.Texts.TryGetValue(id, out var text) && text == EnglishWithPadding(id, pack)).ToList();
            if (english.Count == 0) Assert.Pass($"{pack.NativeName}: everything translated.");

            Assert.Inconclusive($"{pack.NativeName}: {english.Count} of {AllIds.Count()} texts are still the English original " +
                                "(some, like 'Pull' or 'GitHub', may be fine as they are):\n" + string.Join(", ", english));
        }

        private static HashSet<string> Holes(string text) =>
            new HashSet<string>(Placeholder.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value));

        // The untranslated Russian texts repeat the English plural so they have 3 forms.
        private static string EnglishWithPadding(TextId id, ILanguagePack pack) =>
            PluralToken.Replace(English.Texts[id], m =>
            {
                var forms = m.Groups[1].Value.Split('|').ToList();
                while (forms.Count < pack.PluralFormCount) forms.Add(forms[forms.Count - 1]);
                return m.Value.Substring(0, m.Value.IndexOf('|')) + "|" + string.Join("|", forms) + "}";
            });
    }
}
