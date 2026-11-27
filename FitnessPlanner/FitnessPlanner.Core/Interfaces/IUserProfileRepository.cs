
using FitnessPlanner.Core.Models;

namespace FitnessPlanner.Core.Interfaces;

/// <summary>
/// Defines the data persistence operations required to manage user profile information.
/// </summary>
public interface IUserProfileRepository
{
    Task<UserProfile?> GetProfileAsync(string userId);

    Task<int> SaveProfileAsync(UserProfile profile);
}
