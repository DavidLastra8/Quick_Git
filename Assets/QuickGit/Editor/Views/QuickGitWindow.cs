using System;
using System.Collections.Generic;
using System.Linq;
using QuickGit.Composition;
using QuickGit.Git;
using QuickGit.Hosting;
using QuickGit.Localization;
using QuickGit.Presentation;
using UnityEditor;
using UnityEngine;

namespace QuickGit.Views
{
    /// <summary>
    /// Passive view (MVP): draws the state it receives and turns clicks into events.
    /// It never calls git or GitHub and makes no decisions.
    /// </summary>
    public sealed class QuickGitWindow : EditorWindow, IQuickGitView
    {
        private const int MaxLogEntries = 200;
        private const int MaxVisibleChanges = 500;
        private const int MaxChangeRowsBeforeScroll = 12;

        public event Action RefreshRequested;
        public event Action BackgroundRefreshRequested;
        public event Action CancelRequested;
        public event Action FetchRequested;
        public event Action<PullStrategy> PullRequested;
        public event Action PushRequested;
        public event Action<CommitMessage> CommitRequested;
        public event Action<GitBranch> CheckoutRequested;
        public event Action<string> CreateBranchRequested;
        public event Action<GitBranch> DeleteBranchRequested;
        public event Action<string> BranchNameEdited;
        public event Action<string> RepositoryNameEdited;
        public event Action InitializeRepositoryRequested;
        public event Action<CreateRepositoryRequest> PublishRepositoryRequested;
        public event Action<string> SaveTokenRequested;
        public event Action ClearTokenRequested;
        public event Action OpenRemoteRequested;
        public event Action<Language> LanguageChangeRequested;
        public event Action RemoteSettingsRequested;
        public event Action<bool> VisibilityChangeRequested;
        public event Action<string, CollaboratorPermission> InviteCollaboratorRequested;
        public event Action<RemoteCollaborator> RemoveCollaboratorRequested;
        public event Action<RemoteInvitation> CancelInvitationRequested;

        [Serializable]
        private struct LogEntry
        {
            public string Time;
            public string Message;
            public LogSeverity Severity;
        }

        private QuickGitPresenter _presenter;
        private QuickGitViewState _state = QuickGitViewState.Empty;
        private bool _isBusy;
        private string _busyMessage;
        private string[] _branchLabels = Array.Empty<string>();

        // User input: serialized so it survives recompiles.
        [SerializeField] private List<LogEntry> _log = new List<LogEntry>();
        [SerializeField] private string _commitTitle = string.Empty;
        [SerializeField] private string _commitDescription = string.Empty;
        [SerializeField] private bool _changesFoldout = true;
        [SerializeField] private bool _hideMetaFiles = true;
        [SerializeField] private string _newBranchName = string.Empty;
        [SerializeField] private string _repositoryName = string.Empty;
        [SerializeField] private bool _repositoryNameInitialized;
        [SerializeField] private string _repositoryDescription = string.Empty;
        [SerializeField] private bool _repositoryPrivate = true;
        [SerializeField] private PullStrategy _pullStrategy = PullStrategy.FastForwardOnly;
        [SerializeField] private bool _accountFoldout = true;
        [SerializeField] private bool _settingsFoldout;
        [SerializeField] private string _inviteLogin = string.Empty;
        [SerializeField] private CollaboratorPermission _invitePermission = CollaboratorPermission.Write;

        // Actions that may open a modal dialog run after OnGUI has finished its layout,
        // so the dialog never interrupts a half-drawn window.
        [NonSerialized] private Action _deferredAction;
        [SerializeField] private int _deleteBranchIndex;
        private string _tokenInput = string.Empty; // Never serialized.
        private string _gitExecutableInput;

        private Vector2 _scroll;
        private Vector2 _changesScroll;
        private Vector2 _logScroll;
        // [NonSerialized]: on recompile Unity keeps the window's private fields. Without this,
        // the styles from the previous version survive and the new ones stay null.
        [NonSerialized] private bool _stylesReady;
        [NonSerialized] private GUIStyle _logInfoStyle, _logSuccessStyle, _logWarningStyle, _logErrorStyle;
        [NonSerialized] private GUIStyle _placeholderStyle, _changePathStyle;
        [NonSerialized] private Dictionary<FileChangeKind, GUIStyle> _changeBadgeStyles;

        [MenuItem("Tools/Quick Git")]
        public static void Open()
        {
            var window = GetWindow<QuickGitWindow>();
            window.minSize = new Vector2(380, 460);
        }

