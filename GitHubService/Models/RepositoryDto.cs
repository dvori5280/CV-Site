using System;
using System.Collections.Generic;

namespace GitHubIntegration.Models
{
    public class RepositoryDto
    {
        public string Name { get; set; } = string.Empty;

        public List<string> Languages { get; set; } = new();

        public DateTimeOffset? LastCommitDate { get; set; }

        public int StarsCount { get; set; }

        public int PullRequestsCount { get; set; }

        public string? Homepage { get; set; }
    }
}