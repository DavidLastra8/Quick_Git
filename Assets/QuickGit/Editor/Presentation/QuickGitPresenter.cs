using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Git;
using QuickGit.Hosting;
using QuickGit.Localization;

namespace QuickGit.Presentation
{
    /// <summary>
    /// Presenter: turns view intentions into service calls and results into view state.
    /// It only depends on abstractions (DIP), so it can be tested without Unity.
    /// </summary>
    public sealed class QuickGitPresenter : IDisposable
    {
        private readonly IQuickGitView _view;
        private readonly QuickGitDependencies _deps;

        private RepositoryStatus _status = RepositoryStatus.Unknown;
        private IReadOnlyList<GitBranch> _branchList = Array.Empty<GitBranch>();
        private string _pushBlockedReason;
        private string _accountName;
        private string _repositoryNameInput; // null = the user has not touched it yet (the default name is used)
        private string _branchNameInput = string.Empty;

        // Remote repository settings, loaded on demand (they need network calls).
        private RemoteRepositoryRef _remoteLoadedFor;
        private RemoteRepositoryInfo _remoteInfo;
        private IReadOnlyList<RemoteCollaborator> _collaborators = Array.Empty<RemoteCollaborator>();
        private IReadOnlyList<RemoteInvitation> _invitations = Array.Empty<RemoteInvitation>();
        private string _remoteError;
        private CancellationTokenSource _cancellation;
        private Task _backgroundRefresh = Task.CompletedTask;
        private bool _isBusy;
        private bool _disposed;

        public QuickGitPresenter(IQuickGitView view, QuickGitDependencies dependencies)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _deps = dependencies ?? throw new ArgumentNullException(nameof(dependencies));
            _deps.Validate();
        }

        public void Initialize()
        {
            _view.RefreshRequested += OnRefresh;
            _view.BackgroundRefreshRequested += OnBackgroundRefresh;
            _view.CancelRequested += OnCancel;
            _view.FetchRequested += OnFetch;
            _view.PullRequested += OnPull;
            _view.PushRequested += OnPush;
            _view.CommitRequested += OnCommit;
            _view.CheckoutRequested += OnCheckout;
            _view.CreateBranchRequested += OnCreateBranch;
            _view.DeleteBranchRequested += OnDeleteBranch;
            _view.BranchNameEdited += OnBranchNameEdited;
            _view.RepositoryNameEdited += OnRepositoryNameEdited;
            _view.InitializeRepositoryRequested += OnInitializeRepository;
            _view.PublishRepositoryRequested += OnPublishRepository;
            _view.SaveTokenRequested += OnSaveToken;
            _view.ClearTokenRequested += OnClearToken;
            _view.OpenRemoteRequested += OnOpenRemote;
            _view.LanguageChangeRequested += OnLanguageChange;
            _view.RemoteSettingsRequested += OnRemoteSettingsRequested;
            _view.VisibilityChangeRequested += OnVisibilityChange;
            _view.InviteCollaboratorRequested += OnInviteCollaborator;
            _view.RemoveCollaboratorRequested += OnRemoveCollaborator;
            _view.CancelInvitationRequested += OnCancelInvitation;

            Render();
            Run(InitialLoadAsync);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cancellation?.Cancel();

            _view.RefreshRequested -= OnRefresh;
            _view.BackgroundRefreshRequested -= OnBackgroundRefresh;
            _view.CancelRequested -= OnCancel;
            _view.FetchRequested -= OnFetch;
            _view.PullRequested -= OnPull;
            _view.PushRequested -= OnPush;
            _view.CommitRequested -= OnCommit;
            _view.CheckoutRequested -= OnCheckout;
            _view.CreateBranchRequested -= OnCreateBranch;
            _view.DeleteBranchRequested -= OnDeleteBranch;
            _view.BranchNameEdited -= OnBranchNameEdited;
            _view.RepositoryNameEdited -= OnRepositoryNameEdited;
            _view.InitializeRepositoryRequested -= OnInitializeRepository;
            _view.PublishRepositoryRequested -= OnPublishRepository;
            _view.SaveTokenRequested -= OnSaveToken;
            _view.ClearTokenRequested -= OnClearToken;
            _view.OpenRemoteRequested -= OnOpenRemote;
            _view.LanguageChangeRequested -= OnLanguageChange;
            _view.RemoteSettingsRequested -= OnRemoteSettingsRequested;
            _view.VisibilityChangeRequested -= OnVisibilityChange;
            _view.InviteCollaboratorRequested -= OnInviteCollaborator;
            _view.RemoveCollaboratorRequested -= OnRemoveCollaborator;
            _view.CancelInvitationRequested -= OnCancelInvitation;
        }

