using System.Collections.Generic;

namespace QuickGit.Localization
{
    public sealed class RussianPack : ILanguagePack
    {
        public Language Language => Language.Russian;
        public string NativeName => "Русский";

        public int PluralFormCount => 3;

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
            [TextId.CouldNotRun] = "Не удалось запустить '{0}': {1}",

            [TextId.CommitTitleEmpty] = "Заголовок коммита не может быть пустым.",

            [TextId.DetachedHeadAt] = "(Отсоединённый HEAD на коммите {0})",

            [TextId.SwitchedToBranch] = "Переключено на ветку '{0}'.",

            [TextId.CouldNotSwitchBranch] = "Не удалось переключиться на ветку '{0}'",

            [TextId.EnterValidBranchName] = "Введите корректное имя ветки.",

            [TextId.InvalidGitBranchName] = "'{0}' недопустимое имя ветки Git.",

            [TextId.BranchCreated] = "Ветка '{0}' создана и выполнено переключение на неё.",

            [TextId.CouldNotCreateBranch] = "Не удалось создать ветку '{0}'",

            [TextId.OnlyOtherLocalBranchesDeletable] = "Можно удалять только локальные ветки, отличные от текущей.",

            [TextId.LocalBranchDeleted] = "Локальная ветка '{0}' удалена.",

            [TextId.CouldNotDeleteBranch] = "Не удалось удалить ветку '{0}'",

            [TextId.BranchNotOnRemote] = "Ветка '{0}' отсутствует в удалённом репозитории.",

            [TextId.RemoteBranchDeleted] = "Ветка '{0}' удалена из удалённого репозитория {1}.",

            [TextId.CouldNotDeleteRemoteBranch] = "Не удалось удалить ветку '{0}' из удалённого репозитория",

            [TextId.CouldNotStage] = "Не удалось добавить изменения в индекс",

            [TextId.NoChangesToCommit] = "Нет изменений для коммита.",

            [TextId.CommitCreated] = "Коммит создан: \"{0}\"",

            [TextId.GitIdentityMissing] = "Git не знает, кто вы. Выполните эту команду один раз в терминале:\ngit config --global user.name \"Your Name\"\ngit config --global user.email \"you@example.com\"",

            [TextId.CouldNotCreateCommit] = "Не удалось создать коммит",

            [TextId.FetchCompleted] = "Получение данных завершено.",

            [TextId.FetchFailed] = "Не удалось получить данные",

            [TextId.PullCompleted] = "Слияние изменений завершено.",

            [TextId.PullCompletedWithOutput] = "Слияние изменений завершено:\n{0}",

            [TextId.PullFailed] = "Не удалось выполнить pull",

            [TextId.PushCompleted] = "Отправка ветки '{0}' завершена.",

            [TextId.PushFailed] = "Не удалось выполнить push",

            [TextId.RemoteConfigured] = "Remote '{0}' → {1}",

            [TextId.CouldNotConfigureRemote] = "Не удалось настроить remote '{0}'",

            [TextId.CouldNotInitRepo] = "Не удалось инициализировать репозиторий",

            [TextId.RepoInitialized] = "Репозиторий инициализирован в '{0}' (ветка '{1}').",

            [TextId.RepoNameRequired] = "Необходимо указать имя репозитория.",

            [TextId.RepoNameInvalidChars] = "Имя может содержать только буквы, цифры, '.', '-' и '_' (max. 100).",

            [TextId.TokenRejected] = "GitHub отклонил токен (недействителен или срок его действия истёк).",

            [TextId.GitHubDenied] = "GitHub отклонил запрос. Токену требуется область доступа 'repo', а вам нужны права администратора в репозитории.",

            [TextId.GitHubNotFound] = "Не найдено на GitHub (или токен не имеет к этому доступа).",

            [TextId.GitHubStatusCode] = "GitHub ответил с кодом состояния {0}.",

            [TextId.NoGitHubToken] = "Токен GitHub не настроен.",

            [TextId.ConnectedAs] = "Подключено к GitHub как {0}.",

            [TextId.RepoCreatedOnGitHub] = "Репозиторий '{0}' создан на GitHub.",

            [TextId.RepoNotFoundOrNoAccess] = "Репозиторий '{0}' не найден, или ваш токен не имеет к нему доступа.",

