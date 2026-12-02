using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Localization;

namespace QuickGit.Git
{
    public sealed class GitCommitService : IGitCommitService
    {
        private readonly IGitCommandExecutor _git;
        private readonly ILocalizer _t;

        public GitCommitService(IGitCommandExecutor git, ILocalizer texts = null)
        {
            _git = git;
            _t = Localizer.OrDefault(texts);
        }

        public async Task<OperationResult> CommitAllAsync(CommitMessage message, CancellationToken ct)
        {
            var validation = message.Validate(_t);
            if (!validation.Success) return validation;

            var add = await _git.RunAsync(ct, "add", "--all");
            if (!add.Success) return GitOutput.ToResult(add, null, _t.Get(TextId.CouldNotStage));

            // Exit code 0 = nothing is staged.
            var staged = await _git.RunAsync(ct, "diff", "--cached", "--quiet");
            if (staged.Success) return OperationResult.Fail(_t.Get(TextId.NoChangesToCommit));

            // Each -m is a paragraph: title, description and, last, the trailers.
            var arguments = new List<string> { "commit", "-m", message.Title };
            if (message.HasDescription) arguments.AddRange(new[] { "-m", message.Description });
            if (message.Trailers.Count > 0) arguments.AddRange(new[] { "-m", string.Join("\n", message.Trailers) });

            var commit = await _git.RunAsync(ct, arguments.ToArray());

            if (commit.Success) return OperationResult.Ok(_t.Get(TextId.CommitCreated, message.Title));

            if (commit.BestMessage.Contains("user.email") || commit.BestMessage.Contains("Please tell me who you are"))
                return OperationResult.Fail(_t.Get(TextId.GitIdentityMissing));

            return GitOutput.ToResult(commit, null, _t.Get(TextId.CouldNotCreateCommit));
        }
    }
}