        // ---------------------------------------------------------------- View events
        // Each event delegates to an async method through Run(), which makes sure no
        // exception is silently lost.

        private void OnRefresh() => Run(() => ExecuteAsync(T(TextId.RefreshingStatus), null));
        private void OnBackgroundRefresh() => Run(BackgroundRefreshAsync);
        private void OnCancel() => _cancellation?.Cancel();
        private void OnFetch() => Run(FetchAsync);
        private void OnPull(PullStrategy strategy) => Run(() => PullAsync(strategy));
        private void OnPush() => Run(PushAsync);
        private void OnCommit(CommitMessage message) => Run(() => CommitAsync(message));
        private void OnCheckout(GitBranch branch) => Run(() => CheckoutAsync(branch));
        private void OnCreateBranch(string name) => Run(() => CreateBranchAsync(name));
        private void OnDeleteBranch(GitBranch branch) => Run(() => DeleteBranchAsync(branch));
        private void OnInitializeRepository() => Run(InitializeRepositoryAsync);
        private void OnPublishRepository(CreateRepositoryRequest request) => Run(() => PublishRepositoryAsync(request));
        private void OnSaveToken(string token) => Run(() => SaveTokenAsync(token));
        private void OnClearToken() => Run(ClearTokenAsync);
        private void OnRemoteSettingsRequested() => Run(LoadRemoteSettingsAsync);
        private void OnVisibilityChange(bool makePrivate) => Run(() => ChangeVisibilityAsync(makePrivate));
        private void OnInviteCollaborator(string login, CollaboratorPermission permission) => Run(() => InviteCollaboratorAsync(login, permission));
        private void OnRemoveCollaborator(RemoteCollaborator collaborator) => Run(() => RemoveCollaboratorAsync(collaborator));
        private void OnCancelInvitation(RemoteInvitation invitation) => Run(() => CancelInvitationAsync(invitation));
        private void OnOpenRemote() => _deps.UrlOpener.Open(RemoteUrlFormatter.ToWebUrl(_status.RemoteUrl));

        private void OnLanguageChange(Language language)
        {
            if (language == _deps.Texts.Language) return;

            // Changing the language needs no git call, so it works even while an operation runs.
            _deps.Texts.SetLanguage(language);
            _deps.LanguageStore.Save(language);
            Log(T(TextId.LanguageChanged), LogSeverity.Info);
            Render();
        }

        private void OnBranchNameEdited(string raw)
        {
            var fixedName = _deps.BranchNames.SanitizeWhileTyping(raw ?? string.Empty);
            if (fixedName != raw) _view.ShowBranchName(fixedName);

            _branchNameInput = fixedName;
            Render(); // Updates the preview on every keystroke.
        }

        private void OnRepositoryNameEdited(string raw)
        {
            var fixedName = _deps.RepositoryNames.SanitizeWhileTyping(raw ?? string.Empty);
            if (fixedName != raw) _view.ShowRepositoryName(fixedName);

            _repositoryNameInput = fixedName;
            Render();
        }

        // ---------------------------------------------------------------- Actions

        private async Task InitialLoadAsync()
        {
            await ExecuteAsync(T(TextId.AnalyzingProject), null);
            if (_deps.Tokens.HasToken) await ExecuteAsync(T(TextId.VerifyingToken), AuthenticateAsync);
        }