            [TextId.RepoNowPrivate] = "'{0}' теперь приватный.",

            [TextId.RepoNowPublic] = "'{0}' теперь публичный.",

            [TextId.InvalidGitHubUsername] = "'{0}' — недопустимое имя пользователя GitHub.",

            [TextId.OwnerAlreadyHasAccess] = "Владелец уже имеет полный доступ к репозиторию.",

            [TextId.InvitationSent] = "Приглашение отправлено @{0}. Пользователь должен принять его (в уведомлениях GitHub или по почте), прежде чем сможет выполнять push.",

            [TextId.AlreadyCollaborator] = "У @{0} уже есть доступ к '{1}'.",

            [TextId.GitHubUserNotFound] = "Пользователь GitHub '@{0}' не существует.",

            [TextId.CollaboratorRemoved] = "У @{0} больше нет доступа к '{1}'.",

            [TextId.InvitationCancelled] = "Приглашение для @{0} отменено.",

            [TextId.InvitationGone] = "Это приглашение больше не существует (возможно, оно уже было принято).",

            [TextId.GitNotInstalled] = "Git не установлен или отсутствует в PATH.",

            [TextId.RepoAlreadyHasRemote] = "В репозитории уже есть remote '{0}': {1}",

            [TextId.InitializingLocalRepo] = "Инициализация локального репозитория...",

            [TextId.CreatingInitialCommit] = "Создание начального коммита (в больших проектах может занять время)...",

            [TextId.CreatingRepoOn] = "Создание репозитория на {0}...",

            [TextId.ConfiguringRemote] = "Настройка remote...",

            [TextId.UploadingProject] = "Загрузка проекта (первый push)...",

            [TextId.RepoCreatedPushFailed] = "Репозиторий был создан ({0}), но push не удался:\n{1}",

            [TextId.ProjectPublishedAt] = "Проект опубликован по адресу {0}",

            [TextId.CommitMarkedWithErrors] = "В проекте были ошибки компиляции: этот коммит помечен, и его нельзя отправить в main/master.",

            [TextId.PushBlockedCompileErrors] = "В проекте есть ошибки компиляции: нельзя выполнить push в '{0}'. Исправьте их или создайте другую ветку и отправьте изменения туда.",

            [TextId.PushBlockedLastCommit] = "Последний коммит был сделан с ошибками компиляции: нельзя выполнить push в '{0}'. Сделайте новый коммит с исправленными ошибками или отправьте его в другую ветку.",

            [TextId.RefreshingStatus] = "Обновление статуса...",

            [TextId.AnalyzingProject] = "Анализ проекта...",

            [TextId.VerifyingToken] = "Проверка токена...",

            [TextId.Fetching] = "Выполняется fetch...",

            [TextId.BranchNoUpstream] = "Ветка '{0}' не отслеживает ни одну удалённую ветку. Сначала выполните push.",

            [TextId.Pulling] = "Выполняется pull...",

            [TextId.NoCommitsToPush] = "Пока нет коммитов для push.",

            [TextId.DetachedHeadPush] = "Вы находитесь в состоянии detached HEAD. Переключитесь на ветку перед push.",

            [TextId.UncommittedNotPushed] = "Незафиксированные файлы ({0}) не будут включены в push.",

            [TextId.Pushing] = "Выполняется push...",

            [TextId.CreatingCommit] = "Создание коммита...",

            [TextId.UncommittedChangesTitle] = "Незафиксированные изменения",

            [TextId.UncommittedChangesMessage] = "Изменённых файлов: {0}. Git может отказаться переключать ветки или переносить изменения в новую ветку.\n\nПродолжить?",

            [TextId.BranchSwitchCancelled] = "Переключение ветки отменено.",

            [TextId.SwitchingTo] = "Переключение на '{0}'...",

            [TextId.BranchNameAdjusted] = "Имя ветки изменено на '{0}'.",

            [TextId.CreatingBranch] = "Создание ветки...",

            [TextId.CannotDeleteCurrentBranch] = "Нельзя удалить ветку, на которой вы находитесь. Сначала переключитесь на другую.",

            [TextId.ProtectedBranchNotDeletable] = "'{0}' — защищённая ветка, её нельзя удалить отсюда.",

            [TextId.DeleteRemoteBranchTitle] = "Удалить удалённую ветку",

