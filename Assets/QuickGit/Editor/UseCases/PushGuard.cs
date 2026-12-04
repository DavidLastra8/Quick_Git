using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Git;
using QuickGit.Localization;
using QuickGit.Unity;

namespace QuickGit.UseCases
{
    public interface IPushGuard
    {
        /// <summary>Ok if the current branch can be pushed; Fail with the reason otherwise.</summary>
        Task<OperationResult> CheckAsync(RepositoryStatus status, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Rule: nothing with compile errors is pushed to a protected branch (main/master),
    /// neither if the project has them now nor if the last commit was made with errors.
    /// On every other branch, pushing is always allowed.
    /// </summary>
    public sealed class PushGuard : IPushGuard
    {
        private readonly IBranchProtectionPolicy _policy;
        private readonly IProjectHealthChecker _health;
        private readonly IGitCommitReader _commits;
        private readonly ILocalizer _t;

        public PushGuard(IBranchProtectionPolicy policy, IProjectHealthChecker health, IGitCommitReader commits, ILocalizer texts = null)
        {
            _t = Localizer.OrDefault(texts);
            _policy = policy;
            _health = health;
            _commits = commits;
        }

        public async Task<OperationResult> CheckAsync(RepositoryStatus status, CancellationToken ct)
        {
            var branch = status.CurrentBranch;
            if (!_policy.IsProtected(branch)) return OperationResult.Ok();

            if (_health.HasCompileErrors)
                return OperationResult.Fail(
                    _t.Get(TextId.PushBlockedCompileErrors, branch));

            if (!status.HasCommits) return OperationResult.Ok();

            var head = await _commits.GetFullMessageAsync("HEAD", ct);
            if (head.Success && CompileErrorMarker.IsPresentIn(head.Value))
                return OperationResult.Fail(
                    _t.Get(TextId.PushBlockedLastCommit, branch));

            return OperationResult.Ok();
        }
    }
}
