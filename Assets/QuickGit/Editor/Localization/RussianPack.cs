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
            [TextId.CouldNotRun] = "Не удалось запустить '{0}': {1}",

            // CommitTitleEmpty · log/dialog
            // EN: "The commit title cannot be empty."
            [TextId.CommitTitleEmpty] = "Заголовок коммита не может быть пустым.",

            // DetachedHeadAt · log/dialog · {0} = commit id (abc1234)
            // EN: "(detached HEAD at {0})"
            [TextId.DetachedHeadAt] = "(Отсоединённый HEAD на коммите {0})",

            // SwitchedToBranch · log/dialog · {0} = branch name
            // EN: "Switched to branch '{0}'."
            [TextId.SwitchedToBranch] = "Переключено на ветку '{0}'.",

            // CouldNotSwitchBranch · log/dialog · {0} = branch name
            // EN: "Could not switch to '{0}'"
            [TextId.CouldNotSwitchBranch] = "Не удалось переключиться на ветку '{0}'",

            // EnterValidBranchName · log/dialog
            // EN: "Enter a valid branch name."
            [TextId.EnterValidBranchName] = "Введите корректное имя ветки.",

            // InvalidGitBranchName · log/dialog · {0} = branch name
            // EN: "'{0}' is not a valid git branch name."
            [TextId.InvalidGitBranchName] = "'{0}' недопустимое имя ветки Git.",

            // BranchCreated · log/dialog · {0} = branch name
            // EN: "Branch '{0}' created and checked out."
            [TextId.BranchCreated] = "Ветка '{0}' создана и выполнено переключение на неё.",

            // CouldNotCreateBranch · log/dialog · {0} = branch name
            // EN: "Could not create branch '{0}'"
            [TextId.CouldNotCreateBranch] = "Не удалось создать ветку '{0}'",

            // OnlyOtherLocalBranchesDeletable · log/dialog
            // EN: "Only local branches other than the current one can be deleted."
            [TextId.OnlyOtherLocalBranchesDeletable] = "Можно удалять только локальные ветки, отличные от текущей.",

            // LocalBranchDeleted · log/dialog · {0} = branch name
            // EN: "Local branch '{0}' deleted."
            [TextId.LocalBranchDeleted] = "Локальная ветка '{0}' удалена.",

            // CouldNotDeleteBranch · log/dialog · {0} = branch name
            // EN: "Could not delete branch '{0}'"
            [TextId.CouldNotDeleteBranch] = "Не удалось удалить ветку '{0}'",

            // BranchNotOnRemote · log/dialog · {0} = branch name
            // EN: "'{0}' does not exist on the remote."
            [TextId.BranchNotOnRemote] = "Ветка '{0}' отсутствует в удалённом репозитории.",

            // RemoteBranchDeleted · log/dialog · {0} = branch name, {1} = remote name (origin)
            // EN: "Branch '{0}' deleted from {1}."
            [TextId.RemoteBranchDeleted] = "Ветка '{0}' удалена из удалённого репозитория {1}.",

            // CouldNotDeleteRemoteBranch · log/dialog · {0} = branch name
            // EN: "Could not delete '{0}' from the remote"
            [TextId.CouldNotDeleteRemoteBranch] = "Не удалось удалить ветку '{0}' из удалённого репозитория",

            // CouldNotStage · log/dialog
            // EN: "Could not stage the changes"
            [TextId.CouldNotStage] = "Не удалось добавить изменения в индекс",

            // NoChangesToCommit · log/dialog
            // EN: "There are no changes to commit."
            [TextId.NoChangesToCommit] = "Нет изменений для коммита.",

            // CommitCreated · log/dialog · {0} = commit title
            // EN: "Commit created: \"{0}\""
            [TextId.CommitCreated] = "Коммит создан: \"{0}\"",

            // GitIdentityMissing · log/dialog
            // EN: "Git does not know who you are. Run this once in a terminal:\ngit config --global user.name \"Your Name\"\ngit config --global user.email \"you@example.com\""
            [TextId.GitIdentityMissing] = "Git не знает, кто вы. Выполните эту команду один раз в терминале:\ngit config --global user.name \"Your Name\"\ngit config --global user.email \"you@example.com\"",

            // CouldNotCreateCommit · log/dialog
            // EN: "Could not create the commit"
            [TextId.CouldNotCreateCommit] = "Не удалось создать коммит",

            // FetchCompleted · log/dialog
            // EN: "Fetch completed."
            [TextId.FetchCompleted] = "Получение данных завершено.",

            // FetchFailed · log/dialog
            // EN: "Fetch failed"
            [TextId.FetchFailed] = "Не удалось получить данные",

            // PullCompleted · log/dialog
            // EN: "Pull completed."
            [TextId.PullCompleted] = "Слияние изменений завершено.",

            // PullCompletedWithOutput · log/dialog · {0} = git output
            // EN: "Pull completed:\n{0}"
            [TextId.PullCompletedWithOutput] = "Слияние изменений завершено:\n{0}",

            // PullFailed · log/dialog
            // EN: "Pull failed"
            [TextId.PullFailed] = "Не удалось выполнить pull",

            // PushCompleted · log/dialog · {0} = branch
            // EN: "Push of '{0}' completed."
            [TextId.PushCompleted] = "Отправка ветки '{0}' завершена.",

            // PushFailed · log/dialog
            // EN: "Push failed"
            [TextId.PushFailed] = "Не удалось выполнить push",

            // RemoteConfigured · log/dialog · {0} = remote name (origin), {1} = URL
            // EN: "Remote '{0}' → {1}"
            [TextId.RemoteConfigured] = "Remote '{0}' → {1}",

            // CouldNotConfigureRemote · log/dialog · {0} = name
            // EN: "Could not configure remote '{0}'"
            [TextId.CouldNotConfigureRemote] = "Не удалось настроить remote '{0}'",

            // CouldNotInitRepo · log/dialog
            // EN: "Could not initialize the repository"
            [TextId.CouldNotInitRepo] = "Не удалось инициализировать репозиторий",

            // RepoInitialized · log/dialog · {0} = project folder, {1} = branch name
            // EN: "Repository initialized in '{0}' (branch '{1}')."
            [TextId.RepoInitialized] = "Репозиторий инициализирован в '{0}' (ветка '{1}').",

            // RepoNameRequired · log/dialog
            // EN: "The repository name is required."
            [TextId.RepoNameRequired] = "Необходимо указать имя репозитория.",

            // RepoNameInvalidChars · log/dialog
            // EN: "The name can only contain letters, numbers, '.', '-' and '_' (max. 100)."
            [TextId.RepoNameInvalidChars] = "Имя может содержать только буквы, цифры, '.', '-' и '_' (max. 100).",

            // TokenRejected · log/dialog
            // EN: "GitHub rejected the token (invalid or expired)."
            [TextId.TokenRejected] = "GitHub отклонил токен (недействителен или срок его действия истёк).",

            // GitHubDenied · log/dialog
            // EN: "GitHub denied the request. The token needs the 'repo' scope and you need admin rights on the repository."
            [TextId.GitHubDenied] = "GitHub отклонил запрос. Токену требуется область доступа 'repo', а вам нужны права администратора в репозитории.",

            // GitHubNotFound · log/dialog
            // EN: "Not found on GitHub (or the token cannot see it)."
            [TextId.GitHubNotFound] = "Не найдено на GitHub (или токен не имеет к этому доступа).",

            // GitHubStatusCode · log/dialog · {0} = HTTP status code
            // EN: "GitHub responded with status code {0}."
            [TextId.GitHubStatusCode] = "GitHub ответил с кодом состояния {0}.",

            // NoGitHubToken · log/dialog
            // EN: "No GitHub token is configured."
            [TextId.NoGitHubToken] = "Токен GitHub не настроен.",

            // ConnectedAs · log/dialog · {0} = GitHub username
            // EN: "Connected to GitHub as {0}."
            [TextId.ConnectedAs] = "Подключено к GitHub как {0}.",

            // RepoCreatedOnGitHub · log/dialog · {0} = repository (owner/name)
            // EN: "Repository '{0}' created on GitHub."
            [TextId.RepoCreatedOnGitHub] = "Репозиторий '{0}' создан на GitHub.",

            // RepoNotFoundOrNoAccess · log/dialog · {0} = repository (owner/name)
            // EN: "Repository '{0}' was not found, or your token cannot access it."
            [TextId.RepoNotFoundOrNoAccess] = "Репозиторий '{0}' не найден, или ваш токен не имеет к нему доступа.",

            // RepoNowPrivate · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' is now private."
            [TextId.RepoNowPrivate] = "'{0}' теперь приватный.",

            // RepoNowPublic · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' is now public."
            [TextId.RepoNowPublic] = "'{0}' теперь публичный.",

            // InvalidGitHubUsername · log/dialog · {0} = GitHub username
            // EN: "'{0}' is not a valid GitHub username."
            [TextId.InvalidGitHubUsername] = "'{0}' — недопустимое имя пользователя GitHub.",

            // OwnerAlreadyHasAccess · log/dialog
            // EN: "The owner already has full access to the repository."
            [TextId.OwnerAlreadyHasAccess] = "Владелец уже имеет полный доступ к репозиторию.",

            // InvitationSent · log/dialog · {0} = GitHub username
            // EN: "Invitation sent to @{0}. They must accept it (GitHub notifications or email) before they can push."
            [TextId.InvitationSent] = "Приглашение отправлено @{0}. Пользователь должен принять его (в уведомлениях GitHub или по почте), прежде чем сможет выполнять push.",

            // AlreadyCollaborator · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} already has access to '{1}'."
            [TextId.AlreadyCollaborator] = "У @{0} уже есть доступ к '{1}'.",

            // GitHubUserNotFound · log/dialog · {0} = GitHub username
            // EN: "GitHub user '@{0}' does not exist."
            [TextId.GitHubUserNotFound] = "Пользователь GitHub '@{0}' не существует.",

            // CollaboratorRemoved · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} no longer has access to '{1}'."
            [TextId.CollaboratorRemoved] = "У @{0} больше нет доступа к '{1}'.",

            // InvitationCancelled · log/dialog · {0} = GitHub username
            // EN: "Invitation for @{0} cancelled."
            [TextId.InvitationCancelled] = "Приглашение для @{0} отменено.",

            // InvitationGone · log/dialog
            // EN: "That invitation no longer exists (it may have been accepted)."
            [TextId.InvitationGone] = "Это приглашение больше не существует (возможно, оно уже было принято).",

            // GitNotInstalled · log/dialog
            // EN: "Git is not installed or not in the PATH."
            [TextId.GitNotInstalled] = "Git не установлен или отсутствует в PATH.",

            // RepoAlreadyHasRemote · log/dialog · {0} = remote name (origin), {1} = remote URL
            // EN: "The repository already has a '{0}' remote: {1}"
            [TextId.RepoAlreadyHasRemote] = "В репозитории уже есть remote '{0}': {1}",

            // InitializingLocalRepo · log/dialog
            // EN: "Initializing local repository..."
            [TextId.InitializingLocalRepo] = "Инициализация локального репозитория...",

            // CreatingInitialCommit · log/dialog
            // EN: "Creating initial commit (may take a while on big projects)..."
            [TextId.CreatingInitialCommit] = "Создание начального коммита (в больших проектах может занять время)...",

            // CreatingRepoOn · log/dialog · {0} = service name (GitHub)
            // EN: "Creating repository on {0}..."
            [TextId.CreatingRepoOn] = "Создание репозитория на {0}...",

            // ConfiguringRemote · log/dialog
            // EN: "Configuring remote..."
            [TextId.ConfiguringRemote] = "Настройка remote...",

            // UploadingProject · log/dialog
            // EN: "Uploading the project (initial push)..."
            [TextId.UploadingProject] = "Загрузка проекта (первый push)...",

            // RepoCreatedPushFailed · log/dialog · {0} = repository URL, {1} = git message
            // EN: "The repository was created ({0}) but the push failed:\n{1}"
            [TextId.RepoCreatedPushFailed] = "Репозиторий был создан ({0}), но push не удался:\n{1}",

            // ProjectPublishedAt · log/dialog · {0} = repository URL
            // EN: "Project published at {0}"
            [TextId.ProjectPublishedAt] = "Проект опубликован по адресу {0}",

            // CommitMarkedWithErrors · log/dialog
            // EN: "The project had compile errors: this commit is marked and cannot be pushed to main/master."
            [TextId.CommitMarkedWithErrors] = "В проекте были ошибки компиляции: этот коммит помечен, и его нельзя отправить в main/master.",

            // PushBlockedCompileErrors · log/dialog · {0} = branch
            // EN: "The project has compile errors: you cannot push to '{0}'. Fix them, or create another branch and push there."
            [TextId.PushBlockedCompileErrors] = "В проекте есть ошибки компиляции: нельзя выполнить push в '{0}'. Исправьте их или создайте другую ветку и отправьте изменения туда.",

            // PushBlockedLastCommit · log/dialog · {0} = branch
            // EN: "The last commit was made with compile errors: you cannot push to '{0}'. Make a new commit with the errors fixed, or push it to another branch."
            [TextId.PushBlockedLastCommit] = "Последний коммит был сделан с ошибками компиляции: нельзя выполнить push в '{0}'. Сделайте новый коммит с исправленными ошибками или отправьте его в другую ветку.",

            // RefreshingStatus · log/dialog
            // EN: "Refreshing status..."
            [TextId.RefreshingStatus] = "Обновление статуса...",

            // AnalyzingProject · log/dialog, window
            // EN: "Analyzing the project..."
            [TextId.AnalyzingProject] = "Анализ проекта...",

            // VerifyingToken · log/dialog
            // EN: "Verifying token..."
            [TextId.VerifyingToken] = "Проверка токена...",

            // Fetching · log/dialog
            // EN: "Fetching..."
            [TextId.Fetching] = "Выполняется fetch...",

            // BranchNoUpstream · log/dialog · {0} = branch name
            // EN: "Branch '{0}' does not track any remote branch. Push it first."
            [TextId.BranchNoUpstream] = "Ветка '{0}' не отслеживает ни одну удалённую ветку. Сначала выполните push.",

            // Pulling · log/dialog
            // EN: "Pulling..."
            [TextId.Pulling] = "Выполняется pull...",

            // NoCommitsToPush · log/dialog
            // EN: "There are no commits to push yet."
            [TextId.NoCommitsToPush] = "Пока нет коммитов для push.",

            // DetachedHeadPush · log/dialog
            // EN: "You are in detached HEAD. Switch to a branch before pushing."
            [TextId.DetachedHeadPush] = "Вы находитесь в состоянии detached HEAD. Переключитесь на ветку перед push.",

            // UncommittedNotPushed · log/dialog · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "{0} uncommitted {0|file|files} will not be included in the push."
            [TextId.UncommittedNotPushed] = "Незафиксированные файлы ({0}) не будут включены в push.",

            // Pushing · log/dialog
            // EN: "Pushing..."
            [TextId.Pushing] = "Выполняется push...",

            // CreatingCommit · log/dialog
            // EN: "Creating commit..."
            [TextId.CreatingCommit] = "Создание коммита...",

            // UncommittedChangesTitle · log/dialog
            // EN: "Uncommitted changes"
            [TextId.UncommittedChangesTitle] = "Незафиксированные изменения",

            // UncommittedChangesMessage · log/dialog · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "You have {0} modified {0|file|files}. Git may refuse to switch branches or carry the changes over to the new branch.\n\nContinue?"
            [TextId.UncommittedChangesMessage] = "Изменённых файлов: {0}. Git может отказаться переключать ветки или переносить изменения в новую ветку.\n\nПродолжить?",

            // BranchSwitchCancelled · log/dialog
            // EN: "Branch switch cancelled."
            [TextId.BranchSwitchCancelled] = "Переключение ветки отменено.",

            // SwitchingTo · log/dialog · {0} = branch name
            // EN: "Switching to '{0}'..."
            [TextId.SwitchingTo] = "Переключение на '{0}'...",

            // BranchNameAdjusted · log/dialog · {0} = branch name
            // EN: "Branch name adjusted to '{0}'."
            [TextId.BranchNameAdjusted] = "Имя ветки изменено на '{0}'.",

            // CreatingBranch · log/dialog
            // EN: "Creating branch..."
            [TextId.CreatingBranch] = "Создание ветки...",

            // CannotDeleteCurrentBranch · log/dialog
            // EN: "You cannot delete the branch you are on. Switch to another one first."
            [TextId.CannotDeleteCurrentBranch] = "Нельзя удалить ветку, на которой вы находитесь. Сначала переключитесь на другую.",

            // ProtectedBranchNotDeletable · log/dialog · {0} = branch name
            // EN: "'{0}' is a protected branch and cannot be deleted from here."
            [TextId.ProtectedBranchNotDeletable] = "'{0}' — защищённая ветка, её нельзя удалить отсюда.",

            // DeleteRemoteBranchTitle · log/dialog
            // EN: "Delete remote branch"
            [TextId.DeleteRemoteBranchTitle] = "Удалить удалённую ветку",

            // DeleteRemoteBranchMessage · log/dialog · {0} = branch name, {1} = service name (GitHub)
            // EN: "Branch '{0}' will be deleted from {1} for the whole team.\n\nContinue?"
            [TextId.DeleteRemoteBranchMessage] = "Ветка '{0}' будет удалена из {1} для всей команды.\n\nПродолжить?",

            // DeletingRemoteBranch · log/dialog
            // EN: "Deleting remote branch..."
            [TextId.DeletingRemoteBranch] = "Удаление удалённой ветки...",

            // DeleteBranchTitle · log/dialog, window
            // EN: "Delete branch"
            [TextId.DeleteBranchTitle] = "Удалить ветку",

            // DeleteBranchAlsoRemote · log/dialog · {0} = branch name, {1} = service name (GitHub), {2} = remote branch (origin/…)
            // EN: "Branch '{0}' also exists on {1} ({2}).\n\nWhat do you want to delete?"
            [TextId.DeleteBranchAlsoRemote] = "Ветка '{0}' также существует на {1} ({2}).\n\nЧто вы хотите удалить?",

            // LocalAndRemote · log/dialog · {0} = service name (GitHub)
            // EN: "Local and {0}"
            [TextId.LocalAndRemote] = "Локальную и на {0}",

            // LocalOnly · log/dialog
            // EN: "Local only"
            [TextId.LocalOnly] = "Только локальную",

            // DeleteLocalBranchMessage · log/dialog · {0} = branch name
            // EN: "Local branch '{0}' will be deleted.\n\nContinue?"
            [TextId.DeleteLocalBranchMessage] = "Локальная ветка '{0}' будет удалена.\n\nПродолжить?",

            // DeletingBranch · log/dialog · {0} = branch name
            // EN: "Deleting '{0}'..."
            [TextId.DeletingBranch] = "Удаление '{0}'...",

            // UnmergedBranchTitle · log/dialog
            // EN: "Branch with unmerged commits"
            [TextId.UnmergedBranchTitle] = "Ветка с неслитыми коммитами",

            // UnmergedBranchMessage · log/dialog · {0} = branch name
            // EN: "'{0}' has commits that are not in your current branch. If you delete it, those commits will be lost.\n\nDelete anyway?"
            [TextId.UnmergedBranchMessage] = "В '{0}' есть коммиты, которых нет в вашей текущей ветке. Если удалить её, эти коммиты будут потеряны.\n\nВсё равно удалить?",

            // UnmergedBranchMessageRemote · log/dialog · {0} = branch name, {1} = remote branch (origin/…)
            // EN: "'{0}' has commits that are not in your current branch or in {1}. If you delete it, those commits will be lost.\n\nDelete anyway?"
            [TextId.UnmergedBranchMessageRemote] = "В '{0}' есть коммиты, которых нет ни в вашей текущей ветке, ни в {1}. Если удалить её, эти коммиты будут потеряны.\n\nВсё равно удалить?",

            // DeletionCancelled · log/dialog
            // EN: "Deletion cancelled."
            [TextId.DeletionCancelled] = "Удаление отменено.",

            // RemoteDeleteFailedAfterLocal · log/dialog · {0} = message (already translated), {1} = git error
            // EN: "{0}\nBut it could not be deleted on the remote:\n{1}"
            [TextId.RemoteDeleteFailedAfterLocal] = "{0}\nНо удалить ветку в remote не удалось:\n{1}",

            // InitializingRepository · log/dialog
            // EN: "Initializing repository..."
            [TextId.InitializingRepository] = "Инициализация репозитория...",

            // RepoNameAdjusted · log/dialog · {0} = repository name
            // EN: "Repository name adjusted to '{0}'."
            [TextId.RepoNameAdjusted] = "Имя репозитория изменено на '{0}'.",

            // SetUpToken · log/dialog · {0} = service name (GitHub)
            // EN: "Set up a {0} token in the Account section."
            [TextId.SetUpToken] = "Настройте токен {0} в разделе «Аккаунт».",

            // PublishProjectTitle · log/dialog
            // EN: "Publish project"
            [TextId.PublishProjectTitle] = "Опубликовать проект",

            // PublishPrivateMessage · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "A private repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?"
            [TextId.PublishPrivateMessage] = "На {1} будет создан приватный репозиторий '{0}', и проект будет загружен.\n\nПродолжить?",

            // PublishPublicMessage · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "A PUBLIC repository '{0}' will be created on {1} and the project will be uploaded.\n\nContinue?"
            [TextId.PublishPublicMessage] = "На {1} будет создан ПУБЛИЧНЫЙ репозиторий '{0}', и проект будет загружен.\n\nПродолжить?",

            // PublishingCancelled · log/dialog
            // EN: "Publishing cancelled."
            [TextId.PublishingCancelled] = "Публикация отменена.",

            // PublishingTo · log/dialog · {0} = repository name, {1} = service name (GitHub)
            // EN: "Publishing '{0}' to {1}..."
            [TextId.PublishingTo] = "Публикация '{0}' на {1}...",

            // Publishing · log/dialog
            // EN: "Publishing..."
            [TextId.Publishing] = "Публикация...",

            // TokenEmpty · log/dialog
            // EN: "The token is empty."
            [TextId.TokenEmpty] = "Токен пуст.",

            // TokenRemoved · log/dialog
            // EN: "Token removed."
            [TextId.TokenRemoved] = "Токен удалён.",

            // LoadingRepoSettings · log/dialog · {0} = service name (GitHub)
            // EN: "Loading {0} repository settings..."
            [TextId.LoadingRepoSettings] = "Загрузка настроек репозитория {0}...",

            // MakePrivateTitle · log/dialog
            // EN: "Make repository private"
            [TextId.MakePrivateTitle] = "Сделать репозиторий приватным",

            // MakePrivateMessage · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' will become PRIVATE: only you and its collaborators will be able to see it.\n\nAnyone else who relies on it (links, clones, package installs) will lose access.\n\nContinue?"
            [TextId.MakePrivateMessage] = "'{0}' станет ПРИВАТНЫМ: его смогут видеть только вы и его соавторы.\n\nВсе остальные, кто на него полагается (ссылки, клоны, установка пакетов), потеряют доступ.\n\nПродолжить?",

            // MakePublicTitle · log/dialog
            // EN: "Make repository public"
            [TextId.MakePublicTitle] = "Сделать репозиторий публичным",

            // MakePublicMessage · log/dialog · {0} = repository (owner/name)
            // EN: "'{0}' will become PUBLIC: anyone on the internet will be able to see and clone its code and its WHOLE history, including old commits.\n\nMake sure no commit contains secrets (tokens, passwords, keys).\n\nContinue?"
            [TextId.MakePublicMessage] = "'{0}' станет ПУБЛИЧНЫМ: любой пользователь интернета сможет видеть и клонировать его код и ВСЮ его историю, включая старые коммиты.\n\nУбедитесь, что ни один коммит не содержит секретов (токены, пароли, ключи).\n\nПродолжить?",

            // VisibilityChangeCancelled · log/dialog
            // EN: "Visibility change cancelled."
            [TextId.VisibilityChangeCancelled] = "Изменение видимости отменено.",

            // ChangingVisibility · log/dialog
            // EN: "Changing visibility..."
            [TextId.ChangingVisibility] = "Изменение видимости...",

            // TypeUsernameToInvite · log/dialog
            // EN: "Type the GitHub username of the person you want to invite."
            [TextId.TypeUsernameToInvite] = "Введите имя пользователя GitHub того, кого хотите пригласить.",

            // Inviting · log/dialog · {0} = GitHub username
            // EN: "Inviting {0}..."
            [TextId.Inviting] = "Приглашение {0}...",

            // OwnerCannotBeRemoved · log/dialog
            // EN: "The owner of the repository cannot be removed."
            [TextId.OwnerCannotBeRemoved] = "Владельца репозитория нельзя удалить.",

            // RemoveCollaboratorTitle · log/dialog
            // EN: "Remove collaborator"
            [TextId.RemoveCollaboratorTitle] = "Удалить соавтора",

            // RemoveCollaboratorMessage · log/dialog · {0} = GitHub username, {1} = repository (owner/name)
            // EN: "@{0} will lose access to '{1}'.\n\nContinue?"
            [TextId.RemoveCollaboratorMessage] = "@{0} потеряет доступ к '{1}'.\n\nПродолжить?",

            // RemovingCollaborator · log/dialog · {0} = GitHub username
            // EN: "Removing @{0}..."
            [TextId.RemovingCollaborator] = "Удаление @{0}...",

            // CancelInvitationTitle · log/dialog
            // EN: "Cancel invitation"
            [TextId.CancelInvitationTitle] = "Отменить приглашение",

            // CancelInvitationMessage · log/dialog · {0} = GitHub username
            // EN: "Cancel the pending invitation for @{0}?"
            [TextId.CancelInvitationMessage] = "Отменить ожидающее приглашение для @{0}?",

            // CancellingInvitation · log/dialog · {0} = GitHub username
            // EN: "Cancelling invitation for @{0}..."
            [TextId.CancellingInvitation] = "Отмена приглашения для @{0}...",

            // RepoNotOnHostYet · log/dialog · {0} = service name (GitHub)
            // EN: "The repository is not on {0} yet. Publish it first."
            [TextId.RepoNotOnHostYet] = "Репозитория ещё нет на {0}. Сначала опубликуйте его.",

            // OriginNotOnHost · log/dialog · {0} = service name (GitHub)
            // EN: "The 'origin' remote is not a {0} repository."
            [TextId.OriginNotOnHost] = "Remote 'origin' не является репозиторием {0}.",

            // AddTokenToManage · log/dialog · {0} = service name (GitHub)
            // EN: "Add a {0} token in the Account section to manage the repository."
            [TextId.AddTokenToManage] = "Добавьте токен {0} в разделе «Аккаунт», чтобы управлять репозиторием.",

            // LoadRepoSettingsFirst · log/dialog · {0} = service name (GitHub)
            // EN: "Load the {0} repository settings first."
            [TextId.LoadRepoSettingsFirst] = "Сначала загрузите настройки репозитория {0}.",

            // NotAdmin · log/dialog · {0} = repository (owner/name)
            // EN: "You are not an admin of '{0}', so you cannot change its settings."
            [TextId.NotAdmin] = "Вы не администратор '{0}', поэтому не можете изменять его настройки.",

            // OperationInProgress · log/dialog
            // EN: "Another operation is in progress. Wait for it to finish or press Cancel."
            [TextId.OperationInProgress] = "Выполняется другая операция. Дождитесь её завершения или нажмите «Отмена».",

            // ScenesNotSaved · log/dialog
            // EN: "Operation cancelled: the open scenes were not saved."
            [TextId.ScenesNotSaved] = "Операция отменена: открытые сцены не были сохранены.",

            // OperationCancelled · log/dialog
            // EN: "Operation cancelled."
            [TextId.OperationCancelled] = "Операция отменена.",

            // UnexpectedError · log/dialog · {0} = error type, {1} = error detail
            // EN: "Unexpected error: {0}: {1}"
            [TextId.UnexpectedError] = "Непредвиденная ошибка: {0}: {1}",

            // PreviewRepoNameInvalid · log/dialog
            // EN: "Type a name: only letters, numbers, '.', '-' and '_'."
            [TextId.PreviewRepoNameInvalid] = "Введите имя: только буквы, цифры, '.', '-' и '_'.",

            // YourUsername · log/dialog
            // EN: "your-username"
            [TextId.YourUsername] = "your-username",

            // PreviewRepoAdjusted · log/dialog · {0} = repository name
            // EN: "It will be created as '{0}' (extra dashes and dots are removed)."
            [TextId.PreviewRepoAdjusted] = "Он будет создан как '{0}' (лишние дефисы и точки удаляются).",

            // PreviewWillAppearAs · log/dialog · {0} = service name (GitHub)
            // EN: "It will appear on {0} as:"
            [TextId.PreviewWillAppearAs] = "На {0} он будет отображаться как:",

            // PreviewBranchInvalid · log/dialog
            // EN: "That is not a valid branch name."
            [TextId.PreviewBranchInvalid] = "Недопустимое имя ветки.",

            // PreviewBranchAdjusted · log/dialog · {0} = branch name
            // EN: "It will be created as '{0}'."
            [TextId.PreviewBranchAdjusted] = "Она будет создана как '{0}'.",

            // PreviewBranchExists · log/dialog
            // EN: "A branch with this name already exists."
            [TextId.PreviewBranchExists] = "Ветка с таким именем уже существует.",

            // PreviewLocalBranch · log/dialog · {0} = service name (GitHub)
            // EN: "This is a local branch: it will appear on {0} once you publish the repository and push."
            [TextId.PreviewLocalBranch] = "Это локальная ветка: она появится на {0} после публикации репозитория и push.",

            // PreviewBranchHeading · log/dialog
            // EN: "The branch will be created as:"
            [TextId.PreviewBranchHeading] = "Ветка будет создана как:",

            // PreviewAfterFirstPush · log/dialog · {0} = service name (GitHub)
            // EN: "It will appear on {0} after its first push."
            [TextId.PreviewAfterFirstPush] = "Она появится на {0} после первого push.",

            // NoOriginRemote · log/dialog
            // EN: "The repository has no 'origin' remote. Publish it first."
            [TextId.NoOriginRemote] = "В репозитории нет remote 'origin'. Сначала опубликуйте его.",

            // LanguageChanged · log
            // EN: "Language: English"
            [TextId.LanguageChanged] = "Язык: русский",

            // Continue · window
            // EN: "Continue"
            [TextId.Continue] = "Продолжить",

            // Cancel · window
            // EN: "Cancel"
            [TextId.Cancel] = "Отмена",

            // Refresh · window
            // EN: "Refresh"
            [TextId.Refresh] = "Обновить",

            // GitNotFound · window
            // EN: "Git was not found. Install it and restart Unity, or set the executable path in Settings."
            [TextId.GitNotFound] = "Git не найден. Установите его и перезапустите Unity или укажите путь к исполняемому файлу в настройках.",

            // DownloadGit · window
            // EN: "Download Git"
            [TextId.DownloadGit] = "Скачать Git",

            // NotARepository · window
            // EN: "This project is not inside any Git repository."
            [TextId.NotARepository] = "Этот проект не находится ни в одном репозитории Git.",

            // CreateAndPublish · window
            // EN: "Create repository and publish"
            [TextId.CreateAndPublish] = "Создать репозиторий и опубликовать",

            // OnlyInitLocal · window
            // EN: "Only initialize a local repository (no GitHub)"
            [TextId.OnlyInitLocal] = "Только инициализировать локальный репозиторий (без GitHub)",

            // Repository · window
            // EN: "Repository"
            [TextId.Repository] = "Репозиторий",

            // CurrentBranch · window
            // EN: "Current branch"
            [TextId.CurrentBranch] = "Текущая ветка",

            // Remote · window
            // EN: "Remote"
            [TextId.Remote] = "Remote",

            // NoRemote · window
            // EN: "(no remote)"
            [TextId.NoRemote] = "(нет remote)",

            // LocalChanges · window
            // EN: "Local changes"
            [TextId.LocalChanges] = "Локальные изменения",

            // Sync · window
            // EN: "Sync"
            [TextId.Sync] = "Синхронизация",

            // AheadBehind · window · {0} = number of commits, {1} = number of commits
            // EN: "↑ {0} to push   ↓ {1} to pull"
            [TextId.AheadBehind] = "↑ {0} для push   ↓ {1} для pull",

            // NoUpstream · window
            // EN: "Branch has no upstream"
            [TextId.NoUpstream] = "У ветки нет upstream",

            // OpenInBrowser · window
            // EN: "Open in browser"
            [TextId.OpenInBrowser] = "Открыть в браузере",

            // NotLinkedToRemote · window
            // EN: "The local repository is not linked to any remote."
            [TextId.NotLinkedToRemote] = "Локальный репозиторий не связан ни с одним remote.",

            // PublishTo · window · {0} = service name (GitHub)
            // EN: "Publish to {0}"
            [TextId.PublishTo] = "Опубликовать на {0}",

            // NewRepositoryOn · window · {0} = service name (GitHub)
            // EN: "New repository on {0}"
            [TextId.NewRepositoryOn] = "Новый репозиторий на {0}",

            // Name · window
            // EN: "Name"
            [TextId.Name] = "Имя",

            // Description · window
            // EN: "Description"
            [TextId.Description] = "Описание",

            // Private · window
            // EN: "Private"
            [TextId.Private] = "Приватный",

            // Public · window
            // EN: "Public"
            [TextId.Public] = "Публичный",

            // AddTokenFirst · window
            // EN: "Add a token in the Account section first."
            [TextId.AddTokenFirst] = "Сначала добавьте токен в разделе «Аккаунт».",

            // PullStrategy · window
            // EN: "Pull strategy"
            [TextId.PullStrategy] = "Стратегия pull",

            // PullFastForwardOnly · window
            // EN: "Fast-forward only (safe)"
            [TextId.PullFastForwardOnly] = "Только fast-forward (безопасно)",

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
            [TextId.ProtectedBranchInfo] = "'{0}' — защищённая ветка: push с ошибками компиляции запрещён.",

            // ChangedFiles · window · {0} = number of files
            // EN: "Changed files ({0})"
            [TextId.ChangedFiles] = "Изменённые файлы ({0})",

            // NoChanges · window
            // EN: "No changes since the last commit."
            [TextId.NoChanges] = "Нет изменений с момента последнего коммита.",

            // HideMeta · window · {0} = number of files
            // EN: "Hide .meta files ({0})"
            [TextId.HideMeta] = "Скрыть файлы .meta ({0})",

            // AndMore · window · {0} = number of files
            // EN: "... and {0} more"
            [TextId.AndMore] = "... и ещё {0}",

            // ShowingXofY · window · {0} = number shown, {1} = total number of files
            // EN: "Showing {0} of {1}"
            [TextId.ShowingXofY] = "Показано {0} из {1}",

            // MetaHidden · window · {0} = number of files
            // EN: "({0} .meta hidden)"
            [TextId.MetaHidden] = "(скрыто .meta: {0})",

            // ScrollForMore · window
            // EN: "scroll to see the rest"
            [TextId.ScrollForMore] = "прокрутите, чтобы увидеть остальное",

            // CommitWithCompileErrors · window
            // EN: "The project has compile errors. You can commit, but the commit will be marked and cannot be pushed to main/master (other branches are fine)."
            [TextId.CommitWithCompileErrors] = "В проекте есть ошибки компиляции. Вы можете сделать коммит, но он будет помечен, и его нельзя будет отправить в main/master (в другие ветки можно).",

            // CommitTitlePlaceholder · window
            // EN: "Title (short summary of the change)"
            [TextId.CommitTitlePlaceholder] = "Заголовок (краткое описание изменения)",

            // CommitDescriptionPlaceholder · window
            // EN: "Description (optional): what you changed and why"
            [TextId.CommitDescriptionPlaceholder] = "Описание (необязательно): что вы изменили и почему",

            // CommitNChanges · window · {0} = number of files · PLURAL: write 3 forms {0|1 файл|2 файла|5 файлов}
            // EN: "Commit {0} {0|change|changes}"
            [TextId.CommitNChanges] = "Закоммитить {0} {0|изменение|изменения|изменений}",

            // Branches · window
            // EN: "Branches"
            [TextId.Branches] = "Ветки",

            // NoBranchesYet · window
            // EN: "No branches yet (make the first commit)."
            [TextId.NoBranchesYet] = "Веток пока нет (сделайте первый коммит).",

            // NewBranch · window
            // EN: "New branch"
            [TextId.NewBranch] = "Новая ветка",

            // Create · window
            // EN: "Create"
            [TextId.Create] = "Создать",

            // NoDeletableBranches · window
            // EN: "(no branches can be deleted)"
            [TextId.NoDeletableBranches] = "(нет веток, которые можно удалить)",

            // Delete · window
            // EN: "Delete"
            [TextId.Delete] = "Удалить",

            // ProtectedBranchesNote · window
            // EN: "main and master are protected: they cannot be deleted from here."
            [TextId.ProtectedBranchesNote] = "main и master защищены: их нельзя удалить отсюда.",

            // Account · window · {0} = service name (GitHub)
            // EN: "{0} account"
            [TextId.Account] = "Аккаунт {0}",

            // ConnectedAsLabel · window
            // EN: "Connected as"
            [TextId.ConnectedAsLabel] = "Подключено как",

            // TokenNotVerified · window
            // EN: "A token is saved but it could not be verified."
            [TextId.TokenNotVerified] = "Токен сохранён, но проверить его не удалось.",

            // PersonalToken · window
            // EN: "Personal token"
            [TextId.PersonalToken] = "Персональный токен",

            // SaveToken · window
            // EN: "Save token"
            [TextId.SaveToken] = "Сохранить токен",

            // RemoveToken · window
            // EN: "Remove token"
            [TextId.RemoveToken] = "Удалить токен",

            // CreateToken · window
            // EN: "Create a token ('repo' scope) →"
            [TextId.CreateToken] = "Создать токен (область 'repo') →",

            // TokenStorageNote · window
            // EN: "The token is stored in this machine's EditorPrefs (unencrypted), never inside the project. It is used to create repositories and to authenticate pull/push over HTTPS."
            [TextId.TokenStorageNote] = "Токен хранится в EditorPrefs этого компьютера (в незашифрованном виде) и никогда внутри проекта. Он используется для создания репозиториев и аутентификации pull/push по HTTPS.",

            // Settings · window
            // EN: "Settings"
            [TextId.Settings] = "Настройки",

            // GitExecutable · window
            // EN: "Git executable"
            [TextId.GitExecutable] = "Исполняемый файл Git",

            // GitExecutableHelp · window
            // EN: "Usually 'git'. On macOS, if Unity does not inherit your PATH, use e.g. /opt/homebrew/bin/git."
            [TextId.GitExecutableHelp] = "Обычно 'git'. В macOS, если Unity не наследует ваш PATH, укажите, например, /opt/homebrew/bin/git.",

            // Apply · window
            // EN: "Apply"
            [TextId.Apply] = "Применить",

            // HostRepository · window · {0} = service name (GitHub)
            // EN: "{0} repository"
            [TextId.HostRepository] = "Репозиторий {0}",

            // LoadRepoSettings · window
            // EN: "Load repository settings"
            [TextId.LoadRepoSettings] = "Загрузить настройки репозитория",

            // ReadOnlySettings · window
            // EN: "You are not an admin of this repository, so its settings are read-only."
            [TextId.ReadOnlySettings] = "Вы не администратор этого репозитория, поэтому его настройки доступны только для чтения.",

            // Visibility · window
            // EN: "Visibility"
            [TextId.Visibility] = "Видимость",

            // RefreshRepoSettings · window
            // EN: "Refresh repository settings"
            [TextId.RefreshRepoSettings] = "Обновить настройки репозитория",

            // Collaborators · window · {0} = number
            // EN: "Collaborators ({0})"
            [TextId.Collaborators] = "Соавторы ({0})",

            // Owner · window
            // EN: "owner"
            [TextId.Owner] = "владелец",

            // Remove · window
            // EN: "Remove"
            [TextId.Remove] = "Удалить",

            // PendingInvitations · window · {0} = number
            // EN: "Pending invitations ({0})"
            [TextId.PendingInvitations] = "Ожидающие приглашения ({0})",

            // Pending · window
            // EN: "pending"
            [TextId.Pending] = "ожидает",

            // InviteUser · window
            // EN: "Invite user"
            [TextId.InviteUser] = "Пригласить пользователя",

            // Invite · window
            // EN: "Invite"
            [TextId.Invite] = "Пригласить",

            // InviteHelpOrg · window
            // EN: "Type their GitHub username. They must accept the invitation before they get access."
            [TextId.InviteHelpOrg] = "Введите имя пользователя GitHub. Пользователь должен принять приглашение, чтобы получить доступ.",

            // InviteHelpPersonal · window
            // EN: "Type their GitHub username. On personal repositories every collaborator gets write access, and they must accept the invitation first."
            [TextId.InviteHelpPersonal] = "Введите имя пользователя GitHub. В личных репозиториях каждый соавтор получает доступ на запись, и сначала он должен принять приглашение.",

            // Log · window
            // EN: "Log"
            [TextId.Log] = "Журнал",

            // Clear · window
            // EN: "Clear"
            [TextId.Clear] = "Очистить",

            // RemoteBranchPrefix · window
            // EN: "Remote"
            [TextId.RemoteBranchPrefix] = "Remote",

            // LocalBranchPrefix · window
            // EN: "Local"
            [TextId.LocalBranchPrefix] = "Локальная",

            // AlsoOnRemote · window
            // EN: "(also on remote)"
            [TextId.AlsoOnRemote] = "(есть и в remote)",

            // KindAdded · window
            // EN: "Added"
            [TextId.KindAdded] = "Добавлен",

            // KindDeleted · window
            // EN: "Deleted"
            [TextId.KindDeleted] = "Удалён",

            // KindRenamed · window
            // EN: "Renamed"
            [TextId.KindRenamed] = "Переименован",

            // KindUntracked · window
            // EN: "Untracked (new)"
            [TextId.KindUntracked] = "Неотслеживаемый (новый)",

            // KindConflicted · window
            // EN: "Conflicted"
            [TextId.KindConflicted] = "Конфликт",

            // KindModified · window
            // EN: "Modified"
            [TextId.KindModified] = "Изменён",

            // LanguageTooltip · window (tooltip of the language dropdown)
            // EN: "Language"
            [TextId.LanguageTooltip] = "Язык",
        };
    }
}
