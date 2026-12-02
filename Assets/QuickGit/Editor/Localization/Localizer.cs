using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace QuickGit.Localization
{
    public enum Language
    {
        English,
        Spanish
    }

    /// <summary>All the texts of one language. Adding a language = adding a pack (OCP).</summary>
    public interface ILanguagePack
    {
        Language Language { get; }

        /// <summary>The language's name in that language ("English", "Español").</summary>
        string NativeName { get; }

        IReadOnlyDictionary<TextId, string> Texts { get; }
    }

    /// <summary>Gives every user-facing text in the selected language.</summary>
    public interface ILocalizer
    {
        Language Language { get; }
        IReadOnlyList<Language> AvailableLanguages { get; }
        void SetLanguage(Language language);
        string NativeName(Language language);

        /// <summary>The text for <paramref name="id"/>, with {0}, {1}... replaced by <paramref name="args"/>.</summary>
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
        private readonly Dictionary<Language, ILanguagePack> _packs;

        public Language Language { get; private set; }
        public IReadOnlyList<Language> AvailableLanguages { get; }

        public Localizer(Language language = Language.English, IEnumerable<ILanguagePack> packs = null)
        {
            _packs = (packs ?? DefaultPacks()).ToDictionary(p => p.Language);
            AvailableLanguages = _packs.Keys.OrderBy(l => l).ToList();
            Language = _packs.ContainsKey(language) ? language : Language.English;
        }

        public static IEnumerable<ILanguagePack> DefaultPacks() => new ILanguagePack[] { new EnglishPack(), new SpanishPack() };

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
            if (!TryGet(Language, id, out var template) && !TryGet(Language.English, id, out template))
                return id.ToString();

            return args == null || args.Length == 0 ? template : string.Format(CultureInfo.InvariantCulture, template, args);
        }

        private bool TryGet(Language language, TextId id, out string text)
        {
            text = null;
            return _packs.TryGetValue(language, out var pack) && pack.Texts.TryGetValue(id, out text);
        }
    }
}
