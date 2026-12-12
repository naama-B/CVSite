using Microsoft.Extensions.Options;
using Octokit;

namespace CVSite.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubIntegrationOptions _options;

        public GitHubService(IOptions<GitHubIntegrationOptions> options)
        {
            _options = options.Value;
            _client = new GitHubClient(new ProductHeaderValue("my-github-app"))
            {
                Credentials = new Credentials(_options.GitHubToken)
            };
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            // כל ה-repositories של המשתמש
            var repos = await _client.Repository.GetAllForUser(_options.GitHubUserName);

            var result = new List<RepositoryInfo>();
            foreach (var repo in repos)
            {
                // שפות הפיתוח של ה-repository
                var languages = await _client.Repository.GetAllLanguages(repo.Id);

                // כל ה-pull requests (פתוחים וסגורים)
                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    repo.Id, new PullRequestRequest { State = ItemStateFilter.All });

                result.Add(new RepositoryInfo
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = repo.PushedAt,
                    Stars = repo.StargazersCount,
                    PullRequests = pullRequests.Count,
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = repo.Homepage
                });
            }
            return result;
        }

        public async Task<List<RepositorySearchResult>> SearchRepositories(string? repoName, string? language, string? userName)
        {
            // אם יש שם - מחפשים לפיו, אחרת חיפוש בלי מילת חיפוש
            var request = string.IsNullOrWhiteSpace(repoName)
                ? new SearchRepositoriesRequest()
                : new SearchRepositoriesRequest(repoName);

            // סינון לפי שפה (למשל CSharp, JavaScript, Python)
            if (!string.IsNullOrWhiteSpace(language) && Enum.TryParse<Language>(language, true, out var lang))
                request.Language = lang;

            // סינון לפי שם משתמש
            if (!string.IsNullOrWhiteSpace(userName))
                request.User = userName;

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(r => new RepositorySearchResult
            {
                Name = r.Name,
                Owner = r.Owner.Login,
                Language = r.Language,
                Stars = r.StargazersCount,
                HtmlUrl = r.HtmlUrl
            }).ToList();
        }
          public async Task<DateTimeOffset?> GetLastUserActivity()
        {
            // הפעולה האחרונה של המשתמש ב-GitHub (הרשימה ממוינת מהחדש לישן)
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _options.GitHubUserName, new ApiOptions { PageSize = 1, PageCount = 1 });

            return events.FirstOrDefault()?.CreatedAt;
        }
  }
}