        /// <summary>Silent refresh (when the window gets focus): does not block the UI or drop clicks.</summary>
        private async Task BackgroundRefreshAsync()
        {
            if (_isBusy || !_backgroundRefresh.IsCompleted) return;

            _backgroundRefresh = LoadStateAsync(CancellationToken.None);
            try { await _backgroundRefresh; }
            finally { Render(); }
        }

        private async Task FetchAsync()
        {
            if (!await CanActAsync() || !RequireRemote()) return;
            await ExecuteAsync(T(TextId.Fetching), _deps.Sync.FetchAsync);
        }

        private async Task PullAsync(PullStrategy strategy)
        {
            if (!await CanActAsync() || !RequireRemote()) return;

            if (!_status.HasUpstream)
            {
                Log(T(TextId.BranchNoUpstream, _status.CurrentBranch), LogSeverity.Warning);
                return;
            }

            if (!SaveOpenWork()) return;
            await ExecuteAsync(T(TextId.Pulling), ct => _deps.Sync.PullAsync(strategy, ct), touchesWorkingTree: true);
        }

        private async Task PushAsync()
        {
            if (!await CanActAsync() || !RequireRemote()) return;

            if (!_status.HasCommits)
            {
                Log(T(TextId.NoCommitsToPush), LogSeverity.Warning);
                return;
            }

            if (_status.IsDetachedHead)
            {
                Log(T(TextId.DetachedHeadPush), LogSeverity.Warning);
                return;
            }

            if (_status.ChangedFiles > 0)
                Log(T(TextId.UncommittedNotPushed, _status.ChangedFiles), LogSeverity.Warning);

            var status = _status;
            await ExecuteAsync(T(TextId.Pushing), async ct =>
            {
                // Checked again right before pushing: the state may have changed since the last refresh.
                var guard = await _deps.PushGuard.CheckAsync(status, ct);
                if (!guard.Success) return guard;

                return await _deps.Sync.PushAsync(status.CurrentBranch, !status.HasUpstream, ct);
            });
        }

        private async Task CommitAsync(CommitMessage message)
        {
            if (!await CanActAsync()) return;

            var validation = message.Validate(_deps.Texts);
            if (!validation.Success)
            {
                Log(validation.Message, LogSeverity.Warning);
                return;
            }

            if (!SaveOpenWork()) return; // Makes sure what is on disk is the latest from the editor.

            if (await ExecuteAsync(T(TextId.CreatingCommit), ct => _deps.CreateCommit.ExecuteAsync(message, ct)))
                _view.ClearCommitMessage();
        }

        private async Task CheckoutAsync(GitBranch branch)
        {
            if (branch == null || branch.IsCurrent) return;
            if (!await CanActAsync()) return;

            if (_status.ChangedFiles > 0 && !_view.Confirm(
                    T(TextId.UncommittedChangesTitle),
                    T(TextId.UncommittedChangesMessage, _status.ChangedFiles)))
            {
                Log(T(TextId.BranchSwitchCancelled), LogSeverity.Info);
                Render(); // Puts the dropdown back on the current branch.
                return;
            }

            if (!SaveOpenWork()) return;
            await ExecuteAsync(T(TextId.SwitchingTo, branch.LocalName), ct => _deps.Branches.CheckoutAsync(branch, ct), touchesWorkingTree: true);
        }

        private async Task CreateBranchAsync(string rawName)
        {
            if (!await CanActAsync()) return;

            var name = _deps.BranchNames.Sanitize(rawName);
            if (name.Length == 0)
            {
                Log(T(TextId.EnterValidBranchName), LogSeverity.Warning);
                return;
            }

            if (name != rawName?.Trim())
            {
                Log(T(TextId.BranchNameAdjusted, name), LogSeverity.Info);
                _view.ShowBranchName(name);
                _branchNameInput = name;
            }

            if (await ExecuteAsync(T(TextId.CreatingBranch), ct => _deps.Branches.CreateBranchAsync(name, ct)))
            {
                _branchNameInput = string.Empty;
                _view.ClearNewBranchName();
                Render();
            }
        }

