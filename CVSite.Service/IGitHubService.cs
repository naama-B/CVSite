namespace CVSite.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolio();
        Task<List<RepositorySearchResult>> SearchRepositories(string? repoName, string? language, string? userName);
        Task<DateTimeOffset?> GetLastUserActivity();
    }
}