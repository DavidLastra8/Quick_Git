using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using QuickGit.Core;
using QuickGit.Hosting;
using QuickGit.Localization;
using UnityEngine;

namespace QuickGit.GitHub
{
    /// <summary>Reads repository details and changes its visibility.</summary>
    public sealed class GitHubRepositorySettings : IRemoteRepositorySettings
    {
        private static readonly HttpMethod Patch = new HttpMethod("PATCH");
        private readonly GitHubApiClient _api;
        private readonly ILocalizer _t;

        public GitHubRepositorySettings(GitHubApiClient api, ILocalizer texts = null)
        {
            _api = api;
            _t = Localizer.OrDefault(texts);
        }

        public async Task<OperationResult<RemoteRepositoryInfo>> GetInfoAsync(RemoteRepositoryRef repository, CancellationToken ct)
        {
            if (!_api.HasToken) return OperationResult<RemoteRepositoryInfo>.Fail(_t.Get(TextId.NoGitHubToken));

            var response = await _api.SendAsync(HttpMethod.Get, RepoPath(repository), null, ct);
            if (!response.IsSuccess)
                return OperationResult<RemoteRepositoryInfo>.Fail(_api.DescribeError(response,
                    _t.Get(TextId.RepoNotFoundOrNoAccess, repository.FullName)));

            var dto = JsonUtility.FromJson<GitHubRepositoryDetailsDto>(response.Body);
            var info = new RemoteRepositoryInfo(
                repository,
                dto.html_url,
                dto.@private,
                canAdminister: dto.permissions != null && dto.permissions.admin,
                isOrganization: dto.owner != null && dto.owner.type == "Organization");

            return OperationResult<RemoteRepositoryInfo>.Ok(info);
        }

        public async Task<OperationResult> SetVisibilityAsync(RemoteRepositoryRef repository, bool makePrivate, CancellationToken ct)
        {
            if (!_api.HasToken) return OperationResult.Fail(_t.Get(TextId.NoGitHubToken));

            var body = JsonUtility.ToJson(new GitHubVisibilityBody { @private = makePrivate });
            var response = await _api.SendAsync(Patch, RepoPath(repository), body, ct);
            if (!response.IsSuccess) return OperationResult.Fail(_api.DescribeError(response));

            return OperationResult.Ok(_t.Get(makePrivate ? TextId.RepoNowPrivate : TextId.RepoNowPublic, repository.FullName));
        }

        internal static string RepoPath(RemoteRepositoryRef repository) =>
            $"/repos/{System.Uri.EscapeDataString(repository.Owner)}/{System.Uri.EscapeDataString(repository.Name)}";
    }
}