        private async Task DeleteBranchAsync(GitBranch branch)
        {
            if (branch == null || !await CanActAsync()) return;

            if (branch.IsCurrent)
            {
                Log(T(TextId.CannotDeleteCurrentBranch), LogSeverity.Warning);
                return;
            }

            if (_deps.BranchProtection.IsProtected(branch.LocalName))
            {
                Log(T(TextId.ProtectedBranchNotDeletable, branch.LocalName), LogSeverity.Warning);
                return;
            }

            // Branch that only exists on the remote.
            if (branch.IsRemote)
            {
                if (!_view.Confirm(T(TextId.DeleteRemoteBranchTitle),
                        T(TextId.DeleteRemoteBranchMessage, branch.LocalName, _deps.Host.DisplayName)))
                    return;

                await ExecuteAsync(T(TextId.DeletingRemoteBranch), ct => _deps.Branches.DeleteRemoteBranchAsync(branch, ct));
                return;
            }

            // Local branch: also on the remote?
            var alsoRemote = false;
            if (branch.ExistsOnRemote)
            {
                var choice = _view.Choose(T(TextId.DeleteBranchTitle),
                    T(TextId.DeleteBranchAlsoRemote, branch.Name, _deps.Host.DisplayName, branch.RemoteBranchName),
                    primary: T(TextId.LocalAndRemote, _deps.Host.DisplayName),
                    alternative: T(TextId.LocalOnly));

                if (choice == DialogChoice.Cancel) return;
                alsoRemote = choice == DialogChoice.Primary;
            }
            else if (!_view.Confirm(T(TextId.DeleteBranchTitle), T(TextId.DeleteLocalBranchMessage, branch.Name)))
            {
                return;
            }

            await ExecuteAsync(T(TextId.DeletingBranch, branch.Name), async ct =>
            {
                // Would any commit be lost? It is safe if it is already in the current branch or, when only
                // the local copy is deleted, if it still exists on the remote.
                var safe = await _deps.Branches.IsMergedIntoAsync(branch, "HEAD", ct)
                           || (!alsoRemote && branch.ExistsOnRemote &&
                               await _deps.Branches.IsMergedIntoAsync(branch, branch.RemoteBranchName, ct));

                if (!safe && !_view.Confirm(T(TextId.UnmergedBranchTitle),
                        alsoRemote || !branch.ExistsOnRemote
                            ? T(TextId.UnmergedBranchMessage, branch.Name)
                            : T(TextId.UnmergedBranchMessageRemote, branch.Name, branch.RemoteBranchName)))
                    return OperationResult.Ok(T(TextId.DeletionCancelled));

                var local = await _deps.Branches.DeleteLocalBranchAsync(branch, ct);
                if (!local.Success || !alsoRemote) return local;

                var remote = await _deps.Branches.DeleteRemoteBranchAsync(branch, ct);
                return remote.Success
                    ? OperationResult.Ok($"{local.Message}\n{remote.Message}")
                    : OperationResult.Fail(T(TextId.RemoteDeleteFailedAfterLocal, local.Message, remote.Message));
            });
        }

        private async Task InitializeRepositoryAsync()
        {
            if (!await CanActAsync()) return;
            await ExecuteAsync(T(TextId.InitializingRepository), _deps.Initializer.InitializeAsync);
        }

