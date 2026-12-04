using FitnessPlanner.Core.Constants;
using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;

namespace FitnessPlanner.Core.Services;

/// <summary>
/// Provides application level functionality for managing user profiles and fitness preferences.
/// </summary>
public class UserProfileService : IUserProfileService
{
    private readonly IUserProfileRepository profileRepository;

    public UserProfileService(IUserProfileRepository profileRepository)
    {
        this.profileRepository = profileRepository;
    }

    public async Task<UserProfile?> GetProfileAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("A valid user ID is required.", nameof(userId));
        }

        return await profileRepository.GetProfileAsync(userId);
    }

    public async Task SaveProfileAsync(UserProfile profile)
    {
        ValidateProfile(profile);

        await profileRepository.SaveProfileAsync(profile);
    }

    private static void ValidateProfile(UserProfile profile)
    {
        if (profile is null)
        {
            throw new ArgumentNullException(nameof(profile));
        }

        if (string.IsNullOrWhiteSpace(profile.UserId))
        {
            throw new ArgumentException("A profile must be associated with a user account.");
        }

        if (string.IsNullOrWhiteSpace(profile.DisplayName))
        {
            throw new ArgumentException("Please enter a display name.");
        }

        if (profile.DaysPerWeek < FitnessPreferenceOptions.MinimumTrainingDays || profile.DaysPerWeek > FitnessPreferenceOptions.MaximumTrainingDays)
        {
            throw new ArgumentException("Training days must be between 1 and 7.");
        }

        if (profile.PreferredSessionMinutes < FitnessPreferenceOptions.MinimumSessionMinutes || profile.PreferredSessionMinutes > FitnessPreferenceOptions.MaximumSessionMinutes)
        {
            throw new ArgumentException("Workout duration must be between 10 and 240 minutes.");
        }

        if (!FitnessPreferenceOptions.FitnessLevels.Contains(profile.FitnessLevel))
        {
            throw new ArgumentException("Please select a valid fitness level.");
        }

        if (!FitnessPreferenceOptions.FitnessGoals.Contains(profile.PrimaryGoal))
        {
            throw new ArgumentException("Please select a valid fitness goal.");
        }

        if (!FitnessPreferenceOptions.TrainingLocations.Contains(profile.TrainingLocation))
        {
            throw new ArgumentException("Please select a valid training location.");
        }
    }
}
