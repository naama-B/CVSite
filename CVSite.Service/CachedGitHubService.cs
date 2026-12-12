using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _gitHubService;
        private readonly IMemoryCache _memoryCache;
        private const string PortfolioCacheKey = "Portfolio";
        private const string FetchTimeCacheKey = "PortfolioFetchTime";

        public CachedGitHubService(IGitHubService gitHubService, IMemoryCache memoryCache)
        {
            _gitHubService = gitHubService;
            _memoryCache = memoryCache;
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            // מתי הייתה הפעולה האחרונה של המשתמש ב-GitHub
            var lastActivity = await _gitHubService.GetLastUserActivity();

            // אם יש מידע ב-Cache, ולא הייתה פעולה מאז ששלפנו אותו - מחזירים מה-Cache
            if (_memoryCache.TryGetValue(PortfolioCacheKey, out List<RepositoryInfo>? portfolio) && portfolio != null
                && _memoryCache.TryGetValue(FetchTimeCacheKey, out DateTimeOffset fetchTime)
                && (lastActivity == null || lastActivity <= fetchTime))
            {
                return portfolio;
            }

            // אחרת - שולפים מחדש ושומרים ב-Cache יחד עם זמן השליפה
            var now = DateTimeOffset.UtcNow;
            portfolio = await _gitHubService.GetPortfolio();
            _memoryCache.Set(PortfolioCacheKey, portfolio);
            _memoryCache.Set(FetchTimeCacheKey, now);

            return portfolio;
        }

        public Task<List<RepositorySearchResult>> SearchRepositories(string? repoName, string? language, string? userName)
        {
            return _gitHubService.SearchRepositories(repoName, language, userName);
        }

        public Task<DateTimeOffset?> GetLastUserActivity()
        {
            return _gitHubService.GetLastUserActivity();
        }
    }
}