        private async Task PublishRepositoryAsync(CreateRepositoryRequest rawRequest)
        {
            if (!await CanActAsync()) return;

            var request = new CreateRepositoryRequest(_deps.RepositoryNames.Sanitize(rawRequest.Name), rawRequest.Description, rawRequest.IsPrivate);
            if (request.Name != rawRequest.Name)
            {
                if (request.Name.Length > 0) Log(T(TextId.RepoNameAdjusted, request.Name), LogSeverity.Info);
                _view.ShowRepositoryName(request.Name);
                _repositoryNameInput = request.Name;
            }

            if (!_deps.Tokens.HasToken)
            {
                Log(T(TextId.SetUpToken, _deps.Host.DisplayName), LogSeverity.Error);
                return;
            }

            var validation = request.Validate(_deps.Texts);
            if (!validation.Success)
            {
                Log(validation.Message, LogSeverity.Error);
                return;
            }

            if (!_view.Confirm(T(TextId.PublishProjectTitle),
                    T(request.IsPrivate ? TextId.PublishPrivateMessage : TextId.PublishPublicMessage, request.Name, _deps.Host.DisplayName)))
            {
                Log(T(TextId.PublishingCancelled), LogSeverity.Info);
                return;
            }

            if (!SaveOpenWork()) return;

            Log(T(TextId.PublishingTo, request.Name, _deps.Host.DisplayName), LogSeverity.Info);
            var progress = new Progress<string>(step =>
            {
                if (_disposed) return;
                _view.SetBusy(true, step);
                _view.AppendLog(step, LogSeverity.Info);
            });

            await ExecuteAsync(T(TextId.Publishing), async ct => await _deps.Publish.ExecuteAsync(request, progress, ct));
        }

        private async Task SaveTokenAsync(string token)
        {
            if (!await CanActAsync()) return;

            if (string.IsNullOrWhiteSpace(token))
            {
                Log(T(TextId.TokenEmpty), LogSeverity.Warning);
                return;
            }

            _deps.Tokens.Save(token.Trim());
            ForgetRemoteSettings();
            await ExecuteAsync(T(TextId.VerifyingToken), AuthenticateAsync);
        }

        private async Task ClearTokenAsync()
        {
            if (!await CanActAsync()) return;
            _deps.Tokens.Clear();
            _accountName = null;
            ForgetRemoteSettings();
            Log(T(TextId.TokenRemoved), LogSeverity.Info);
            Render();
        }

        // ---------------------------------------------------------------- Remote repository settings

        private async Task LoadRemoteSettingsAsync()
        {
            if (!await CanActAsync()) return;
            await ExecuteAsync(T(TextId.LoadingRepoSettings, _deps.Host.DisplayName), LoadRemoteSettingsCoreAsync);
        }

        private async Task ChangeVisibilityAsync(bool makePrivate)
        {
            if (!await CanActAsync() || !RequireRemoteAdmin()) return;
            if (_remoteInfo.IsPrivate == makePrivate) return;

            var name = _remoteInfo.Repository.FullName;
            var confirmed = makePrivate
                ? _view.Confirm(T(TextId.MakePrivateTitle), T(TextId.MakePrivateMessage, name))
                : _view.Confirm(T(TextId.MakePublicTitle), T(TextId.MakePublicMessage, name));

            if (!confirmed)
            {
                Log(T(TextId.VisibilityChangeCancelled), LogSeverity.Info);
                Render(); // Puts the visibility dropdown back.
                return;
            }

            var repository = _remoteInfo.Repository;
            await ExecuteAsync(T(TextId.ChangingVisibility), async ct =>
            {
                var result = await _deps.RemoteSettings.SetVisibilityAsync(repository, makePrivate, ct);
                if (result.Success) await LoadRemoteSettingsCoreAsync(ct);
                return result;
            });
        }

        private async Task InviteCollaboratorAsync(string login, CollaboratorPermission permission)
        {
            if (!await CanActAsync() || !RequireRemoteAdmin()) return;

            if (string.IsNullOrWhiteSpace(login))
            {
                Log(T(TextId.TypeUsernameToInvite), LogSeverity.Warning);
                return;
            }

            var repository = _remoteInfo;
            var invited = await ExecuteAsync(T(TextId.Inviting, login.Trim()), async ct =>
            {
                var result = await _deps.Collaborators.InviteAsync(repository, login, permission, ct);
                if (result.Success) await LoadRemoteSettingsCoreAsync(ct);
                return result;
            });

            if (invited) _view.ClearCollaboratorInput();
        }

