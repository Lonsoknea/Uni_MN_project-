using Microsoft.AspNetCore.Authentication;

namespace BackendProject.Authentication.OAuth;

public class GoogleOAuthService
{
    // Integration point: rely on AddAuthentication().AddOAuth("Google", ...).
    // This service can be used post-auth for user provisioning.
    public Task<string> GetProviderNameAsync() => Task.FromResult("google");

    public async Task HandleOAuthCallbackAsync() => await Task.CompletedTask;
}

