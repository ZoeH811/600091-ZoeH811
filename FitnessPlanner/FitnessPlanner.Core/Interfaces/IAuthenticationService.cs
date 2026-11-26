using FitnessPlanner.Core.Models;

namespace FitnessPlanner.Core.Interfaces;

public interface IAuthenticationService
{
    Task<AuthenticationResult> RegisterAsync(
        string email,
        string password);

    Task<AuthenticationResult> LoginAsync(
        string email,
        string password);

    Task LogoutAsync();

    Task<AuthenticatedUser?> GetCurrentUserAsync();
}