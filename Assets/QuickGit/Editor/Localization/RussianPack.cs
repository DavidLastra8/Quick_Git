using System.Collections.Generic;

namespace QuickGit.Localization
{
    /// <summary>
    /// Russian. TO TRANSLATE: replace each English value with its Russian translation.
    /// Above every text: where it appears, what each {0}, {1}... is, and the English original.
    /// Read TRANSLATING.md first. Untranslated texts show in English, so the tool always works.
    /// </summary>
    public sealed class RussianPack : ILanguagePack
    {
        public Language Language => Language.Russian;
        public string NativeName => "Русский";

        public int PluralFormCount => 3;

        /// <summary>Russian plural rule: 1, 21, 31... → 0 (файл) · 2-4, 22-24... → 1 (файла) · 0, 5-20, 25-30... → 2 (файлов).</summary>
        public int PluralIndex(long count)
        {
            var lastDigit = count % 10;
            var lastTwoDigits = count % 100;
            if (lastDigit == 1 && lastTwoDigits != 11) return 0;
            if (lastDigit >= 2 && lastDigit <= 4 && (lastTwoDigits < 12 || lastTwoDigits > 14)) return 1;
            return 2;
        }

        public IReadOnlyDictionary<TextId, string> Texts { get; } = new Dictionary<TextId, string>
        {
            // CouldNotRun · log/dialog · {0} = program name (git), {1} = error detail
            // EN: "Could not run '{0}': {1}"
            [TextId.CouldNotRun] = "Could not run '{0}': {1}",

            // CommitTitleEmpty · log/dialog
            // EN: "The commit title cannot be empty."
            [TextId.CommitTitleEmpty] = "The commit title cannot be empty.",

            // DetachedHeadAt · log/dialog · {0} = commit id (abc1234)
            // EN: "(detached HEAD at {0})"
            [TextId.DetachedHeadAt] = "(detached HEAD at {0})",

            // SwitchedToBranch · log/dialog · {0} = branch name
            // EN: "Switched to branch '{0}'."
            [TextId.SwitchedToBranch] = "Switched to branch '{0}'.",

            // CouldNotSwitchBranch · log/dialog · {0} = branch name
            // EN: "Could not switch to '{0}'"
            [TextId.CouldNotSwitchBranch] = "Could not switch to '{0}'",

            // EnterValidBranchName · log/dialog
            // EN: "Enter a valid branch name."
            [TextId.EnterValidBranchName] = "Enter a valid branch name.",

            // InvalidGitBranchName · log/dialog · {0} = branch name
            // EN: "'{0}' is not a valid git branch name."
            [TextId.InvalidGitBranchName] = "'{0}' is not a valid git branch name.",

            // BranchCreated · log/dialog · {0} = branch name
            // EN: "Branch '{0}' created and checked out."
            [TextId.BranchCreated] = "Branch '{0}' created and checked out.",

            // CouldNotCreateBranch · log/dialog · {0} = branch name
            // EN: "Could not create branch '{0}'"
            [TextId.CouldNotCreateBranch] = "Could not create branch '{0}'",

            // OnlyOtherLocalBranchesDeletable · log/dialog
            // EN: "Only local branches other than the current one can be deleted."
            [TextId.OnlyOtherLocalBranchesDeletable] = "Only local branches other than the current one can be deleted.",

            // LocalBranchDeleted · log/dialog · {0} = branch name
            // EN: "Local branch '{0}' deleted."
            [TextId.LocalBranchDeleted] = "Local branch '{0}' deleted.",

            // CouldNotDeleteBranch · log/dialog · {0} = branch name
            // EN: "Could not delete branch '{0}'"
            [TextId.CouldNotDeleteBranch] = "Could not delete branch '{0}'",

            // BranchNotOnRemote · log/dialog · {0} = branch name
            // EN: "'{0}' does not exist on the remote."
            [TextId.BranchNotOnRemote] = "'{0}' does not exist on the remote.",

            // RemoteBranchDeleted · log/dialog · {0} = branch name, {1} = remote name (origin)
            // EN: "Branch '{0}' deleted from {1}."
            [TextId.RemoteBranchDeleted] = "Branch '{0}' deleted from {1}.",

            // CouldNotDeleteRemoteBranch · log/dialog · {0} = branch name
            // EN: "Could not delete '{0}' from the remote"
            [TextId.CouldNotDeleteRemoteBranch] = "Could not delete '{0}' from the remote",

            // CouldNotStage · log/dialog
            // EN: "Could not stage the changes"
            [TextId.CouldNotStage] = "Could not stage the changes",

            // NoChangesToCommit · log/dialog
            // EN: "There are no changes to commit."
            [TextId.NoChangesToCommit] = "There are no changes to commit.",

            // CommitCreated · log/dialog · {0} = commit title
            // EN: "Commit created: \"{0}\""
            [TextId.CommitCreated] = "Commit created: \"{0}\"",

            // GitIdentityMissing · log/dialog
            // EN: "Git does not know who you are. Run this once in a terminal:\ngit config --global user.name \"Your Name\"\ngit config --global user.email \"you@example.com\""
            [TextId.GitIdentityMissing] = "Git does not know who you are. Run this once in a terminal:\ngit config --global user.name \"Your Name\"\ngit config --global user.email \"you@example.com\"",

            // CouldNotCreateCommit · log/dialog
            // EN: "Could not create the commit"
            [TextId.CouldNotCreateCommit] = "Could not create the commit",

            // FetchCompleted · log/dialog
            // EN: "Fetch completed."
            [TextId.FetchCompleted] = "Fetch completed.",

            // FetchFailed · log/dialog
            // EN: "Fetch failed"
            [TextId.FetchFailed] = "Fetch failed",

            // PullCompleted · log/dialog
            // EN: "Pull completed."
            [TextId.PullCompleted] = "Pull completed.",

            // PullCompletedWithOutput · log/dialog · {0} = git output
            // EN: "Pull completed:\n{0}"
            [TextId.PullCompletedWithOutput] = "Pull completed:\n{0}",

            // PullFailed · log/dialog
            // EN: "Pull failed"
            [TextId.PullFailed] = "Pull failed",

            // PushCompleted · log/dialog · {0} = branch
            // EN: "Push of '{0}' completed."
            [TextId.PushCompleted] = "Push of '{0}' completed.",

            // PushFailed · log/dialog
            // EN: "Push failed"
            [TextId.PushFailed] = "Push failed",

            // RemoteConfigured · log/dialog · {0} = remote name (origin), {1} = URL
            // EN: "Remote '{0}' → {1}"
            [TextId.RemoteConfigured] = "Remote '{0}' → {1}",

            // CouldNotConfigureRemote · log/dialog · {0} = name
            // EN: "Could not configure remote '{0}'"
            [TextId.CouldNotConfigureRemote] = "Could not configure remote '{0}'",

            // CouldNotInitRepo · log/dialog
            // EN: "Could not initialize the repository"
            [TextId.CouldNotInitRepo] = "Could not initialize the repository",

            // RepoInitialized · log/dialog · {0} = project folder, {1} = branch name
            // EN: "Repository initialized in '{0}' (branch '{1}')."
            [TextId.RepoInitialized] = "Repository initialized in '{0}' (branch '{1}').",

            // RepoNameRequired · log/dialog
            // EN: "The repository name is required."
            [TextId.RepoNameRequired] = "The repository name is required.",

            // RepoNameInvalidChars · log/dialog
            // EN: "The name can only contain letters, numbers, '.', '-' and '_' (max. 100)."
            [TextId.RepoNameInvalidChars] = "The name can only contain letters, numbers, '.', '-' and '_' (max. 100).",

            // TokenRejected · log/dialog
            // EN: "GitHub rejected the token (invalid or expired)."
            [TextId.TokenRejected] = "GitHub rejected the token (invalid or expired).",

            // GitHubDenied · log/dialog
            // EN: "GitHub denied the request. The token needs the 'repo' scope and you need admin rights on the repository."
            [TextId.GitHubDenied] = "GitHub denied the request. The token needs the 'repo' scope and you need admin rights on the repository.",

            // GitHubNotFound · log/dialog
            // EN: "Not found on GitHub (or the token cannot see it)."
            [TextId.GitHubNotFound] = "Not found on GitHub (or the token cannot see it).",

            // GitHubStatusCode · log/dialog · {0} = HTTP status code
            // EN: "GitHub responded with status code {0}."
            [TextId.GitHubStatusCode] = "GitHub responded with status code {0}.",

            // NoGitHubToken · log/dialog
            // EN: "No GitHub token is configured."
            [TextId.NoGitHubToken] = "No GitHub token is configured.",

            // ConnectedAs · log/dialog · {0} = GitHub username
            // EN: "Connected to GitHub as {0}."
            [TextId.ConnectedAs] = "Connected to GitHub as {0}.",

            // RepoCreatedOnGitHub · log/dialog · {0} = repository (owner/name)
            // EN: "Repository '{0}' created on GitHub."
            [TextId.RepoCreatedOnGitHub] = "Repository '{0}' created on GitHub.",

            // RepoNotFoundOrNoAccess · log/dialog · {0} = repository (owner/name)
            // EN: "Repository '{0}' was not found, or your token cannot access it."
            [TextId.RepoNotFoundOrNoAccess] = "Repository '{0}' was not found, or your token cannot access it.",

            // RepoNowPrivate · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' is now private."
            [TextId.RepoNowPrivate] = "'{0}' is now private.",

            // RepoNowPublic · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' is now public."
            [TextId.RepoNowPublic] = "'{0}' is now public.",

            // InvalidGitHubUsername · log/dialog · {0} = GitHub username
            // EN: "'{0}' is not a valid GitHub username."
            [TextId.InvalidGitHubUsername] = "'{0}' is not a valid GitHub username.",

            // OwnerAlreadyHasAccess · log/dialog
            // EN: "The owner already has full access to the repository."
            [TextId.OwnerAlreadyHasAccess] = "The owner already has full access to the repository.",

            // InvitationSent · log/dialog · {0} = GitHub username
            // EN: "Invitation sent to @{0}. They must accept it (GitHub notifications or email) before they can push."
            [TextId.InvitationSent] = "Invitation sent to @{0}. They must accept it (GitHub notifications or email) before they can push.",

            // AlreadyCollaborator · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} already has access to '{1}'."
            [TextId.AlreadyCollaborator] = "@{0} already has access to '{1}'.",

            // GitHubUserNotFound · log/dialog · {0} = GitHub username
            // EN: "GitHub user '@{0}' does not exist."
            [TextId.GitHubUserNotFound] = "GitHub user '@{0}' does not exist.",

            // CollaboratorRemoved · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} no longer has access to '{1}'."
            [TextId.CollaboratorRemoved] = "@{0} no longer has access to '{1}'.",

            // InvitationCancelled · log/dialog · {0} = GitHub username
            // EN: "Invitation for @{0} cancelled."
            [TextId.InvitationCancelled] = "Invitation for @{0} cancelled.",

            // InvitationGone · log/dialog
            // EN: "That invitation no longer exists (it may have been accepted)."
            [TextId.InvitationGone] = "That invitation no longer exists (it may have been accepted).",

            // GitNotInstalled · log/dialog
            // EN: "Git is not installed or not in the PATH."
            [TextId.GitNotInstalled] = "Git is not installed or not in the PATH.",

            // RepoAlreadyHasRemote · log/dialog · {0} = remote name (origin), {1} = remote URL
            // EN: "The repository already has a '{0}' remote: {1}"
            [TextId.RepoAlreadyHasRemote] = "The repository already has a '{0}' remote: {1}",

            // InitializingLocalRepo · log/dialog
            // EN: "Initializing local repository..."
            [TextId.InitializingLocalRepo] = "Initializing local repository...",

            // CreatingInitialCommit · log/dialog
            // EN: "Creating initial commit (may take a while on big projects)..."
            [TextId.CreatingInitialCommit] = "Creating initial commit (may take a while on big projects)...",

            // CreatingRepoOn · log/dialog · {0} = service name (GitHub)
            // EN: "Creating repository on {0}..."
            [TextId.CreatingRepoOn] = "Creating repository on {0}...",

            // ConfiguringRemote · log/dialog
            // EN: "Configuring remote..."
            [TextId.ConfiguringRemote] = "Configuring remote...",

            // UploadingProject · log/dialog
            // EN: "Uploading the project (initial push)..."
            [TextId.UploadingProject] = "Uploading the project (initial push)...",

            // RepoCreatedPushFailed · log/dialog · {0} = repository URL, {1} = git message
            // EN: "The repository was created ({0}) but the push failed:\n{1}"
            [TextId.RepoCreatedPushFailed] = "The repository was created ({0}) but the push failed:\n{1}",

            // ProjectPublishedAt · log/dialog · {0} = repository URL
            // EN: "Project published at {0}"
            [TextId.ProjectPublishedAt] = "Project published at {0}",

            // CommitMarkedWithErrors · log/dialog
            // EN: "The project had compile errors: this commit is marked and cannot be pushed to main/master."
            [TextId.CommitMarkedWithErrors] = "The project had compile errors: this commit is marked and cannot be pushed to main/master.",

            // PushBlockedCompileErrors · log/dialog · {0} = branch
            // EN: "The project has compile errors: you cannot push to '{0}'. Fix them, or create another branch and push there."
            [TextId.PushBlockedCompileErrors] = "The project has compile errors: you cannot push to '{0}'. Fix them, or create another branch and push there.",

            // PushBlockedLastCommit · log/dialog · {0} = branch
            // EN: "The last commit was made with compile errors: you cannot push to '{0}'. Make a new commit with the errors fixed, or push it to another branch."
            [TextId.PushBlockedLastCommit] = "The last commit was made with compile errors: you cannot push to '{0}'. Make a new commit with the errors fixed, or push it to another branch.",

            // RefreshingStatus · log/dialog
            // EN: "Refreshing status..."
            [TextId.RefreshingStatus] = "Refreshing status...",

            // AnalyzingProject · log/dialog, window
            // EN: "Analyzing the project..."
            [TextId.AnalyzingProject] = "Analyzing the project...",

            // VerifyingToken · log/dialog
            // EN: "Verifying token..."
            [TextId.VerifyingToken] = "Verifying token...",

            // Fetching · log/dialog
            // EN: "Fetching..."
            [TextId.Fetching] = "Fetching...",

            // BranchNoUpstream · log/dialog · {0} = branch name
            // EN: "Branch '{0}' does not track any remote branch. Push it first."
            [TextId.BranchNoUpstream] = "Branch '{0}' does not track any remote branch. Push it first.",

            // Pulling · log/dialog
            // EN: "Pulling..."
            [TextId.Pulling] = "Pulling...",

            // NoCommitsToPush · log/dialog
            // EN: "There are no commits to push yet."
            [TextId.NoCommitsToPush] = "There are no commits to push yet.",

            // DetachedHeadPush · log/dialog
            // EN: "You are in detached HEAD. Switch to a branch before pushing."
            [TextId.DetachedHeadPush] = "You are in detached HEAD. Switch to a branch before pushing.",

            // UncommittedNotPushed · log/dialog · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "{0} uncommitted {0|file|files} will not be included in the push."
            [TextId.UncommittedNotPushed] = "{0} uncommitted {0|file|files|files} will not be included in the push.",

            // Pushing · log/dialog
            // EN: "Pushing..."
            [TextId.Pushing] = "Pushing...",

            // CreatingCommit · log/dialog
            // EN: "Creating commit..."
            [TextId.CreatingCommit] = "Creating commit...",

            // UncommittedChangesTitle · log/dialog
            // EN: "Uncommitted changes"
            [TextId.UncommittedChangesTitle] = "Uncommitted changes",

            // UncommittedChangesMessage · log/dialog · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "You have {0} modified {0|file|files}. Git may refuse to switch branches or carry the changes over to the new branch.\n\nContinue?"
            [TextId.UncommittedChangesMessage] = "You have {0} modified {0|file|files|files}. Git may refuse to switch branches or carry the changes over to the new branch.\n\nContinue?",

            // BranchSwitchCancelled · log/dialog
            // EN: "Branch switch cancelled."
            [TextId.BranchSwitchCancelled] = "Branch switch cancelled.",

            // SwitchingTo · log/dialog · {0} = branch name
            // EN: "Switching to '{0}'..."
            [TextId.SwitchingTo] = "Switching to '{0}'...",

            // BranchNameAdjusted · log/dialog · {0} = branch name
            // EN: "Branch name adjusted to '{0}'."
            [TextId.BranchNameAdjusted] = "Branch name adjusted to '{0}'.",

            // CreatingBranch · log/dialog
            // EN: "Creating branch..."
            [TextId.CreatingBranch] = "Creating branch...",

            // CannotDeleteCurrentBranch · log/dialog
            // EN: "You cannot delete the branch you are on. Switch to another one first."
            [TextId.CannotDeleteCurrentBranch] = "You cannot delete the branch you are on. Switch to another one first.",

            // ProtectedBranchNotDeletable · log/dialog · {0} = branch name
            // EN: "'{0}' is a protected branch and cannot be deleted from here."
            [TextId.ProtectedBranchNotDeletable] = "'{0}' is a protected branch and cannot be deleted from here.",

            // DeleteRemoteBranchTitle · log/dialog
            // EN: "Delete remote branch"
            [TextId.DeleteRemoteBranchTitle] = "Delete remote branch",

            // DeleteRemoteBranchMessage · log/dialog · {0} = branch name, {1} = service name (GitHub)
            // EN: "Branch '{0}' will be deleted from {1} for the whole team.\n\nContinue?"
            [TextId.DeleteRemoteBranchMessage] = "Branch '{0}' will be deleted from {1} for the whole team.\n\nContinue?",

            // DeletingRemoteBranch · log/dialog
            // EN: "Deleting remote branch..."
            [TextId.DeletingRemoteBranch] = "Deleting remote branch...",

            // DeleteBranchTitle · log/dialog, window
            // EN: "Delete branch"
            [TextId.DeleteBranchTitle] = "Delete branch",

            // DeleteBranchAlsoRemote · log/dialog · {0} = branch name, {1} = service name (GitHub), {2} = remote branch (origin/…)
            // EN: "Branch '{0}' also exists on {1} ({2}).\n\nWhat do you want to delete?"
            [TextId.DeleteBranchAlsoRemote] = "Branch '{0}' also exists on {1} ({2}).\n\nWhat do you want to delete?",

            // LocalAndRemote · log/dialog · {0} = service name (GitHub)
            // EN: "Local and {0}"
            [TextId.LocalAndRemote] = "Local and {0}",

            // LocalOnly · log/dialog
            // EN: "Local only"
            [TextId.LocalOnly] = "Local only",

            // DeleteLocalBranchMessage · log/dialog · {0} = branch name
            // EN: "Local branch '{0}' will be deleted.\n\nContinue?"
            [TextId.DeleteLocalBranchMessage] = "Local branch '{0}' will be deleted.\n\nContinue?",

            // DeletingBranch · log/dialog · {0} = branch name
            // EN: "Deleting '{0}'..."
            [TextId.DeletingBranch] = "Deleting '{0}'...",

            // UnmergedBranchTitle · log/dialog
            // EN: "Branch with unmerged commits"
            [TextId.UnmergedBranchTitle] = "Branch with unmerged commits",

            // UnmergedBranchMessage · log/dialog · {0} = branch name
            // EN: "'{0}' has commits that are not in your current branch. If you delete it, those commits will be lost.\n\nDelete anyway?"
            [TextId.UnmergedBranchMessage] = "'{0}' has commits that are not in your current branch. If you delete it, those commits will be lost.\n\nDelete anyway?",

            // UnmergedBranchMessageRemote · log/dialog · {0} = branch name, {1} = remote branch (origin/…)
            // EN: "'{0}' has commits that are not in your current branch or in {1}. If you delete it, those commits will be lost.\n\nDelete anyway?"
            [TextId.UnmergedBranchMessageRemote] = "'{0}' has commits that are not in your current branch or in {1}. If you delete it, those commits will be lost.\n\nDelete anyway?",

            // DeletionCancelled · log/dialog
            // EN: "Deletion cancelled."
            [TextId.DeletionCancelled] = "Deletion cancelled.",

            // RemoteDeleteFailedAfterLocal · log/dialog · {0} = message (already translated), {1} = git error
            // EN: "{0}\nBut it could not be deleted on the remote:\n{1}"
            [TextId.RemoteDeleteFailedAfterLocal] = "{0}\nBut it could not be deleted on the remote:\n{1}",

            // InitializingRepository · log/dialog
            // EN: "Initializing repository..."
            [TextId.InitializingRepository] = "Initializing repository...",

            // RepoNameAdjusted · log/dialog · {0} = repository name
            // EN: "Repository name adjusted to '{0}'."
            [TextId.RepoNameAdjusted] = "Repository name adjusted to '{0}'.",

            // SetUpToken · log/dialog · {0} = service name (GitHub)
            // EN: "Set up a {0} token in the Account section."
            [TextId.SetUpToken] = "Set up a {0} token in the Account section.",

            // PublishProjectTitle · log/dialog
            // EN: "Publish project"
            [TextId.PublishProjectTitle] = "Publish project",

            // PublishPrivateMessage · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "A private repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?"
            [TextId.PublishPrivateMessage] = "A private repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?",

            // PublishPublicMessage · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "A PUBLIC repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?"
            [TextId.PublishPublicMessage] = "A PUBLIC repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?",

            // PublishingCancelled · log/dialog
            // EN: "Publishing cancelled."
            [TextId.PublishingCancelled] = "Publishing cancelled.",

            // PublishingTo · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "Publishing '{0}' to {1}..."
            [TextId.PublishingTo] = "Publishing '{0}' to {1}...",

            // Publishing · log/dialog
            // EN: "Publishing..."
            [TextId.Publishing] = "Publishing...",

            // TokenEmpty · log/dialog
            // EN: "The token is empty."
            [TextId.TokenEmpty] = "The token is empty.",

            // TokenRemoved · log/dialog
            // EN: "Token removed."
            [TextId.TokenRemoved] = "Token removed.",

            // LoadingRepoSettings · log/dialog · {0} = service name (GitHub)
            // EN: "Loading {0} repository settings..."
            [TextId.LoadingRepoSettings] = "Loading {0} repository settings...",

            // MakePrivateTitle · log/dialog
            // EN: "Make repository private"
            [TextId.MakePrivateTitle] = "Make repository private",

            // MakePrivateMessage · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' will become PRIVATE: only you and its collaborators will be able to see it.\n\nAnyone else who relies on it (links, clones, package installs) will lose access.\n\nContinue?"
            [TextId.MakePrivateMessage] = "'{0}' will become PRIVATE: only you and its collaborators will be able to see it.\n\nAnyone else who relies on it (links, clones, package installs) will lose access.\n\nContinue?",

            // MakePublicTitle · log/dialog
            // EN: "Make repository public"
            [TextId.MakePublicTitle] = "Make repository public",

            // MakePublicMessage · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' will become PUBLIC: anyone on the internet will be able to see and clone its code and its WHOLE history, including old commits.\n\nMake sure no commit contains secrets (tokens, passwords, keys).\n\nContinue?"
            [TextId.MakePublicMessage] = "'{0}' will become PUBLIC: anyone on the internet will be able to see and clone its code and its WHOLE history, including old commits.\n\nMake sure no commit contains secrets (tokens, passwords, keys).\n\nContinue?",

            // VisibilityChangeCancelled · log/dialog
            // EN: "Visibility change cancelled."
            [TextId.VisibilityChangeCancelled] = "Visibility change cancelled.",

            // ChangingVisibility · log/dialog
            // EN: "Changing visibility..."
            [TextId.ChangingVisibility] = "Changing visibility...",

            // TypeUsernameToInvite · log/dialog
            // EN: "Type the GitHub username of the person you want to invite."
            [TextId.TypeUsernameToInvite] = "Type the GitHub username of the person you want to invite.",

            // Inviting · log/dialog · {0} = GitHub username
            // EN: "Inviting {0}..."
            [TextId.Inviting] = "Inviting {0}...",

            // OwnerCannotBeRemoved · log/dialog
            // EN: "The owner of the repository cannot be removed."
            [TextId.OwnerCannotBeRemoved] = "The owner of the repository cannot be removed.",

            // RemoveCollaboratorTitle · log/dialog
            // EN: "Remove collaborator"
            [TextId.RemoveCollaboratorTitle] = "Remove collaborator",

            // RemoveCollaboratorMessage · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} will lose access to '{1}'.\n\nContinue?"
            [TextId.RemoveCollaboratorMessage] = "@{0} will lose access to '{1}'.\n\nContinue?",

            // RemovingCollaborator · log/dialog · {0} = GitHub username
            // EN: "Removing @{0}..."
            [TextId.RemovingCollaborator] = "Removing @{0}...",

            // CancelInvitationTitle · log/dialog
            // EN: "Cancel invitation"
            [TextId.CancelInvitationTitle] = "Cancel invitation",

            // CancelInvitationMessage · log/dialog · {0} = GitHub username
            // EN: "Cancel the pending invitation for @{0}?"
            [TextId.CancelInvitationMessage] = "Cancel the pending invitation for @{0}?",

            // CancellingInvitation · log/dialog · {0} = GitHub username
            // EN: "Cancelling invitation for @{0}..."
            [TextId.CancellingInvitation] = "Cancelling invitation for @{0}...",

            // RepoNotOnHostYet · log/dialog · {0} = service name (GitHub)
            // EN: "The repository is not on {0} yet. Publish it first."
            [TextId.RepoNotOnHostYet] = "The repository is not on {0} yet. Publish it first.",

            // OriginNotOnHost · log/dialog · {0} = service name (GitHub)
            // EN: "The 'origin' remote is not a {0} repository."
            [TextId.OriginNotOnHost] = "The 'origin' remote is not a {0} repository.",

            // AddTokenToManage · log/dialog · {0} = service name (GitHub)
            // EN: "Add a {0} token in the Account section to manage the repository."
            [TextId.AddTokenToManage] = "Add a {0} token in the Account section to manage the repository.",

            // LoadRepoSettingsFirst · log/dialog · {0} = service name (GitHub)
            // EN: "Load the {0} repository settings first."
            [TextId.LoadRepoSettingsFirst] = "Load the {0} repository settings first.",

            // NotAdmin · log/dialog · {0} = repository (owner/name)
            // EN: "You are not an admin of '{0}', so you cannot change its settings."
            [TextId.NotAdmin] = "You are not an admin of '{0}', so you cannot change its settings.",

            // OperationInProgress · log/dialog
            // EN: "Another operation is in progress. Wait for it to finish or press Cancel."
            [TextId.OperationInProgress] = "Another operation is in progress. Wait for it to finish or press Cancel.",

            // ScenesNotSaved · log/dialog
            // EN: "Operation cancelled: the open scenes were not saved."
            [TextId.ScenesNotSaved] = "Operation cancelled: the open scenes were not saved.",

            // OperationCancelled · log/dialog
            // EN: "Operation cancelled."
            [TextId.OperationCancelled] = "Operation cancelled.",

            // UnexpectedError · log/dialog · {0} = error type, {1} = error detail
            // EN: "Unexpected error: {0}: {1}"
            [TextId.UnexpectedError] = "Unexpected error: {0}: {1}",

            // PreviewRepoNameInvalid · log/dialog
            // EN: "Type a name: only letters, numbers, '.', '-' and '_'."
            [TextId.PreviewRepoNameInvalid] = "Type a name: only letters, numbers, '.', '-' and '_'.",

            // YourUsername · log/dialog
            // EN: "your-username"
            [TextId.YourUsername] = "your-username",

            // PreviewRepoAdjusted · log/dialog · {0} = repository name
            // EN: "It will be created as '{0}' (extra dashes and dots are removed)."
            [TextId.PreviewRepoAdjusted] = "It will be created as '{0}' (extra dashes and dots are removed).",

            // PreviewWillAppearAs · log/dialog · {0} = service name (GitHub)
            // EN: "It will appear on {0} as:"
            [TextId.PreviewWillAppearAs] = "It will appear on {0} as:",

            // PreviewBranchInvalid · log/dialog
            // EN: "That is not a valid branch name."
            [TextId.PreviewBranchInvalid] = "That is not a valid branch name.",

            // PreviewBranchAdjusted · log/dialog · {0} = branch name
            // EN: "It will be created as '{0}'."
            [TextId.PreviewBranchAdjusted] = "It will be created as '{0}'.",

            // PreviewBranchExists · log/dialog
            // EN: "A branch with this name already exists."
            [TextId.PreviewBranchExists] = "A branch with this name already exists.",

            // PreviewLocalBranch · log/dialog · {0} = service name (GitHub)
            // EN: "This is a local branch: it will appear on {0} once you publish the repository and push."
            [TextId.PreviewLocalBranch] = "This is a local branch: it will appear on {0} once you publish the repository and push.",

            // PreviewBranchHeading · log/dialog
            // EN: "The branch will be created as:"
            [TextId.PreviewBranchHeading] = "The branch will be created as:",

            // PreviewAfterFirstPush · log/dialog · {0} = service name (GitHub)
            // EN: "It will appear on {0} after its first push."
            [TextId.PreviewAfterFirstPush] = "It will appear on {0} after its first push.",

            // NoOriginRemote · log/dialog
            // EN: "The repository has no 'origin' remote. Publish it first."
            [TextId.NoOriginRemote] = "The repository has no 'origin' remote. Publish it first.",

            // LanguageChanged · log
            // EN: "Language: English"
            [TextId.LanguageChanged] = "Language: English",

            // Continue · window
            // EN: "Continue"
            [TextId.Continue] = "Continue",

            // Cancel · window
            // EN: "Cancel"
            [TextId.Cancel] = "Cancel",

            // Refresh · window
            // EN: "Refresh"
            [TextId.Refresh] = "Refresh",

            // GitNotFound · window
            // EN: "Git was not found. Install it and restart Unity, or set the executable path in Settings."
            [TextId.GitNotFound] = "Git was not found. Install it and restart Unity, or set the executable path in Settings.",

            // DownloadGit · window
            // EN: "Download Git"
            [TextId.DownloadGit] = "Download Git",

            // NotARepository · window
            // EN: "This project is not inside any Git repository."
            [TextId.NotARepository] = "This project is not inside any Git repository.",

            // CreateAndPublish · window
            // EN: "Create repository and publish"
            [TextId.CreateAndPublish] = "Create repository and publish",

            // OnlyInitLocal · window
            // EN: "Only initialize a local repository (no GitHub)"
            [TextId.OnlyInitLocal] = "Only initialize a local repository (no GitHub)",

            // Repository · window
            // EN: "Repository"
            [TextId.Repository] = "Repository",

            // CurrentBranch · window
            // EN: "Current branch"
            [TextId.CurrentBranch] = "Current branch",

            // Remote · window
            // EN: "Remote"
            [TextId.Remote] = "Remote",

            // NoRemote · window
            // EN: "(no remote)"
            [TextId.NoRemote] = "(no remote)",

            // LocalChanges · window
            // EN: "Local changes"
            [TextId.LocalChanges] = "Local changes",

            // Sync · window
            // EN: "Sync"
            [TextId.Sync] = "Sync",

            // AheadBehind · window · {0} = number of commits, {1} = number of commits
            // EN: "↑ {0} to push   ↓ {1} to pull"
            [TextId.AheadBehind] = "↑ {0} to push   ↓ {1} to pull",

            // NoUpstream · window
            // EN: "Branch has no upstream"
            [TextId.NoUpstream] = "Branch has no upstream",

            // OpenInBrowser · window
            // EN: "Open in browser"
            [TextId.OpenInBrowser] = "Open in browser",

            // NotLinkedToRemote · window
            // EN: "The local repository is not linked to any remote."
            [TextId.NotLinkedToRemote] = "The local repository is not linked to any remote.",

            // PublishTo · window · {0} = service name (GitHub)
            // EN: "Publish to {0}"
            [TextId.PublishTo] = "Publish to {0}",

            // NewRepositoryOn · window · {0} = service name (GitHub)
            // EN: "New repository on {0}"
            [TextId.NewRepositoryOn] = "New repository on {0}",

            // Name · window
            // EN: "Name"
            [TextId.Name] = "Name",

            // Description · window
            // EN: "Description"
            [TextId.Description] = "Description",

            // Private · window
            // EN: "Private"
            [TextId.Private] = "Private",

            // Public · window
            // EN: "Public"
            [TextId.Public] = "Public",

            // AddTokenFirst · window
            // EN: "Add a token in the Account section first."
            [TextId.AddTokenFirst] = "Add a token in the Account section first.",

            // PullStrategy · window
            // EN: "Pull strategy"
            [TextId.PullStrategy] = "Pull strategy",

            // PullFastForwardOnly · window
            // EN: "Fast-forward only (safe)"
            [TextId.PullFastForwardOnly] = "Fast-forward only (safe)",

            // PullMerge · window
            // EN: "Merge"
            [TextId.PullMerge] = "Merge",

            // PullRebase · window
            // EN: "Rebase"
            [TextId.PullRebase] = "Rebase",

            // Fetch · window
            // EN: "Fetch"
            [TextId.Fetch] = "Fetch",

            // ProtectedBranchInfo · window · {0} = branch name
            // EN: "'{0}' is a protected branch: pushes with compile errors are not allowed."
            [TextId.ProtectedBranchInfo] = "'{0}' is a protected branch: pushes with compile errors are not allowed.",

            // ChangedFiles · window · {0} = number of files
            // EN: "Changed files ({0})"
            [TextId.ChangedFiles] = "Changed files ({0})",

            // NoChanges · window
            // EN: "No changes since the last commit."
            [TextId.NoChanges] = "No changes since the last commit.",

            // HideMeta · window · {0} = number of files
            // EN: "Hide .meta files ({0})"
            [TextId.HideMeta] = "Hide .meta files ({0})",

            // AndMore · window · {0} = number of files
            // EN: "... and {0} more"
            [TextId.AndMore] = "... and {0} more",

            // ShowingXofY · window · {0} = number shown, {1} = total number of files
            // EN: "Showing {0} of {1}"
            [TextId.ShowingXofY] = "Showing {0} of {1}",

            // MetaHidden · window · {0} = number of files
            // EN: "({0} .meta hidden)"
            [TextId.MetaHidden] = "({0} .meta hidden)",

            // ScrollForMore · window
            // EN: "scroll to see the rest"
            [TextId.ScrollForMore] = "scroll to see the rest",

            // CommitWithCompileErrors · window
            // EN: "The project has compile errors. You can commit, but the commit will be marked and cannot be pushed to main/master (other branches are fine)."
            [TextId.CommitWithCompileErrors] = "The project has compile errors. You can commit, but the commit will be marked and cannot be pushed to main/master (other branches are fine).",

            // CommitTitlePlaceholder · window
            // EN: "Title (short summary of the change)"
            [TextId.CommitTitlePlaceholder] = "Title (short summary of the change)",

            // CommitDescriptionPlaceholder · window
            // EN: "Description (optional): what you changed and why"
            [TextId.CommitDescriptionPlaceholder] = "Description (optional): what you changed and why",

            // CommitNChanges · window · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "Commit {0} {0|change|changes}"
            [TextId.CommitNChanges] = "Commit {0} {0|change|changes|changes}",

            // Branches · window
            // EN: "Branches"
            [TextId.Branches] = "Branches",

            // NoBranchesYet · window
            // EN: "No branches yet (make the first commit)."
            [TextId.NoBranchesYet] = "No branches yet (make the first commit).",

            // NewBranch · window
            // EN: "New branch"
            [TextId.NewBranch] = "New branch",

            // Create · window
            // EN: "Create"
            [TextId.Create] = "Create",

            // NoDeletableBranches · window
            // EN: "(no branches can be deleted)"
            [TextId.NoDeletableBranches] = "(no branches can be deleted)",

            // Delete · window
            // EN: "Delete"
            [TextId.Delete] = "Delete",

            // ProtectedBranchesNote · window
            // EN: "main and master are protected: they cannot be deleted from here."
            [TextId.ProtectedBranchesNote] = "main and master are protected: they cannot be deleted from here.",

            // Account · window · {0} = service name (GitHub)
            // EN: "{0} account"
            [TextId.Account] = "{0} account",

            // ConnectedAsLabel · window
            // EN: "Connected as"
            [TextId.ConnectedAsLabel] = "Connected as",

            // TokenNotVerified · window
            // EN: "A token is saved but it could not be verified."
            [TextId.TokenNotVerified] = "A token is saved but it could not be verified.",

            // PersonalToken · window
            // EN: "Personal token"
            [TextId.PersonalToken] = "Personal token",

            // SaveToken · window
            // EN: "Save token"
            [TextId.SaveToken] = "Save token",

            // RemoveToken · window
            // EN: "Remove token"
            [TextId.RemoveToken] = "Remove token",

            // CreateToken · window
            // EN: "Create a token ('repo' scope) →"
            [TextId.CreateToken] = "Create a token ('repo' scope) →",

            // TokenStorageNote · window
            // EN: "The token is stored in this machine's EditorPrefs (unencrypted), never inside the project. It is used to create repositories and to authenticate pull/push over HTTPS."
            [TextId.TokenStorageNote] = "The token is stored in this machine's EditorPrefs (unencrypted), never inside the project. It is used to create repositories and to authenticate pull/push over HTTPS.",

            // Settings · window
            // EN: "Settings"
            [TextId.Settings] = "Settings",

            // GitExecutable · window
            // EN: "Git executable"
            [TextId.GitExecutable] = "Git executable",

            // GitExecutableHelp · window
            // EN: "Usually 'git'. On macOS, if Unity does not inherit your PATH, use e.g. /opt/homebrew/bin/git."
            [TextId.GitExecutableHelp] = "Usually 'git'. On macOS, if Unity does not inherit your PATH, use e.g. /opt/homebrew/bin/git.",

            // Apply · window
            // EN: "Apply"
            [TextId.Apply] = "Apply",

            // HostRepository · window · {0} = service name (GitHub)
            // EN: "{0} repository"
            [TextId.HostRepository] = "{0} repository",

            // LoadRepoSettings · window
            // EN: "Load repository settings"
            [TextId.LoadRepoSettings] = "Load repository settings",

            // ReadOnlySettings · window
            // EN: "You are not an admin of this repository, so its settings are read-only."
            [TextId.ReadOnlySettings] = "You are not an admin of this repository, so its settings are read-only.",

            // Visibility · window
            // EN: "Visibility"
            [TextId.Visibility] = "Visibility",

            // RefreshRepoSettings · window
            // EN: "Refresh repository settings"
            [TextId.RefreshRepoSettings] = "Refresh repository settings",

            // Collaborators · window · {0} = number
            // EN: "Collaborators ({0})"
            [TextId.Collaborators] = "Collaborators ({0})",

            // Owner · window
            // EN: "owner"
            [TextId.Owner] = "owner",

            // Remove · window
            // EN: "Remove"
            [TextId.Remove] = "Remove",

            // PendingInvitations · window · {0} = number
            // EN: "Pending invitations ({0})"
            [TextId.PendingInvitations] = "Pending invitations ({0})",

            // Pending · window
            // EN: "pending"
            [TextId.Pending] = "pending",

            // InviteUser · window
            // EN: "Invite user"
            [TextId.InviteUser] = "Invite user",

            // Invite · window
            // EN: "Invite"
            [TextId.Invite] = "Invite",

            // InviteHelpOrg · window
            // EN: "Type their GitHub username. They must accept the invitation before they get access."
            [TextId.InviteHelpOrg] = "Type their GitHub username. They must accept the invitation before they get access.",

            // InviteHelpPersonal · window
            // EN: "Type their GitHub username. On personal repositories every collaborator gets write access, and they must accept the invitation first."
            [TextId.InviteHelpPersonal] = "Type their GitHub username. On personal repositories every collaborator gets write access, and they must accept the invitation first.",

            // Log · window
            // EN: "Log"
            [TextId.Log] = "Log",

            // Clear · window
            // EN: "Clear"
            [TextId.Clear] = "Clear",

            // RemoteBranchPrefix · window
            // EN: "Remote"
            [TextId.RemoteBranchPrefix] = "Remote",

            // LocalBranchPrefix · window
            // EN: "Local"
            [TextId.LocalBranchPrefix] = "Local",

            // AlsoOnRemote · window
            // EN: "(also on remote)"
            [TextId.AlsoOnRemote] = "(also on remote)",

            // KindAdded · window
            // EN: "Added"
            [TextId.KindAdded] = "Added",

            // KindDeleted · window
            // EN: "Deleted"
            [TextId.KindDeleted] = "Deleted",

            // KindRenamed · window
            // EN: "Renamed"
            [TextId.KindRenamed] = "Renamed",

            // KindUntracked · window
            // EN: "Untracked (new)"
            [TextId.KindUntracked] = "Untracked (new)",

            // KindConflicted · window
            // EN: "Conflicted"
            [TextId.KindConflicted] = "Conflicted",

            // KindModified · window
            // EN: "Modified"
            [TextId.KindModified] = "Modified",

            // LanguageTooltip · window (tooltip of the language dropdown)
            // EN: "Language"
            [TextId.LanguageTooltip] = "Language",
        };
    }
}
