using System.Collections.Generic;
using QuickGit.Core;
using QuickGit.Git;
using QuickGit.GitHub;
using QuickGit.Localization;
using QuickGit.Presentation;
using QuickGit.Unity;
using QuickGit.UseCases;
using UnityEditor;

namespace QuickGit.Composition
{
    /// <summary>
    /// Composition root: the ONLY place that knows the concrete classes. To swap GitHub for
    /// GitLab, or EditorPrefs for an encrypted store, only this file changes.
    /// </summary>
    public static class QuickGitComposer
    {
        public const string GitExecutablePrefKey = "QuickGit.GitExecutable";
        private const string TokenPrefKey = "QuickGit.GitHub.Token";
        private const string LanguagePrefKey = "QuickGit.Language";

        public static QuickGitPresenter Compose(IQuickGitView view)
        {
            EditorPrefsMigration.MigrateLegacyKeys();

            var project = new UnityProjectInfo();
            var tokens = new EditorPrefsTokenStore(TokenPrefKey);
            var languageStore = new EditorPrefsLanguageStore(LanguagePrefKey);
            var texts = new Localizer(languageStore.Load());

            // GIT_TERMINAL_PROMPT=0: if credentials are missing git fails instead of waiting
            // for a password in an invisible console.
            var runner = new ProcessCommandRunner(
                EditorPrefs.GetString(GitExecutablePrefKey, "git"),
                new Dictionary<string, string> { { "GIT_TERMINAL_PROMPT", "0" } },
                texts);

            var git = new GitCommandExecutor(runner, project.RootPath, new GitHubTokenAuthArgumentsProvider(tokens));

            var inspector = new GitRepositoryInspector(git);
            var initializer = new GitRepositoryInitializer(git, new UnityGitIgnoreTemplate(), texts: texts);
            var sync = new GitSyncService(git, texts);
            var commits = new GitCommitService(git, texts);
            var gitHubApi = new GitHubApiClient(tokens, texts: texts);
            var host = new GitHubRepositoryHost(gitHubApi, texts);
            var health = new UnityProjectHealthChecker();
            var protection = new ProtectedBranchPolicy("main", "master");

            return new QuickGitPresenter(view, new QuickGitDependencies
            {
                Inspector = inspector,
                Initializer = initializer,
                Branches = new GitBranchService(git, texts),
                Sync = sync,
                CreateCommit = new CreateCommitUseCase(commits, health, texts),
                Publish = new PublishRepositoryUseCase(inspector, initializer, commits, new GitRemoteService(git, texts), sync, host, texts),
                PushGuard = new PushGuard(protection, health, new GitCommitReader(git), texts),
                BranchProtection = protection,
                Host = host,
                RemoteLocator = new GitHubRemoteLocator(),
                RemoteSettings = new GitHubRepositorySettings(gitHubApi, texts),
                Collaborators = new GitHubCollaboratorService(gitHubApi, texts),
                Tokens = tokens,
                Assets = new UnityEditorAssetSynchronizer(),
                Health = health,
                UrlOpener = new UnityUrlOpener(),
                Project = project,
                BranchNames = new GitBranchNameSanitizer(),
                RepositoryNames = new GitHubRepositoryNameSanitizer(),
                Texts = texts,
                LanguageStore = languageStore
            });
        }
    }
}