        private async Task RemoveCollaboratorAsync(RemoteCollaborator collaborator)
        {
            if (collaborator == null || !await CanActAsync() || !RequireRemoteAdmin()) return;

            if (collaborator.IsOwner)
            {
                Log(T(TextId.OwnerCannotBeRemoved), LogSeverity.Warning);
                return;
            }

            if (!_view.Confirm(T(TextId.RemoveCollaboratorTitle),
                    T(TextId.RemoveCollaboratorMessage, collaborator.Login, _remoteInfo.Repository.FullName)))
                return;

            var repository = _remoteInfo.Repository;
            await ExecuteAsync(T(TextId.RemovingCollaborator, collaborator.Login), async ct =>
            {
                var result = await _deps.Collaborators.RemoveCollaboratorAsync(repository, collaborator.Login, ct);
                if (result.Success) await LoadRemoteSettingsCoreAsync(ct);
                return result;
            });
        }

        private async Task CancelInvitationAsync(RemoteInvitation invitation)
        {
            if (invitation == null || !await CanActAsync() || !RequireRemoteAdmin()) return;

            if (!_view.Confirm(T(TextId.CancelInvitationTitle), T(TextId.CancelInvitationMessage, invitation.Login)))
                return;

            var repository = _remoteInfo.Repository;
            await ExecuteAsync(T(TextId.CancellingInvitation, invitation.Login), async ct =>
            {
                var result = await _deps.Collaborators.CancelInvitationAsync(repository, invitation, ct);
                if (result.Success) await LoadRemoteSettingsCoreAsync(ct);
                return result;
            });
        }

        /// <summary>Loads repo info and, if the user is an admin, its collaborators and invitations.</summary>
        private async Task<OperationResult> LoadRemoteSettingsCoreAsync(CancellationToken ct)
        {
            var reason = GetRemoteSettingsUnavailableReason(out var repository);
            if (reason != null) return OperationResult.Fail(reason);

            _remoteLoadedFor = repository;
            _collaborators = Array.Empty<RemoteCollaborator>();
            _invitations = Array.Empty<RemoteInvitation>();

            var info = await _deps.RemoteSettings.GetInfoAsync(repository, ct);
            if (!info.Success)
            {
                _remoteInfo = null;
                _remoteError = info.Message;
                return OperationResult.Fail(info.Message);
            }

            _remoteInfo = info.Value;
            _remoteError = null;
            if (!_remoteInfo.CanAdminister) return OperationResult.Ok();

            var collaborators = await _deps.Collaborators.GetCollaboratorsAsync(_remoteInfo, ct);
            if (collaborators.Success) _collaborators = collaborators.Value;
            else _remoteError = collaborators.Message;

            var invitations = await _deps.Collaborators.GetInvitationsAsync(repository, ct);
            if (invitations.Success) _invitations = invitations.Value;
            else _remoteError = _remoteError ?? invitations.Message;

            return _remoteError == null ? OperationResult.Ok() : OperationResult.Fail(_remoteError);
        }

        /// <summary>Null if the remote settings can be used; otherwise the reason why not.</summary>
        private string GetRemoteSettingsUnavailableReason(out RemoteRepositoryRef repository)
        {
            repository = null;
            if (!_status.HasRemote)
                return T(TextId.RepoNotOnHostYet, _deps.Host.DisplayName);
            if (!_deps.RemoteLocator.TryParse(_status.RemoteUrl, out repository))
                return T(TextId.OriginNotOnHost, _deps.Host.DisplayName);
            if (!_deps.Tokens.HasToken)
                return T(TextId.AddTokenToManage, _deps.Host.DisplayName);
            return null;
        }

        private RemoteSettingsViewState BuildRemoteSettingsState()
        {
            if (!_status.IsRepository) return RemoteSettingsViewState.Hidden;

            var reason = GetRemoteSettingsUnavailableReason(out var repository);
            if (reason != null) return new RemoteSettingsViewState(RemoteSettingsStatus.Unavailable, reason);

            // Loaded data belongs to another repository (e.g. the remote changed): reload.
            if (!repository.SameAs(_remoteLoadedFor))
                return new RemoteSettingsViewState(RemoteSettingsStatus.NotLoaded, null);

            if (_remoteInfo == null)
                return new RemoteSettingsViewState(RemoteSettingsStatus.NotLoaded, _remoteError);

            return new RemoteSettingsViewState(RemoteSettingsStatus.Loaded, _remoteError, _remoteInfo, _collaborators, _invitations);
        }

