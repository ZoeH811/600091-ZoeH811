using FitnessPlanner.Core.Models;

namespace FitnessPlanner.Core.Interfaces;

/// <summary>
/// Defines the authentication operations required by the application independantly of the underlying authentication provider.
/// </summary>
public interface IAuthenticationService
{
    Task<AuthenticationResult> RegisterAsync(string email, string password);

    Task<AuthenticationResult> LoginAsync(string email, string password);

    Task LogoutAsync();

    Task<AuthenticatedUser?> GetCurrentUserAsync();
}