        // ---------------------------------------------------------------- Lifecycle

        private void OnEnable()
        {
            // Set here (not only in Open) so windows already docked in a saved layout get the new name too.
            titleContent = new GUIContent("Quick Git");
            _gitExecutableInput = EditorPrefs.GetString(QuickGitComposer.GitExecutablePrefKey, "git");
            _presenter = QuickGitComposer.Compose(this);
            _presenter.Initialize();

            // After a recompile the typed text survives: hand it to the presenter
            // so the preview matches what is in the fields.
            if (_repositoryNameInitialized) RepositoryNameEdited?.Invoke(_repositoryName);
            if (!string.IsNullOrEmpty(_newBranchName)) BranchNameEdited?.Invoke(_newBranchName);
        }

        private void OnDisable()
        {
            _presenter?.Dispose();
            _presenter = null;
        }

        private void OnFocus() => BackgroundRefreshRequested?.Invoke();

        // ---------------------------------------------------------------- IQuickGitView

        public void Render(QuickGitViewState state)
        {
            _state = state ?? QuickGitViewState.Empty;

            // Only the first time: if the user clears the field, it is not refilled.
            if (!_repositoryNameInitialized && !string.IsNullOrEmpty(_state.DefaultRepositoryName))
            {
                _repositoryName = _state.DefaultRepositoryName;
                _repositoryNameInitialized = true;
            }

            _branchLabels = _state.Branches.Select(ToLabel).ToArray();

            Repaint();
        }

        public void SetBusy(bool isBusy, string message)
        {
            _isBusy = isBusy;
            _busyMessage = message;
            Repaint();
        }

        public void AppendLog(string message, LogSeverity severity)
        {
            _log.Add(new LogEntry { Time = DateTime.Now.ToString("HH:mm:ss"), Message = message, Severity = severity });
            if (_log.Count > MaxLogEntries) _log.RemoveAt(0);
            _logScroll.y = float.MaxValue;

            if (severity == LogSeverity.Error) Debug.LogWarning($"[Quick Git] {message}");
            Repaint();
        }

        public bool Confirm(string title, string message) =>
            EditorUtility.DisplayDialog(title, message, T(TextId.Continue), T(TextId.Cancel));

        public DialogChoice Choose(string title, string message, string primary, string alternative)
        {
            // DisplayDialogComplex returns 0 = ok, 1 = cancel, 2 = alt.
            switch (EditorUtility.DisplayDialogComplex(title, message, primary, T(TextId.Cancel), alternative))
            {
                case 0: return DialogChoice.Primary;
                case 2: return DialogChoice.Alternative;
                default: return DialogChoice.Cancel;
            }
        }

        public void ClearCommitMessage()
        {
            _commitTitle = string.Empty;
            _commitDescription = string.Empty;
            GUIUtility.keyboardControl = 0; // Otherwise the focused TextArea keeps the old text.
            Repaint();
        }

        public void ClearNewBranchName()
        {
            _newBranchName = string.Empty;
            GUIUtility.keyboardControl = 0;
            Repaint();
        }

        public void ShowBranchName(string name)
        {
            _newBranchName = name ?? string.Empty;
            Repaint();
        }

        public void ClearCollaboratorInput()
        {
            _inviteLogin = string.Empty;
            GUIUtility.keyboardControl = 0;
            Repaint();
        }

        public void ShowRepositoryName(string name)
        {
            _repositoryName = name ?? string.Empty;
            Repaint();
        }

        // ---------------------------------------------------------------- Drawing

        private void OnGUI()
        {
            EnsureStyles();
            DrawToolbar();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            using (new EditorGUI.DisabledScope(_isBusy))
            {
                switch (_state.Status.State)
                {
                    case RepositoryState.Unknown:
                        EditorGUILayout.HelpBox(T(TextId.AnalyzingProject), MessageType.None);
                        break;
                    case RepositoryState.GitNotInstalled:
                        DrawGitNotInstalled();
                        break;
                    case RepositoryState.NotARepository:
                        DrawNoRepository();
                        break;
                    case RepositoryState.Ready:
                        DrawRepository();
                        break;
                }

                EditorGUILayout.Space(8);
                DrawAccount();
                DrawSettings();
            }
            EditorGUILayout.EndScrollView();

            DrawBusyBar();
            DrawLog();

            if (_deferredAction != null && Event.current.type == EventType.Repaint)
            {
                var action = _deferredAction;
                _deferredAction = null;
                EditorApplication.delayCall += () => action();
            }
        }

