using Microsoft.Extensions.Caching.Memory;
using GitHubIntegration.Models;
using Octokit;

namespace GitHubIntegration.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(
            IGitHubService innerService,
            IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        public async Task<List<RepositoryDto>> GetPortfolio()
        {
            const string cacheKey = "Portfolio";
            const string timeKey = "PortfolioLastFetchTime";

            if (_cache.TryGetValue(cacheKey, out List<RepositoryDto>? portfolio)
                && portfolio != null
                && _cache.TryGetValue(timeKey, out DateTimeOffset lastFetchTime))
            {
                var lastActivity = await _innerService.GetLastActivityDate();
                Console.WriteLine($"Last activity: {lastActivity}");
                Console.WriteLine($"Last fetch time: {lastFetchTime}");

                if (lastActivity == null || lastActivity <= lastFetchTime)
                {
                    Console.WriteLine("Data from Cache");
                    return portfolio;
                }

                Console.WriteLine("New GitHub activity detected");

                _cache.Remove(cacheKey);
                _cache.Remove(timeKey);
            }

            var fetchTime = DateTimeOffset.UtcNow;

            Console.WriteLine("Data from GitHub");

            portfolio = await _innerService.GetPortfolio();

            _cache.Set(cacheKey, portfolio);
            _cache.Set(timeKey, fetchTime);

            return portfolio;
        }

        public async Task<List<Repository>> SearchRepositories(
    string? repositoryName = null,
    string? language = null,
    string? userName = null)
        {
            return await _innerService.SearchRepositories(
                repositoryName, language, userName);
        }

        public async Task<DateTimeOffset?> GetLastActivityDate()
        {
            return await _innerService.GetLastActivityDate();
        }
    }
}