namespace BackendProject.Authentication.OAuth;

public class GitHubOAuthService
{
    public Task<string> GetProviderNameAsync() => Task.FromResult("github");
}

