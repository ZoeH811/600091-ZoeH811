namespace FitnessPlanner.App.Services.Interfaces;

/// <summary>
/// Defines navigation decisions following successful authentication or authentication session restoration.
/// </summary>
public interface IAuthenticationNavigationCoordinator
{
    Task NavigateAuthenticatedUserAsync();
}