using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Git;
using QuickGit.Localization;
using QuickGit.Unity;

namespace QuickGit.UseCases
{
    public interface ICreateCommitUseCase
    {
        Task<OperationResult> ExecuteAsync(CommitMessage message, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Creates the commit. If the project has compile errors it is still allowed (you may want to save
    /// work in progress on your branch), but it is marked so it cannot be pushed to a protected branch.
    /// </summary>
    public sealed class CreateCommitUseCase : ICreateCommitUseCase
    {
        private readonly IGitCommitService _commits;
        private readonly IProjectHealthChecker _health;
        private readonly ILocalizer _t;

        public CreateCommitUseCase(IGitCommitService commits, IProjectHealthChecker health, ILocalizer texts = null)
        {
            _t = Localizer.OrDefault(texts);
            _commits = commits;
            _health = health;
        }

        public async Task<OperationResult> ExecuteAsync(CommitMessage message, CancellationToken ct)
        {
            // Read before any await: the Unity API can only be used on the main thread.
            var hasErrors = _health.HasCompileErrors;
            if (hasErrors) message = message.WithTrailer(CompileErrorMarker.Key, CompileErrorMarker.Value);

            var result = await _commits.CommitAllAsync(message, ct);
            if (!result.Success || !hasErrors) return result;

            return OperationResult.Ok(result.Message +
                "\n" + _t.Get(TextId.CommitMarkedWithErrors));
        }
    }
}