        /// <summary>Runs the action once the current OnGUI pass is complete.</summary>
        private void Defer(Action action)
        {
            _deferredAction = action;
            Repaint();
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                var title = _state.Status.IsRepository ? "⎇ " + BranchLabel(_state.Status) : "Quick Git";
                GUILayout.Label(title, EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();

                // Always enabled: switching language needs no git call.
                var languages = _state.Texts.AvailableLanguages;
                var currentLanguage = IndexOf(languages, _state.Texts.Language);
                var selectedLanguage = EditorGUILayout.Popup(currentLanguage,
                    languages.Select(l => new GUIContent(_state.Texts.NativeName(l), T(TextId.LanguageTooltip))).ToArray(),
                    EditorStyles.toolbarPopup, FitWidth(languages.Select(l => _state.Texts.NativeName(l)), EditorStyles.toolbarPopup, 80, 20));
                if (selectedLanguage != currentLanguage)
                    LanguageChangeRequested?.Invoke(languages[selectedLanguage]);

                using (new EditorGUI.DisabledScope(_isBusy))
                {
                    if (GUILayout.Button(T(TextId.Refresh), EditorStyles.toolbarButton))
                        RefreshRequested?.Invoke();
                }
            }
        }

        private void DrawGitNotInstalled()
        {
            EditorGUILayout.HelpBox(
                T(TextId.GitNotFound) + "\n\n" +
                _state.Status.ErrorMessage, MessageType.Error);

            if (GUILayout.Button(T(TextId.DownloadGit)))
                Application.OpenURL("https://git-scm.com/downloads");

            _settingsFoldout = true;
        }

        private void DrawNoRepository()
        {
            EditorGUILayout.HelpBox(T(TextId.NotARepository), MessageType.Warning);
            DrawPublishForm(T(TextId.CreateAndPublish));

            EditorGUILayout.Space(4);
            if (GUILayout.Button(T(TextId.OnlyInitLocal)))
                InitializeRepositoryRequested?.Invoke();
        }

        private void DrawRepository()
        {
            var status = _state.Status;

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(T(TextId.Repository), status.RootPath);
                EditorGUILayout.LabelField(T(TextId.CurrentBranch), BranchLabel(status));
                EditorGUILayout.LabelField(T(TextId.Remote), status.HasRemote ? status.RemoteUrl : T(TextId.NoRemote));
                EditorGUILayout.LabelField(T(TextId.LocalChanges), status.ChangedFiles.ToString());
                EditorGUILayout.LabelField(T(TextId.Sync),
                    status.HasUpstream ? T(TextId.AheadBehind, status.Ahead, status.Behind) : T(TextId.NoUpstream));

                if (status.HasRemote && GUILayout.Button(T(TextId.OpenInBrowser)))
                    OpenRemoteRequested?.Invoke();
            }

            if (!status.HasRemote)
            {
                EditorGUILayout.HelpBox(T(TextId.NotLinkedToRemote), MessageType.Info);
                DrawPublishForm(T(TextId.PublishTo, _state.HostName));
            }

            DrawSync(status);
            DrawChanges(status);
            DrawCommit(status);
            DrawBranches();
        }

        private void DrawPublishForm(string buttonLabel)
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField(T(TextId.NewRepositoryOn, _state.HostName), EditorStyles.boldLabel);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                var editedName = LiveTextField(T(TextId.Name), _repositoryName);
                if (editedName != _repositoryName)
                {
                    _repositoryName = editedName;
                    _repositoryNameInitialized = true;
                    RepositoryNameEdited?.Invoke(editedName); // The presenter fixes it if needed.
                }

                DrawNamePreview(_state.RepositoryPreview);

                _repositoryDescription = EditorGUILayout.TextField(T(TextId.Description), _repositoryDescription);
                _repositoryPrivate = EditorGUILayout.Toggle(T(TextId.Private), _repositoryPrivate);

                if (!_state.HasToken)
                    EditorGUILayout.HelpBox(T(TextId.AddTokenFirst), MessageType.Info);

