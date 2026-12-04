using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Localization;

namespace QuickGit.Git
{
    public sealed class GitRemoteService : IGitRemoteService
    {
        private readonly IGitCommandExecutor _git;
        private readonly ILocalizer _t;

        public GitRemoteService(IGitCommandExecutor git, ILocalizer texts = null)
        {
            _git = git;
            _t = Localizer.OrDefault(texts);
        }

        public async Task<OperationResult> SetRemoteAsync(string name, string url, CancellationToken ct)
        {
            var exists = await _git.RunAsync(ct, "remote", "get-url", name);
            var result = exists.Success
                ? await _git.RunAsync(ct, "remote", "set-url", name, url)
                : await _git.RunAsync(ct, "remote", "add", name, url);

            return GitOutput.ToResult(result, _t.Get(TextId.RemoteConfigured, name, url), _t.Get(TextId.CouldNotConfigureRemote, name));
        }
    }
}
