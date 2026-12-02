# Translating Quick Git

Everything you need to translate is in one file. For Russian, that file is `RussianPack.cs`. You only change the text between quotes. No other code needs to change.

## What a text looks like

```csharp
// CommitNChanges · window · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
// EN: "Commit {0} {0|change|changes}"
[TextId.CommitNChanges] = "Commit {0} {0|change|changes|changes}",
```

- **First comment:** shows where the text appears, what each `{0}`, `{1}`… stands for, and whether the text has a plural.
  - `window` means a label, button or tooltip in the Quick Git window.
  - `log/dialog` means a line in the log area or a confirmation dialog.
- **`// EN:`** is the English original. Leave this line as it is.
- **The last line** holds the text to translate. It starts as English. Replace only what is between the quotes:

```csharp
[TextId.CommitNChanges] = "Commit: {0} {0|изменение|изменения|изменений}",
```

## Rules

1. **Do not touch** `[TextId.…]`, the commas or the quotes that open and close the text.
2. **Keep every `{0}`, `{1}`, `{2}`…** These get replaced by names and numbers. You may move them anywhere in the sentence, but don't remove or renumber them.
3. **`\n` is a line break**, and `\n\n` is an empty line. Keep them where a dialog needs them.
4. **To write a quote inside a text, use `\"`.** For example: `"Коммит создан: \"{0}\""`.
5. **Git words may stay in English.** For example: commit, push, pull, fetch, branch names, `origin`, `.gitignore`, GitHub. Use whatever Russian Unity users would expect.
6. **Keep texts short.** Buttons grow to fit, but very long labels make the window wider.

## Plurals

Russian has three forms, and Quick Git chooses the right one for each number:

| Form | Numbers | Example |
|------|---------|---------|
| 1st | 1, 21, 31, 101… | 1 файл |
| 2nd | 2–4, 22–24, 32–34… | 2 файла |
| 3rd | 0, 5–20, 25–30, 111… | 5 файлов, 11 файлов |

Write them as `{0|first|second|third}`, where the number is the one in `{0}`. A plural can contain several words. Write one wherever a word changes with the number:

```csharp
"{0} {0|файл не будет включён|файла не будут включены|файлов не будут включены} в push."
```

## Checking your work

1. Copy or clone the Quick Git repository and open it in Unity.
2. Open **Window ▸ Quick Git**. In the language list at the top right, choose **Русский**. The window updates instantly, and texts you haven't translated yet show in English.
3. Open **Window ▸ General ▸ Test Runner ▸ EditMode** and click **Run All**.
   - **Red:** something is broken. The message names the `TextId` to fix, for example a missing `{0}` or a plural without 3 forms.
   - **Grey (inconclusive):** lists the texts still in English. Some can stay in English on purpose (for example *Pull*, *Push*, *GitHub*).
4. Check the longest dialogs, such as deleting a branch, publishing and protected branches, to see how they read.

## Adding another language

1. Add the language to the `Language` enum in `Localizer.cs`.
2. Copy `RussianPack.cs`, then change its name, `Language`, `NativeName` and plural rule (`PluralFormCount` and `PluralIndex`).
3. Add the new pack to `Localizer.DefaultPacks()`. Optionally, map its `SystemLanguage` in `EditorPrefsLanguageStore.Load`.
4. Run the tests.
