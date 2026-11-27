using FitnessPlanner.Core.Models;

namespace FitnessPlanner.Core.Interfaces;

/// <summary>
/// Defines the application-level operations required to manage user profiles and fitness preferences.
/// </summary>
public interface IUserProfileService
{
    Task<UserProfile?> GetProfileAsync(string userId);

    Task SaveProfileAsync(UserProfile profile);
}
