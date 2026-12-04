using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Localization;

namespace QuickGit.Git
{
    /// <summary>Network operations with the remote: fetch, pull and push.</summary>
    public sealed class GitSyncService : IGitSyncService
    {
        private const string Remote = "origin";
        private readonly IGitCommandExecutor _git;
        private readonly ILocalizer _t;

        public GitSyncService(IGitCommandExecutor git, ILocalizer texts = null)
        {
            _git = git;
            _t = Localizer.OrDefault(texts);
        }

        public async Task<OperationResult> FetchAsync(CancellationToken ct)
        {
            var result = await _git.RunWithAuthAsync(ct, "fetch", "--prune", Remote);
            return GitOutput.ToResult(result, _t.Get(TextId.FetchCompleted), _t.Get(TextId.FetchFailed));
        }

        public async Task<OperationResult> PullAsync(PullStrategy strategy, CancellationToken ct)
        {
            var result = await _git.RunWithAuthAsync(ct, "pull", ToFlag(strategy));
            var message = string.IsNullOrWhiteSpace(result.Output) ? _t.Get(TextId.PullCompleted) : _t.Get(TextId.PullCompletedWithOutput, result.Output);
            return GitOutput.ToResult(result, message, _t.Get(TextId.PullFailed));
        }

        public async Task<OperationResult> PushAsync(string branch, bool setUpstream, CancellationToken ct)
        {
            var result = setUpstream
                ? await _git.RunWithAuthAsync(ct, "push", "--set-upstream", Remote, branch)
                : await _git.RunWithAuthAsync(ct, "push");

            return GitOutput.ToResult(result, _t.Get(TextId.PushCompleted, branch), _t.Get(TextId.PushFailed));
        }

        private static string ToFlag(PullStrategy strategy)
        {
            switch (strategy)
            {
                case PullStrategy.Rebase: return "--rebase";
                case PullStrategy.Merge: return "--no-rebase";
                default: return "--ff-only";
            }
        }
    }
}
