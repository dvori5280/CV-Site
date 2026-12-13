using Microsoft.AspNetCore.Mvc;
using GitHubIntegration;
using GitHubIntegration.Services;

namespace GitHubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("GetPortfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _gitHubService.GetPortfolio();

            return Ok(result);
        }

        [HttpGet("SearchRepositories")]
        public async Task<IActionResult> SearchRepositories(
            string? repositoryName = null,
            string? language = null,
            string? userName = null)
        {
            var result = await _gitHubService.SearchRepositories(
                repositoryName, language, userName);

            return Ok(result);
        }
    }
}