using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GitHubIntegration.Models;

namespace GitHubIntegration.Services
{
    using Octokit;

    public interface IGitHubService
    {
       

        Task<List<RepositoryDto>> GetPortfolio();

        Task<List<Repository>> SearchRepositories(
            string? repositoryName = null,
            string? language = null,
            string? userName = null);

        Task<DateTimeOffset?> GetLastActivityDate();
    }


}

