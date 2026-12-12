using CVSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
        {
            return await _gitHubService.GetPortfolio();
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<RepositorySearchResult>>> SearchRepositories(
            string? repoName, string? language, string? userName)
        {
            return await _gitHubService.SearchRepositories(repoName, language, userName);
        }
    }
}