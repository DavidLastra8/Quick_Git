using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace QuickGit.Localization
{
    public enum Language
    {
        English,
        Spanish,
        Russian
    }

    /// <summary>All the texts of one language. Adding a language = adding a pack (OCP).</summary>
    public interface ILanguagePack
    {
        Language Language { get; }

        /// <summary>The language's name in that language ("English", "Español").</summary>
        string NativeName { get; }

        /// <summary>How many plural forms the language has (English and Spanish 2, Russian 3).</summary>
        int PluralFormCount { get; }

        /// <summary>Which plural form (0-based) goes with <paramref name="count"/>.</summary>
        int PluralIndex(long count);

        IReadOnlyDictionary<TextId, string> Texts { get; }
    }

    /// <summary>Gives every user-facing text in the selected language.</summary>
    public interface ILocalizer
    {
        Language Language { get; }
        IReadOnlyList<Language> AvailableLanguages { get; }
        void SetLanguage(Language language);
        string NativeName(Language language);

        /// <summary>
        /// The text for <paramref name="id"/>, with {0}, {1}... replaced by <paramref name="args"/>.
        /// Plurals: "{0|file|files}" picks the form that matches the number in argument 0.
        /// </summary>
        string Get(TextId id, params object[] args);
    }

    /// <summary>Remembers the chosen language between sessions.</summary>
    public interface ILanguageStore
    {
        Language Load();
        void Save(Language language);
    }

    public sealed class Localizer : ILocalizer
    {
        // {0|form|form|...}: the number is argument 0; forms are chosen by the language's plural rule.
        private static readonly Regex PluralToken = new Regex(@"\{(\d+)\|([^{}]*)\}");

        private readonly Dictionary<Language, ILanguagePack> _packs;

        public Language Language { get; private set; }
        public IReadOnlyList<Language> AvailableLanguages { get; }

        public Localizer(Language language = Language.English, IEnumerable<ILanguagePack> packs = null)
        {
            _packs = (packs ?? DefaultPacks()).ToDictionary(p => p.Language);
            AvailableLanguages = _packs.Keys.OrderBy(l => l).ToList();
            Language = _packs.ContainsKey(language) ? language : Language.English;
        }

        public static IEnumerable<ILanguagePack> DefaultPacks() => new ILanguagePack[] { new EnglishPack(), new SpanishPack(), new RussianPack() };

        /// <summary>For optional constructor parameters: English when nothing was injected.</summary>
        public static ILocalizer OrDefault(ILocalizer texts) => texts ?? new Localizer();

        public void SetLanguage(Language language)
        {
            if (_packs.ContainsKey(language)) Language = language;
        }

        public string NativeName(Language language) =>
            _packs.TryGetValue(language, out var pack) ? pack.NativeName : language.ToString();

        public string Get(TextId id, params object[] args)
        {
            // Missing in the selected language → English → the id itself (never an exception in the UI).
            var pack = _packs[Language];
            if (!pack.Texts.TryGetValue(id, out var template))
            {
                if (!TryGet(Language.English, id, out template)) return id.ToString();
                pack = _packs[Language.English];
            }

            if (args == null || args.Length == 0) return template;

            template = ResolvePlurals(template, args, pack);
            return string.Format(CultureInfo.InvariantCulture, template, args);
        }

        private static string ResolvePlurals(string template, object[] args, ILanguagePack pack)
        {
            return PluralToken.Replace(template, match =>
            {
                var forms = match.Groups[2].Value.Split('|');
                var index = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                if (index >= args.Length || !TryGetCount(args[index], out var count)) return forms[forms.Length - 1];

                // A translation with fewer forms than the language needs uses its last form.
                var form = pack.PluralIndex(Math.Abs(count));
                return forms[Math.Min(Math.Max(form, 0), forms.Length - 1)];
            });
        }

        private static bool TryGetCount(object value, out long count)
        {
            try
            {
                count = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception exception) when (exception is FormatException || exception is InvalidCastException || exception is OverflowException)
            {
                count = 0;
                return false;
            }
        }

        private bool TryGet(Language language, TextId id, out string text)
        {
            text = null;
            return _packs.TryGetValue(language, out var pack) && pack.Texts.TryGetValue(id, out text);
        }
    }
}