        private bool RequireRemoteAdmin()
        {
            if (_remoteInfo == null)
            {
                Log(T(TextId.LoadRepoSettingsFirst, _deps.Host.DisplayName), LogSeverity.Warning);
                return false;
            }

            if (_remoteInfo.CanAdminister) return true;

            Log(T(TextId.NotAdmin, _remoteInfo.Repository.FullName), LogSeverity.Warning);
            Render();
            return false;
        }

        private void ForgetRemoteSettings()
        {
            _remoteLoadedFor = null;
            _remoteInfo = null;
            _remoteError = null;
            _collaborators = Array.Empty<RemoteCollaborator>();
            _invitations = Array.Empty<RemoteInvitation>();
        }

        // ---------------------------------------------------------------- Infrastructure

        private async Task<OperationResult> AuthenticateAsync(CancellationToken ct)
        {
            var result = await _deps.Host.AuthenticateAsync(ct);
            _accountName = result.Success ? result.Value.Login : null;
            return result;
        }

        /// <summary>
        /// Waits for a background refresh to finish (so the click is not lost) and checks that no
        /// other user operation is running. Never drops an action without telling the user.
        /// </summary>
        private async Task<bool> CanActAsync()
        {
            if (_disposed) return false;

            if (!_backgroundRefresh.IsCompleted)
            {
                try { await _backgroundRefresh; }
                catch (Exception) { /* The error is already logged by Run(). */ }
            }

            if (_isBusy)
            {
                Log(T(TextId.OperationInProgress), LogSeverity.Warning);
                return false;
            }

            return !_disposed;
        }

        private bool SaveOpenWork()
        {
            if (_deps.Assets.SaveOpenWork()) return true;
            Log(T(TextId.ScenesNotSaved), LogSeverity.Warning);
            return false;
        }

        /// <summary>Entry point for every event: any exception ends up in the log.</summary>
        private async void Run(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (OperationCanceledException)
            {
                Log(T(TextId.OperationCancelled), LogSeverity.Warning);
            }
            catch (Exception exception)
            {
                Log(T(TextId.UnexpectedError, exception.GetType().Name, exception.Message), LogSeverity.Error);
            }
        }

        /// <summary>
        /// Common template for every operation: blocks the UI, allows cancelling, logs the
        /// result and reloads the state. Returns true if the operation succeeded.
        /// </summary>
        private async Task<bool> ExecuteAsync(string busyMessage, Func<CancellationToken, Task<OperationResult>> operation, bool touchesWorkingTree = false)
        {
            if (_disposed) return false;

            if (_isBusy)
            {
                Log(T(TextId.OperationInProgress), LogSeverity.Warning);
                return false;
            }

            _isBusy = true;
            _cancellation = new CancellationTokenSource();
            _view.SetBusy(true, busyMessage);
            if (touchesWorkingTree) _deps.Assets.SuspendAutoRefresh();

            var succeeded = operation == null;
            try
            {
                if (operation != null)
                {
                    var result = await operation(_cancellation.Token);
                    succeeded = result.Success;
                    Log(result.Message, result.Success ? LogSeverity.Success : LogSeverity.Error);
                }

                await LoadStateAsync(_cancellation.Token);
            }
            catch (OperationCanceledException)
            {
                Log(T(TextId.OperationCancelled), LogSeverity.Warning);
            }
            catch (Exception exception)
            {
                succeeded = false;
                Log(T(TextId.UnexpectedError, exception.GetType().Name, exception.Message), LogSeverity.Error);
            }
            finally
            {
                // Always refresh: a pull with conflicts also changes files.
                if (touchesWorkingTree) _deps.Assets.ResumeAutoRefresh(refreshNow: true);

                _cancellation.Dispose();
                _cancellation = null;
                _isBusy = false;

                if (!_disposed)
                {
                    _view.SetBusy(false, null);
                    Render();
                }
            }

            return succeeded;
        }