            [TextId.DeleteRemoteBranchMessage] = "Ветка '{0}' будет удалена из {1} для всей команды.\n\nПродолжить?",

            [TextId.DeletingRemoteBranch] = "Удаление удалённой ветки...",

            [TextId.DeleteBranchTitle] = "Удалить ветку",

            [TextId.DeleteBranchAlsoRemote] = "Ветка '{0}' также существует на {1} ({2}).\n\nЧто вы хотите удалить?",

            [TextId.LocalAndRemote] = "Локальную и на {0}",

            [TextId.LocalOnly] = "Только локальную",

            [TextId.DeleteLocalBranchMessage] = "Локальная ветка '{0}' будет удалена.\n\nПродолжить?",

            [TextId.DeletingBranch] = "Удаление '{0}'...",

            [TextId.UnmergedBranchTitle] = "Ветка с неслитыми коммитами",

            [TextId.UnmergedBranchMessage] = "В '{0}' есть коммиты, которых нет в вашей текущей ветке. Если удалить её, эти коммиты будут потеряны.\n\nВсё равно удалить?",

            [TextId.UnmergedBranchMessageRemote] = "В '{0}' есть коммиты, которых нет ни в вашей текущей ветке, ни в {1}. Если удалить её, эти коммиты будут потеряны.\n\nВсё равно удалить?",

            [TextId.DeletionCancelled] = "Удаление отменено.",

            [TextId.RemoteDeleteFailedAfterLocal] = "{0}\nНо удалить ветку в remote не удалось:\n{1}",

            [TextId.InitializingRepository] = "Инициализация репозитория...",

            [TextId.RepoNameAdjusted] = "Имя репозитория изменено на '{0}'.",

            [TextId.SetUpToken] = "Настройте токен {0} в разделе «Аккаунт».",

            [TextId.PublishProjectTitle] = "Опубликовать проект",

            [TextId.PublishPrivateMessage] = "На {1} будет создан приватный репозиторий '{0}', и проект будет загружен.\n\nПродолжить?",

            [TextId.PublishPublicMessage] = "На {1} будет создан ПУБЛИЧНЫЙ репозиторий '{0}', и проект будет загружен.\n\nПродолжить?",

            [TextId.PublishingCancelled] = "Публикация отменена.",

            [TextId.PublishingTo] = "Публикация '{0}' на {1}...",

            [TextId.Publishing] = "Публикация...",

            [TextId.TokenEmpty] = "Токен пуст.",

            [TextId.TokenRemoved] = "Токен удалён.",

            [TextId.LoadingRepoSettings] = "Загрузка настроек репозитория {0}...",

            [TextId.MakePrivateTitle] = "Сделать репозиторий приватным",

            [TextId.MakePrivateMessage] = "'{0}' станет ПРИВАТНЫМ: его смогут видеть только вы и его соавторы.\n\nВсе остальные, кто на него полагается (ссылки, клоны, установка пакетов), потеряют доступ.\n\nПродолжить?",

            [TextId.MakePublicTitle] = "Сделать репозиторий публичным",

            [TextId.MakePublicMessage] = "'{0}' станет ПУБЛИЧНЫМ: любой пользователь интернета сможет видеть и клонировать его код и ВСЮ его историю, включая старые коммиты.\n\nУбедитесь, что ни один коммит не содержит секретов (токены, пароли, ключи).\n\nПродолжить?",

            [TextId.VisibilityChangeCancelled] = "Изменение видимости отменено.",

            [TextId.ChangingVisibility] = "Изменение видимости...",

            [TextId.TypeUsernameToInvite] = "Введите имя пользователя GitHub того, кого хотите пригласить.",

            [TextId.Inviting] = "Приглашение {0}...",

            [TextId.OwnerCannotBeRemoved] = "Владельца репозитория нельзя удалить.",

            [TextId.RemoveCollaboratorTitle] = "Удалить соавтора",

            [TextId.RemoveCollaboratorMessage] = "@{0} потеряет доступ к '{1}'.\n\nПродолжить?",

            [TextId.RemovingCollaborator] = "Удаление @{0}...",

            [TextId.CancelInvitationTitle] = "Отменить приглашение",

            [TextId.CancelInvitationMessage] = "Отменить ожидающее приглашение для @{0}?",