                using (new EditorGUI.DisabledScope(!_state.HasToken))
                {
                    if (GUILayout.Button(buttonLabel, GUILayout.Height(26)))
                        PublishRepositoryRequested?.Invoke(
                            new CreateRepositoryRequest(_repositoryName, _repositoryDescription, _repositoryPrivate));
                }
            }
        }

        private void DrawSync(RepositoryStatus status)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField(T(TextId.Sync), EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(!status.HasRemote))
            {
                _pullStrategy = (PullStrategy)EditorGUILayout.Popup(T(TextId.PullStrategy), (int)_pullStrategy, new[] { T(TextId.PullFastForwardOnly), T(TextId.PullMerge), T(TextId.PullRebase) });

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(T(TextId.Fetch), GUILayout.Height(24)))
                        FetchRequested?.Invoke();

                    if (GUILayout.Button(status.Behind > 0 ? $"Pull ↓{status.Behind}" : "Pull", GUILayout.Height(24)))
                        PullRequested?.Invoke(_pullStrategy);

                    using (new EditorGUI.DisabledScope(_state.PushBlockedReason != null))
                    {
                        if (GUILayout.Button(status.Ahead > 0 ? $"Push ↑{status.Ahead}" : "Push", GUILayout.Height(24)))
                            PushRequested?.Invoke();
                    }
                }
            }

            if (_state.PushBlockedReason != null)
                EditorGUILayout.HelpBox("🔒 " + _state.PushBlockedReason, MessageType.Error);
            else if (_state.IsCurrentBranchProtected)
                EditorGUILayout.HelpBox(T(TextId.ProtectedBranchInfo, status.CurrentBranch), MessageType.None);
        }

        private void DrawChanges(RepositoryStatus status)
        {
            EditorGUILayout.Space(6);
            _changesFoldout = EditorGUILayout.Foldout(_changesFoldout, T(TextId.ChangedFiles, status.ChangedFiles), true, EditorStyles.foldoutHeader);
            if (!_changesFoldout) return;

            if (status.ChangedFiles == 0)
            {
                EditorGUILayout.HelpBox(T(TextId.NoChanges), MessageType.None);
                return;
            }

            var metaCount = status.Changes.Count(c => c.IsMetaFile);
            _hideMetaFiles = EditorGUILayout.ToggleLeft(T(TextId.HideMeta, metaCount), _hideMetaFiles);

            var visible = status.Changes.Where(c => !_hideMetaFiles || !c.IsMetaFile).ToList();

            // Height based on the real row height: up to 12 visible rows, the rest scrolls.
            var rowHeight = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            var rows = Mathf.Clamp(visible.Count, 1, MaxChangeRowsBeforeScroll);
            var height = rows * rowHeight + 10f;

            _changesScroll = EditorGUILayout.BeginScrollView(_changesScroll, false, visible.Count > MaxChangeRowsBeforeScroll,
                GUIStyle.none, GUI.skin.verticalScrollbar, EditorStyles.helpBox, GUILayout.Height(height));
            foreach (var change in visible.Take(MaxVisibleChanges))
            {
                using (new EditorGUILayout.HorizontalScope(GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                {
                    GUILayout.Label(new GUIContent(BadgeFor(change.Kind), KindName(change.Kind)), _changeBadgeStyles[change.Kind], GUILayout.Width(18));
                    var path = change.OldPath != null ? $"{change.OldPath} → {change.Path}" : change.Path;
                    GUILayout.Label(new GUIContent(path, path), _changePathStyle);
                }
            }

            if (visible.Count > MaxVisibleChanges)
                GUILayout.Label(T(TextId.AndMore, visible.Count - MaxVisibleChanges), _placeholderStyle);
            EditorGUILayout.EndScrollView();

            var hiddenMeta = _hideMetaFiles ? metaCount : 0;
            var summary = T(TextId.ShowingXofY, Math.Min(visible.Count, MaxVisibleChanges), status.ChangedFiles);
            if (hiddenMeta > 0) summary += " " + T(TextId.MetaHidden, hiddenMeta);
            if (visible.Count > MaxChangeRowsBeforeScroll) summary += " · " + T(TextId.ScrollForMore);
            GUILayout.Label(summary, _placeholderStyle);
        }

        private void DrawCommit(RepositoryStatus status)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Commit", EditorStyles.boldLabel);

            if (_state.HasCompileErrors)
                EditorGUILayout.HelpBox(
                    T(TextId.CommitWithCompileErrors), MessageType.Warning);

            _commitTitle = PlaceholderField(EditorGUILayout.TextField(_commitTitle), T(TextId.CommitTitlePlaceholder));

            _commitDescription = EditorGUILayout.TextArea(_commitDescription, GUILayout.MinHeight(54));
            DrawPlaceholder(_commitDescription, T(TextId.CommitDescriptionPlaceholder));

            using (new EditorGUI.DisabledScope(status.ChangedFiles == 0 || string.IsNullOrWhiteSpace(_commitTitle)))
            {
                if (GUILayout.Button(T(TextId.CommitNChanges, status.ChangedFiles)))
                    CommitRequested?.Invoke(new CommitMessage(_commitTitle, _commitDescription));
            }
        }

        private void DrawBranches()
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField(T(TextId.Branches), EditorStyles.boldLabel);

            if (_branchLabels.Length == 0)
            {
                EditorGUILayout.HelpBox(T(TextId.NoBranchesYet), MessageType.None);
            }
            else
            {
                // The dropdown always shows the current branch. Picking another one checks it out right away;
                // if that fails or is cancelled, the next Render shows the branch you are on again.
                var currentIndex = _state.Branches.ToList().FindIndex(b => b.IsCurrent);
                var selectedIndex = EditorGUILayout.Popup(T(TextId.CurrentBranch), currentIndex, _branchLabels);

                if (selectedIndex != currentIndex && selectedIndex >= 0)
                    CheckoutRequested?.Invoke(_state.Branches[selectedIndex]);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                var editedName = LiveTextField(T(TextId.NewBranch), _newBranchName);
                if (editedName != _newBranchName)
                {
                    _newBranchName = editedName;
                    BranchNameEdited?.Invoke(editedName); // The presenter replaces spaces, etc.
                }

                using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_newBranchName)))
                {
                    if (GUILayout.Button(T(TextId.Create), FitWidth(T(TextId.Create), GUI.skin.button, 80)))
                        CreateBranchRequested?.Invoke(_newBranchName);
                }
            }

            DrawNamePreview(_state.BranchPreview);

            DrawDeleteBranch();
        }

        private void DrawDeleteBranch()
        {
            var deletable = _state.DeletableBranches;
            using (new EditorGUILayout.HorizontalScope())
            {
                if (deletable.Count == 0)
                {
                    EditorGUILayout.LabelField(T(TextId.DeleteBranchTitle), T(TextId.NoDeletableBranches), _placeholderStyle);
                    return;
                }

                _deleteBranchIndex = Mathf.Clamp(_deleteBranchIndex, 0, deletable.Count - 1);
                _deleteBranchIndex = EditorGUILayout.Popup(T(TextId.DeleteBranchTitle), _deleteBranchIndex, deletable.Select(ToLabel).ToArray());

                if (GUILayout.Button(T(TextId.Delete), FitWidth(T(TextId.Delete), GUI.skin.button, 80)))
                    DeleteBranchRequested?.Invoke(deletable[_deleteBranchIndex]);
            }

            EditorGUILayout.LabelField(T(TextId.ProtectedBranchesNote), _placeholderStyle);
        }

        private void DrawAccount()
        {
            _accountFoldout = EditorGUILayout.Foldout(_accountFoldout, T(TextId.Account, _state.HostName), true);
            if (!_accountFoldout) return;

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                if (_state.IsAuthenticated)
                    EditorGUILayout.LabelField(T(TextId.ConnectedAsLabel), _state.AccountName, EditorStyles.boldLabel);
                else if (_state.HasToken)
                    EditorGUILayout.HelpBox(T(TextId.TokenNotVerified), MessageType.Warning);

                _tokenInput = EditorGUILayout.PasswordField(T(TextId.PersonalToken), _tokenInput);

                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_tokenInput)))
                    {
                        if (GUILayout.Button(T(TextId.SaveToken)))
                        {
                            SaveTokenRequested?.Invoke(_tokenInput);
                            _tokenInput = string.Empty;
                            GUIUtility.keyboardControl = 0;
                        }
                    }

                    using (new EditorGUI.DisabledScope(!_state.HasToken))
                    {
                        if (GUILayout.Button(T(TextId.RemoveToken)))
                            ClearTokenRequested?.Invoke();
                    }
                }

                if (!string.IsNullOrEmpty(_state.TokenCreationUrl) &&
                    GUILayout.Button(T(TextId.CreateToken), EditorStyles.linkLabel))
                    Application.OpenURL(_state.TokenCreationUrl);

                EditorGUILayout.HelpBox(
                    T(TextId.TokenStorageNote), MessageType.None);
            }
        }

        private void DrawSettings()
        {
            var wasOpen = _settingsFoldout;
            _settingsFoldout = EditorGUILayout.Foldout(_settingsFoldout, T(TextId.Settings), true);
            if (!_settingsFoldout) return;

            // Opening the section loads the remote settings once (they need network calls).
            if (!wasOpen && _state.RemoteSettings.Status == RemoteSettingsStatus.NotLoaded)
                Defer(() => RemoteSettingsRequested?.Invoke());

            DrawRemoteRepositorySettings();
            DrawGitExecutableSettings();
        }

        private void DrawGitExecutableSettings()
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                _gitExecutableInput = EditorGUILayout.TextField(T(TextId.GitExecutable), _gitExecutableInput);
                EditorGUILayout.HelpBox(
                    T(TextId.GitExecutableHelp),
                    MessageType.None);

                if (GUILayout.Button(T(TextId.Apply)))
                {
                    EditorPrefs.SetString(QuickGitComposer.GitExecutablePrefKey,
                        string.IsNullOrWhiteSpace(_gitExecutableInput) ? "git" : _gitExecutableInput.Trim());

                    // Rebuilds the dependency graph with the new executable.
                    OnDisable();
                    OnEnable();
                }
            }
        }

        private void DrawRemoteRepositorySettings()
        {
            var remote = _state.RemoteSettings;
            if (remote.Status == RemoteSettingsStatus.Hidden) return;

            EditorGUILayout.LabelField(T(TextId.HostRepository, _state.HostName), EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                switch (remote.Status)
                {
                    case RemoteSettingsStatus.Unavailable:
                        EditorGUILayout.HelpBox(remote.Message, MessageType.Info);
                        return;

                    case RemoteSettingsStatus.NotLoaded:
                        if (!string.IsNullOrEmpty(remote.Message))
                            EditorGUILayout.HelpBox(remote.Message, MessageType.Error);
                        if (GUILayout.Button(T(TextId.LoadRepoSettings)))
                            RemoteSettingsRequested?.Invoke();
                        return;
                }

                var info = remote.Info;
                EditorGUILayout.LabelField(T(TextId.Repository), info.Repository.FullName);

                if (!info.CanAdminister)
                    EditorGUILayout.HelpBox(
                        T(TextId.ReadOnlySettings), MessageType.Info);

                using (new EditorGUI.DisabledScope(!info.CanAdminister))
                {
                    // Like the branch dropdown: picking a value applies it (after confirmation).
                    var current = info.IsPrivate ? 0 : 1;
                    var selected = EditorGUILayout.Popup(T(TextId.Visibility), current, new[] { T(TextId.Private), T(TextId.Public) });
                    if (selected != current)
                        Defer(() => VisibilityChangeRequested?.Invoke(selected == 0));
                }

                if (info.CanAdminister) DrawCollaborators(remote, info);

                if (!string.IsNullOrEmpty(remote.Message))
                    EditorGUILayout.HelpBox(remote.Message, MessageType.Warning);

                if (GUILayout.Button(T(TextId.RefreshRepoSettings)))
                    RemoteSettingsRequested?.Invoke();
            }
        }

        private void DrawCollaborators(RemoteSettingsViewState remote, RemoteRepositoryInfo info)
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField(T(TextId.Collaborators, remote.Collaborators.Count), EditorStyles.miniBoldLabel);

            foreach (var collaborator in remote.Collaborators)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField("@" + collaborator.Login);
                    GUILayout.Label(collaborator.IsOwner ? T(TextId.Owner) : collaborator.Role, _placeholderStyle, FitWidth(T(TextId.Owner), _placeholderStyle, 80));

                    using (new EditorGUI.DisabledScope(collaborator.IsOwner))
                    {
                        if (GUILayout.Button(T(TextId.Remove), FitWidth(T(TextId.Remove), GUI.skin.button, 70)))
                        {
                            var target = collaborator;
                            Defer(() => RemoveCollaboratorRequested?.Invoke(target));
                        }
                    }
                }
            }

            if (remote.Invitations.Count > 0)
            {
                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField(T(TextId.PendingInvitations, remote.Invitations.Count), EditorStyles.miniBoldLabel);

                foreach (var invitation in remote.Invitations)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField("@" + invitation.Login);
                        GUILayout.Label(T(TextId.Pending), _placeholderStyle, FitWidth(T(TextId.Pending), _placeholderStyle, 80));

                        if (GUILayout.Button(T(TextId.Cancel), FitWidth(T(TextId.Cancel), GUI.skin.button, 70)))
                        {
                            var target = invitation;
                            Defer(() => CancelInvitationRequested?.Invoke(target));
                        }
                    }
                }
            }

            EditorGUILayout.Space(4);
            using (new EditorGUILayout.HorizontalScope())
            {
                _inviteLogin = EditorGUILayout.TextField(T(TextId.InviteUser), _inviteLogin);

                if (info.IsOrganization)
                    _invitePermission = (CollaboratorPermission)EditorGUILayout.EnumPopup(_invitePermission, GUILayout.Width(80));

                using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_inviteLogin)))
                {
                    if (GUILayout.Button(T(TextId.Invite), FitWidth(T(TextId.Invite), GUI.skin.button, 70)))
                    {
                        var login = _inviteLogin;
                        var permission = _invitePermission;
                        InviteCollaboratorRequested?.Invoke(login, permission);
                    }
                }
            }

            EditorGUILayout.LabelField(
                info.IsOrganization
                    ? T(TextId.InviteHelpOrg)
                    : T(TextId.InviteHelpPersonal),
                EditorStyles.wordWrappedMiniLabel);
        }

        private void DrawBusyBar()
        {
            if (!_isBusy) return;

            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("⏳ " + _busyMessage, EditorStyles.wordWrappedLabel);
                if (GUILayout.Button(T(TextId.Cancel), FitWidth(T(TextId.Cancel), GUI.skin.button, 80)))
                    CancelRequested?.Invoke();
            }
        }

        private void DrawLog()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(T(TextId.Log), EditorStyles.boldLabel);
                if (GUILayout.Button(T(TextId.Clear), EditorStyles.miniButton, FitWidth(T(TextId.Clear), EditorStyles.miniButton, 60)))
                    _log.Clear();
            }

            _logScroll = EditorGUILayout.BeginScrollView(_logScroll, EditorStyles.helpBox, GUILayout.Height(130));
            foreach (var entry in _log)
                EditorGUILayout.LabelField($"[{entry.Time}] {entry.Message}", StyleFor(entry.Severity));
            EditorGUILayout.EndScrollView();
        }

        // ---------------------------------------------------------------- Helpers

        private string ToLabel(GitBranch branch)
        {
            // "/" in a Popup creates submenus: Local/feature/x, Remote/origin/main...
            var prefix = (branch.IsRemote ? T(TextId.RemoteBranchPrefix) : T(TextId.LocalBranchPrefix)) + "/";
            var suffix = branch.IsCurrent ? "   ✓" : string.Empty;
            if (!branch.IsRemote && branch.ExistsOnRemote) suffix += "   " + T(TextId.AlsoOnRemote);
            return prefix + branch.Name + suffix;
        }

        /// <summary>
        /// Text field that instantly reflects changes made from code (live fixing).
        /// GUILayout.TextField is used because EditorGUILayout.TextField keeps its own buffer
        /// while focused and would not show the fixed text until focus is lost.
        /// </summary>
        private static string LiveTextField(string label, string value)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PrefixLabel(label);
                return GUILayout.TextField(value ?? string.Empty, EditorStyles.textField);
            }
        }

        private string PlaceholderField(string value, string placeholder)
        {
            DrawPlaceholder(value, placeholder);
            return value;
        }

        private void DrawPlaceholder(string value, string placeholder)
        {
            if (!string.IsNullOrEmpty(value)) return;
            var rect = GUILayoutUtility.GetLastRect();
            rect.x += 4;
            GUI.Label(rect, placeholder, _placeholderStyle);
        }

        /// <summary>Box under a name field showing how it will look on GitHub (computed by the presenter).</summary>
        private static void DrawNamePreview(NamePreview preview)
        {
            if (preview == null) return;

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                if (!preview.IsValid)
                {
                    EditorGUILayout.LabelField("⚠ " + preview.Note, EditorStyles.wordWrappedMiniLabel);
                    return;
                }

                EditorGUILayout.LabelField(preview.Heading, EditorStyles.miniLabel);
                EditorGUILayout.LabelField(preview.DisplayName, EditorStyles.boldLabel);

                // Selectable so the URL can be copied.
                if (!string.IsNullOrEmpty(preview.Url))
                    EditorGUILayout.SelectableLabel(preview.Url, EditorStyles.miniLabel, GUILayout.Height(EditorGUIUtility.singleLineHeight));

                if (!string.IsNullOrEmpty(preview.Note))
                    EditorGUILayout.LabelField(preview.Note, EditorStyles.wordWrappedMiniLabel);
            }
        }

        private string T(TextId id, params object[] args) => _state.Texts.Get(id, args);

        // Widths follow the text, so longer languages (Russian, German...) are never cut off.
        private static GUILayoutOption FitWidth(string text, GUIStyle style, float minimum, float extra = 8f) =>
            FitWidth(new[] { text }, style, minimum, extra);

        private static GUILayoutOption FitWidth(IEnumerable<string> texts, GUIStyle style, float minimum, float extra = 8f)
        {
            var widest = texts.Max(text => style.CalcSize(new GUIContent(text)).x);
            return GUILayout.Width(Mathf.Max(minimum, Mathf.Ceil(widest + extra)));
        }

        private string BranchLabel(RepositoryStatus status) =>
            status.IsDetachedHead ? T(TextId.DetachedHeadAt, status.CurrentBranch) : status.CurrentBranch;

        private static int IndexOf(IReadOnlyList<Language> languages, Language language)
        {
            for (var i = 0; i < languages.Count; i++)
                if (languages[i] == language) return i;
            return 0;
        }

        private string KindName(FileChangeKind kind)
        {
            switch (kind)
            {
                case FileChangeKind.Added: return T(TextId.KindAdded);
                case FileChangeKind.Deleted: return T(TextId.KindDeleted);
                case FileChangeKind.Renamed: return T(TextId.KindRenamed);
                case FileChangeKind.Untracked: return T(TextId.KindUntracked);
                case FileChangeKind.Conflicted: return T(TextId.KindConflicted);
                default: return T(TextId.KindModified);
            }
        }

        private static string BadgeFor(FileChangeKind kind)
        {
            switch (kind)
            {
                case FileChangeKind.Added: return "A";
                case FileChangeKind.Deleted: return "D";
                case FileChangeKind.Renamed: return "R";
                case FileChangeKind.Untracked: return "U";
                case FileChangeKind.Conflicted: return "!";
                default: return "M";
            }
        }

        private void EnsureStyles()
        {
            if (_stylesReady) return;

            _changeBadgeStyles = new Dictionary<FileChangeKind, GUIStyle>();

            _placeholderStyle = new GUIStyle(EditorStyles.label) { normal = { textColor = new Color(0.5f, 0.5f, 0.5f) } };
            _changePathStyle = new GUIStyle(EditorStyles.label) { clipping = TextClipping.Clip };

            var badge = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };
            _changeBadgeStyles[FileChangeKind.Modified] = new GUIStyle(badge) { normal = { textColor = new Color(0.9f, 0.7f, 0.2f) } };
            _changeBadgeStyles[FileChangeKind.Added] = new GUIStyle(badge) { normal = { textColor = new Color(0.35f, 0.75f, 0.4f) } };
            _changeBadgeStyles[FileChangeKind.Untracked] = new GUIStyle(badge) { normal = { textColor = new Color(0.35f, 0.75f, 0.4f) } };
            _changeBadgeStyles[FileChangeKind.Deleted] = new GUIStyle(badge) { normal = { textColor = new Color(0.95f, 0.4f, 0.4f) } };
            _changeBadgeStyles[FileChangeKind.Renamed] = new GUIStyle(badge) { normal = { textColor = new Color(0.4f, 0.7f, 0.95f) } };
            _changeBadgeStyles[FileChangeKind.Conflicted] = new GUIStyle(badge) { normal = { textColor = new Color(1f, 0.3f, 0.9f) } };

            _stylesReady = true; // Last: if something fails halfway, it is retried on the next OnGUI.

            _logInfoStyle = new GUIStyle(EditorStyles.wordWrappedMiniLabel) { richText = false };
            _logSuccessStyle = new GUIStyle(_logInfoStyle) { normal = { textColor = new Color(0.35f, 0.75f, 0.4f) } };
            _logWarningStyle = new GUIStyle(_logInfoStyle) { normal = { textColor = new Color(0.9f, 0.7f, 0.2f) } };
            _logErrorStyle = new GUIStyle(_logInfoStyle) { normal = { textColor = new Color(0.95f, 0.4f, 0.4f) } };
        }

        private GUIStyle StyleFor(LogSeverity severity)
        {
            switch (severity)
            {
                case LogSeverity.Success: return _logSuccessStyle;
                case LogSeverity.Warning: return _logWarningStyle;
                case LogSeverity.Error: return _logErrorStyle;
                default: return _logInfoStyle;
            }
        }
    }
}