        private async Task LoadStateAsync(CancellationToken ct)
        {
            var status = await _deps.Inspector.InspectAsync(ct);
            IReadOnlyList<GitBranch> branches = Array.Empty<GitBranch>();
            string pushBlockedReason = null;

            if (status.IsRepository)
            {
                var result = await _deps.Branches.GetBranchesAsync(ct);
                if (result.Success) branches = result.Value;

                var guard = await _deps.PushGuard.CheckAsync(status, ct);
                if (!guard.Success) pushBlockedReason = guard.Message;
            }

            _status = status;
            _branchList = branches;
            _pushBlockedReason = pushBlockedReason;
        }

        private void Render()
        {
            if (_disposed) return;

            _view.Render(new QuickGitViewState
            {
                Status = _status,
                Branches = _branchList,
                DeletableBranches = _branchList
                    .Where(b => !b.IsCurrent && !_deps.BranchProtection.IsProtected(b.LocalName))
                    .ToList(),
                IsCurrentBranchProtected = _deps.BranchProtection.IsProtected(_status.CurrentBranch),
                PushBlockedReason = _pushBlockedReason,
                HasCompileErrors = _deps.Health.HasCompileErrors,
                RepositoryPreview = BuildRepositoryPreview(),
                BranchPreview = BuildBranchPreview(),
                RemoteSettings = BuildRemoteSettingsState(),
                HasToken = _deps.Tokens.HasToken,
                AccountName = _accountName,
                HostName = _deps.Host.DisplayName,
                TokenCreationUrl = _deps.Host.TokenCreationUrl,
                Texts = _deps.Texts,
                DefaultRepositoryName = _deps.RepositoryNames.Sanitize(_deps.Project.Name)
            });
        }


        private NamePreview BuildRepositoryPreview()
        {
            var raw = _repositoryNameInput ?? _deps.Project.Name;
            var name = _deps.RepositoryNames.Sanitize(raw);
            if (name.Length == 0)
                return NamePreview.Invalid(T(TextId.PreviewRepoNameInvalid));

            var owner = _accountName ?? T(TextId.YourUsername);
            var note = name != raw.Trim() ? T(TextId.PreviewRepoAdjusted, name) : null;
            return NamePreview.Valid(T(TextId.PreviewWillAppearAs, _deps.Host.DisplayName), $"{owner} / {name}",
                _deps.Host.BuildRepositoryUrl(owner, name), note);
        }

        private NamePreview BuildBranchPreview()
        {
            if (string.IsNullOrWhiteSpace(_branchNameInput)) return null;

            var name = _deps.BranchNames.Sanitize(_branchNameInput);
            if (name.Length == 0)
                return NamePreview.Invalid(T(TextId.PreviewBranchInvalid));

            var notes = new List<string>();
            if (name != _branchNameInput.Trim()) notes.Add(T(TextId.PreviewBranchAdjusted, name));
            if (_branchList.Any(b => b.LocalName == name)) notes.Add(T(TextId.PreviewBranchExists));

            if (!_status.HasRemote)
            {
                notes.Add(T(TextId.PreviewLocalBranch, _deps.Host.DisplayName));
                return NamePreview.Valid(T(TextId.PreviewBranchHeading), name, null, string.Join(" ", notes));
            }

            notes.Add(T(TextId.PreviewAfterFirstPush, _deps.Host.DisplayName));
            var repositoryUrl = RemoteUrlFormatter.ToWebUrl(_status.RemoteUrl);
            return NamePreview.Valid(T(TextId.PreviewWillAppearAs, _deps.Host.DisplayName), name,
                _deps.Host.BuildBranchUrl(repositoryUrl, name), string.Join(" ", notes));
        }

        private bool RequireRemote()
        {
            if (_status.HasRemote) return true;
            Log(T(TextId.NoOriginRemote), LogSeverity.Warning);
            return false;
        }

        private string T(TextId id, params object[] args) => _deps.Texts.Get(id, args);

        private void Log(string message, LogSeverity severity)
        {
            if (_disposed || string.IsNullOrWhiteSpace(message)) return;
            _view.AppendLog(message, severity);
        }
    }
}