            [TextId.CancellingInvitation] = "Отмена приглашения для @{0}...",

            [TextId.RepoNotOnHostYet] = "Репозитория ещё нет на {0}. Сначала опубликуйте его.",

            [TextId.OriginNotOnHost] = "Remote 'origin' не является репозиторием {0}.",

            [TextId.AddTokenToManage] = "Добавьте токен {0} в разделе «Аккаунт», чтобы управлять репозиторием.",

            [TextId.LoadRepoSettingsFirst] = "Сначала загрузите настройки репозитория {0}.",

            [TextId.NotAdmin] = "Вы не администратор '{0}', поэтому не можете изменять его настройки.",

            [TextId.OperationInProgress] = "Выполняется другая операция. Дождитесь её завершения или нажмите «Отмена».",

            [TextId.ScenesNotSaved] = "Операция отменена: открытые сцены не были сохранены.",

            [TextId.OperationCancelled] = "Операция отменена.",

            [TextId.UnexpectedError] = "Непредвиденная ошибка: {0}: {1}",

            [TextId.PreviewRepoNameInvalid] = "Введите имя: только буквы, цифры, '.', '-' и '_'.",

            [TextId.YourUsername] = "your-username",

            [TextId.PreviewRepoAdjusted] = "Он будет создан как '{0}' (лишние дефисы и точки удаляются).",

            [TextId.PreviewWillAppearAs] = "На {0} он будет отображаться как:",

            [TextId.PreviewBranchInvalid] = "Недопустимое имя ветки.",

            [TextId.PreviewBranchAdjusted] = "Она будет создана как '{0}'.",

            [TextId.PreviewBranchExists] = "Ветка с таким именем уже существует.",

            [TextId.PreviewLocalBranch] = "Это локальная ветка: она появится на {0} после публикации репозитория и push.",

            [TextId.PreviewBranchHeading] = "Ветка будет создана как:",

            [TextId.PreviewAfterFirstPush] = "Она появится на {0} после первого push.",

            [TextId.NoOriginRemote] = "В репозитории нет remote 'origin'. Сначала опубликуйте его.",

            [TextId.LanguageChanged] = "Язык: русский",

            [TextId.Continue] = "Продолжить",

            [TextId.Cancel] = "Отмена",

            [TextId.Refresh] = "Обновить",

            [TextId.GitNotFound] = "Git не найден. Установите его и перезапустите Unity или укажите путь к исполняемому файлу в настройках.",

            [TextId.DownloadGit] = "Скачать Git",

            [TextId.NotARepository] = "Этот проект не находится ни в одном репозитории Git.",

            [TextId.CreateAndPublish] = "Создать репозиторий и опубликовать",

            [TextId.OnlyInitLocal] = "Только инициализировать локальный репозиторий (без GitHub)",

            [TextId.Repository] = "Репозиторий",

            [TextId.CurrentBranch] = "Текущая ветка",

            [TextId.Remote] = "Remote",

            [TextId.NoRemote] = "(нет remote)",

            [TextId.LocalChanges] = "Локальные изменения",

            [TextId.Sync] = "Синхронизация",

            [TextId.AheadBehind] = "↑ {0} для push   ↓ {1} для pull",

            [TextId.NoUpstream] = "У ветки нет upstream",

            [TextId.OpenInBrowser] = "Открыть в браузере",

            [TextId.NotLinkedToRemote] = "Локальный репозиторий не связан ни с одним remote.",

            [TextId.PublishTo] = "Опубликовать на {0}",

            [TextId.NewRepositoryOn] = "Новый репозиторий на {0}",

            [TextId.Name] = "Имя",

            [TextId.Description] = "Описание",

            [TextId.Private] = "Приватный",

            [TextId.Public] = "Публичный",

            [TextId.AddTokenFirst] = "Сначала добавьте токен в разделе «Аккаунт».",

            [TextId.PullStrategy] = "Стратегия pull",

            [TextId.PullFastForwardOnly] = "Только fast-forward (безопасно)",

            [TextId.PullMerge] = "Merge",

            [TextId.PullRebase] = "Rebase",

            [TextId.Fetch] = "Fetch",

            [TextId.ProtectedBranchInfo] = "'{0}' — защищённая ветка: push с ошибками компиляции запрещён.",

            [TextId.ChangedFiles] = "Изменённые файлы ({0})",

