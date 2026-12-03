using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.App.Data.Cloud.Models;
using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;

namespace FitnessPlanner.App.Data.Repositories;

/// <summary>
/// Provides a Supabase-based implementation of the user
/// profile repository for cloud data persistence.
/// </summary>
public class SupabaseUserProfileRepository
    : IUserProfileRepository
{
    private readonly Supabase.Client supabase;
    private readonly SupabaseInitializer supabaseInitializer;
    private readonly IAuthenticationService authenticationService;

    /// <summary>
    /// Initialises the cloud user profile repository.
    /// </summary>
    public SupabaseUserProfileRepository(
        Supabase.Client supabase,
        SupabaseInitializer supabaseInitializer,
        IAuthenticationService authenticationService)
    {
        this.supabase = supabase;
        this.supabaseInitializer = supabaseInitializer;
        this.authenticationService = authenticationService;
    }

    /// <summary>
    /// Retrieves the fitness profile associated with
    /// the specified authenticated user.
    /// </summary>
    public async Task<UserProfile?> GetProfileAsync(
        string userId)
    {
        var profileId = await ValidateUserAccessAsync(userId);

        var response = await supabase
            .From<SupabaseUserProfile>()
            .Where(profile => profile.Id == profileId)
            .Get();

        var cloudProfile = response.Models.FirstOrDefault();

        if (cloudProfile is null)
        {
            return null;
        }

        return MapToDomainModel(cloudProfile);
    }

    /// <summary>
    /// Creates or updates the fitness profile associated
    /// with the currently authenticated user.
    /// </summary>
    public async Task<int> SaveProfileAsync(
        UserProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        var profileId = await ValidateUserAccessAsync(
            profile.UserId);

        var cloudProfile = MapToCloudModel(
            profile,
            profileId);

        await supabase
            .From<SupabaseUserProfile>()
            .Upsert(cloudProfile);

        // One logical profile has been saved successfully.
        return 1;
    }

    /// <summary>
    /// Ensures that the requested profile identifier is valid
    /// and belongs to the currently authenticated user.
    /// </summary>
    private async Task<Guid> ValidateUserAccessAsync(
        string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "A valid user ID is required.",
                nameof(userId));
        }

        if (!Guid.TryParse(userId, out var profileId))
        {
            throw new ArgumentException(
                "The user ID is not a valid UUID.",
                nameof(userId));
        }

        await supabaseInitializer.InitializeAsync();

        var currentUser = await authenticationService
            .GetCurrentUserAsync();

        if (currentUser is null)
        {
            throw new UnauthorizedAccessException(
                "An authenticated user is required.");
        }

        if (!Guid.TryParse(
                currentUser.UserId,
                out var authenticatedUserId)
            || authenticatedUserId != profileId)
        {
            throw new UnauthorizedAccessException(
                "Users may only access their own profile.");
        }

        return profileId;
    }

    /// <summary>
    /// Maps a Supabase database record to the
    /// application's domain model.
    /// </summary>
    private static UserProfile MapToDomainModel(
        SupabaseUserProfile cloudProfile)
    {
        return new UserProfile
        {
            UserId = cloudProfile.Id.ToString(),
            DisplayName = cloudProfile.DisplayName,
            FitnessLevel = cloudProfile.ExperienceLevel,
            PrimaryGoal = cloudProfile.FitnessGoal,
            DaysPerWeek = cloudProfile.TrainingDaysPerWeek,
            PreferredSessionMinutes =
                cloudProfile.SessionDurationMinutes,
            TrainingLocation = cloudProfile.TrainingLocation,
            IsOnboardingCompleted =
                cloudProfile.IsOnboardingCompleted
        };
    }

    /// <summary>
    /// Maps an application domain model to the
    /// Supabase database representation.
    /// </summary>
    private static SupabaseUserProfile MapToCloudModel(
        UserProfile profile,
        Guid profileId)
    {
        return new SupabaseUserProfile
        {
            Id = profileId,
            DisplayName = profile.DisplayName.Trim(),
            FitnessGoal = profile.PrimaryGoal,
            ExperienceLevel = profile.FitnessLevel,
            TrainingDaysPerWeek = profile.DaysPerWeek,
            SessionDurationMinutes =
                profile.PreferredSessionMinutes,
            TrainingLocation = profile.TrainingLocation,
            IsOnboardingCompleted =
                profile.IsOnboardingCompleted
        };
    }
}