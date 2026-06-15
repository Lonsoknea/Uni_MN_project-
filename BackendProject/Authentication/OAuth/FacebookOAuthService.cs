namespace BackendProject.Authentication.OAuth;

public class FacebookOAuthService
{
    public Task<string> GetProviderNameAsync() => Task.FromResult("facebook");
}

