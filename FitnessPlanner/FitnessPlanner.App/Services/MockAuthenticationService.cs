using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;

namespace FitnessPlanner.App.Services;

/// <summary>
/// Provides a temporary in memory implementation of the authentication service for development and testing purposes ONLY.
/// </summary>
public class MockAuthenticationService : IAuthenticationService
{
    private const string DemoPassword = "DemoPassword123!";

    private readonly Dictionary<string, AuthenticatedUser> users = new(StringComparer.OrdinalIgnoreCase);

    private AuthenticatedUser? currentUser;

    public MockAuthenticationService()
    {
        var demoUser = new AuthenticatedUser
        {
            UserId = "demo-user-001",
            Email = "demo@example.com"
        };

        users.Add(demoUser.Email, demoUser);
    }

    public Task<AuthenticationResult> RegisterAsync(string email, string password)
    {
        email = email.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            return Task.FromResult(
                AuthenticationResult.Failure(
                    "An email address is required."));
        }

        if (password != DemoPassword)
        {
            return Task.FromResult(
                AuthenticationResult.Failure(
                    "Use the demonstration password."));
        }

        if (users.ContainsKey(email))
        {
            return Task.FromResult(
                AuthenticationResult.Failure(
                    "An account with this email already exists."));
        }

        var user = new AuthenticatedUser
        {
            UserId = Guid.NewGuid().ToString(),
            Email = email
        };

        users.Add(email, user);

        currentUser = user;

        return Task.FromResult(AuthenticationResult.Success(user));
    }

    public Task<AuthenticationResult> LoginAsync(string email, string password)
    {
        email = email.Trim();

        if (!users.TryGetValue(email, out var user) || password != DemoPassword)
        {
            return Task.FromResult(
                AuthenticationResult.Failure(
                    "Invalid email or password."));
        }

        currentUser = user;

        return Task.FromResult(AuthenticationResult.Success(user));
    }

    public Task LogoutAsync()
    {
        currentUser = null;

        return Task.CompletedTask;
    }

    public Task<AuthenticatedUser?> GetCurrentUserAsync()
    {
        return Task.FromResult(currentUser);
    }
}