            [TextId.NoChanges] = "Нет изменений с момента последнего коммита.",

            [TextId.HideMeta] = "Скрыть файлы .meta ({0})",

            [TextId.AndMore] = "... и ещё {0}",

            [TextId.ShowingXofY] = "Показано {0} из {1}",

            [TextId.MetaHidden] = "(скрыто .meta: {0})",

            [TextId.ScrollForMore] = "прокрутите, чтобы увидеть остальное",

            [TextId.CommitWithCompileErrors] = "В проекте есть ошибки компиляции. Вы можете сделать коммит, но он будет помечен, и его нельзя будет отправить в main/master (в другие ветки можно).",

            [TextId.CommitTitlePlaceholder] = "Заголовок (краткое описание изменения)",

            [TextId.CommitDescriptionPlaceholder] = "Описание (необязательно): что вы изменили и почему",

            [TextId.CommitNChanges] = "Закоммитить {0} {0|изменение|изменения|изменений}",

            [TextId.Branches] = "Ветки",

            [TextId.NoBranchesYet] = "Веток пока нет (сделайте первый коммит).",

            [TextId.NewBranch] = "Новая ветка",

            [TextId.Create] = "Создать",

            [TextId.NoDeletableBranches] = "(нет веток, которые можно удалить)",

            [TextId.Delete] = "Удалить",

            [TextId.ProtectedBranchesNote] = "main и master защищены: их нельзя удалить отсюда.",

            [TextId.Account] = "Аккаунт {0}",

            [TextId.ConnectedAsLabel] = "Подключено как",

            [TextId.TokenNotVerified] = "Токен сохранён, но проверить его не удалось.",

            [TextId.PersonalToken] = "Персональный токен",

            [TextId.SaveToken] = "Сохранить токен",

            [TextId.RemoveToken] = "Удалить токен",

            [TextId.CreateToken] = "Создать токен (область 'repo') →",

            [TextId.TokenStorageNote] = "Токен хранится в EditorPrefs этого компьютера (в незашифрованном виде) и никогда внутри проекта. Он используется для создания репозиториев и аутентификации pull/push по HTTPS.",

            [TextId.Settings] = "Настройки",

            [TextId.GitExecutable] = "Исполняемый файл Git",

            [TextId.GitExecutableHelp] = "Обычно 'git'. В macOS, если Unity не наследует ваш PATH, укажите, например, /opt/homebrew/bin/git.",

            [TextId.Apply] = "Применить",

            [TextId.HostRepository] = "Репозиторий {0}",

            [TextId.LoadRepoSettings] = "Загрузить настройки репозитория",

            [TextId.ReadOnlySettings] = "Вы не администратор этого репозитория, поэтому его настройки доступны только для чтения.",

            [TextId.Visibility] = "Видимость",

            [TextId.RefreshRepoSettings] = "Обновить настройки репозитория",

            [TextId.Collaborators] = "Соавторы ({0})",

            [TextId.Owner] = "владелец",

            [TextId.Remove] = "Удалить",

            [TextId.PendingInvitations] = "Ожидающие приглашения ({0})",

            [TextId.Pending] = "ожидает",

            [TextId.InviteUser] = "Пригласить пользователя",

            [TextId.Invite] = "Пригласить",

            [TextId.InviteHelpOrg] = "Введите имя пользователя GitHub. Пользователь должен принять приглашение, чтобы получить доступ.",

            [TextId.InviteHelpPersonal] = "Введите имя пользователя GitHub. В личных репозиториях каждый соавтор получает доступ на запись, и сначала он должен принять приглашение.",

            [TextId.Log] = "Журнал",

            [TextId.Clear] = "Очистить",

            [TextId.RemoteBranchPrefix] = "Remote",

            [TextId.LocalBranchPrefix] = "Локальная",

            [TextId.AlsoOnRemote] = "(есть и в remote)",

            [TextId.KindAdded] = "Добавлен",

            [TextId.KindDeleted] = "Удалён",

            [TextId.KindRenamed] = "Переименован",

            [TextId.KindUntracked] = "Неотслеживаемый (новый)",

            [TextId.KindConflicted] = "Конфликт",

            [TextId.KindModified] = "Изменён",

            [TextId.LanguageTooltip] = "Язык",
        };
    }
}
