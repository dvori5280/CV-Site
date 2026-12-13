using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GitHubIntegration.Models;

using Microsoft.Extensions.Options;

namespace GitHubIntegration.Services
{
    using Octokit;

    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _userName;
        private readonly GitHubClient _publicClient;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _userName = options.Value.UserName;

            _client = new GitHubClient(
                new ProductHeaderValue("my-github-app"))
            {
                Credentials = new Credentials(options.Value.Token)
            };
            _publicClient = new GitHubClient(
                new ProductHeaderValue("my-github-app"));
        }

       
        public async Task<List<RepositoryDto>> GetPortfolio()
        {
            var repositories =
                await _client.Repository.GetAllForCurrent();

            var portfolio = new List<RepositoryDto>();

            foreach (var repo in repositories)
            {
                var languages =
                    await _client.Repository.GetAllLanguages(repo.Id);

                DateTimeOffset? lastCommitDate = null;

                try
                {
                    var commits = await _client.Repository.Commit.GetAll(
                        repo.Id,
                        new ApiOptions
                        {
                            PageSize = 1,
                            PageCount = 1
                        });

                    lastCommitDate =
                        commits.FirstOrDefault()?.Commit.Committer.Date;
                }
                catch (ApiException ex) when (
                    ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    // Repository has no commits
                }

                var pullRequests =
                    await _client.PullRequest.GetAllForRepository(
                        repo.Id,
                        new PullRequestRequest
                        {
                            State = ItemStateFilter.All
                        });

                portfolio.Add(new RepositoryDto
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommitDate = lastCommitDate,
                    StarsCount = repo.StargazersCount,
                    PullRequestsCount = pullRequests.Count,
                    Homepage = repo.Homepage
                });
            }

            return portfolio;
        }

        public async Task<List<Repository>> SearchRepositories(
    string? repositoryName = null,
    string? language = null,
    string? userName = null)
        {
            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(repositoryName))
            {
                query.Add($"{repositoryName} in:name");
            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                query.Add($"language:\"{language}\"");
            }

            if (!string.IsNullOrWhiteSpace(userName))
            {
                query.Add($"user:{userName}");
            }

            query.Add("is:public");

            var request = new SearchRepositoriesRequest(
                string.Join(" ", query));

            var result = await _publicClient.Search.SearchRepo(request);

            return result.Items.ToList();
        }


        public async Task<DateTimeOffset?> GetLastActivityDate()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _userName,
                new ApiOptions
                {
                    PageSize = 1,
                    PageCount = 1
                });

            return events.FirstOrDefault()?.CreatedAt;
        }
    }
}
