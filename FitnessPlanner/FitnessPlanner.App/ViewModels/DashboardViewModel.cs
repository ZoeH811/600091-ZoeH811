using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;
using System.Diagnostics;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and user interactions associated with the application dashboard.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private readonly INavigationService navigationService;
    private readonly IAuthenticationService authenticationService;


    private readonly IUserProfileService userProfileService;

    [ObservableProperty]
    private int petLevel = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExperienceProgress))]
    private int petExperience = 0;

    [ObservableProperty]
    private string workoutStatus = "No workout scheduled";

    public double ExperienceProgress => PetExperience / 100.0;


    [ObservableProperty]
    private string profileTestStatus = string.Empty;

    public DashboardViewModel(INavigationService navigationService, IAuthenticationService authenticationService, IUserProfileService userProfileService)
    {
        this.navigationService = navigationService;
        this.authenticationService = authenticationService;
        this.userProfileService = userProfileService;
    }

    [RelayCommand]
    private void GainExperience()
    {
        PetExperience += 10;

        if (PetExperience >= 100)
        {
            PetExperience -= 100;
            PetLevel++;
        }

    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        try
        {
            await authenticationService.LogoutAsync();

            await navigationService.ShowAuthenticationAsync();
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlertAsync(
                "Logout unsuccessful",
                "Unable to log out. Please try again.",
                "OK");
        }
    }

    /// <summary>
    /// Temporarily tests cloud-based user profile creation.
    /// </summary>
    [RelayCommand]
    private async Task TestSaveProfileAsync()
    {
        try
        {
            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                ProfileTestStatus = "No authenticated user.";
                return;
            }

            var existingProfile = await userProfileService
                .GetProfileAsync(user.UserId);

            if (existingProfile is not null)
            {
                ProfileTestStatus =
                    "A profile already exists. Use a fresh test account.";

                return;
            }

            var profile = new UserProfile
            {
                UserId = user.UserId,
                DisplayName = "Test User",
                FitnessLevel = "Beginner",
                PrimaryGoal = "Strength",
                DaysPerWeek = 3,
                PreferredSessionMinutes = 45,
                TrainingLocation = "Gym",
                IsOnboardingCompleted = false
            };

            await userProfileService.SaveProfileAsync(profile);

            ProfileTestStatus =
                "Cloud profile saved successfully.";

            Debug.WriteLine(
                "[ProfileTest] Profile saved successfully.");
        }
        catch (Exception ex)
        {
            ProfileTestStatus = "Unable to save profile.";

            Debug.WriteLine(
                $"[ProfileTest] Save failed: {ex.GetType().Name}");
        }
    }

    /// <summary>
    /// Temporarily tests cloud-based user profile retrieval.
    /// </summary>
    [RelayCommand]
    private async Task TestRetrieveProfileAsync()
    {
        try
        {
            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                ProfileTestStatus = "No authenticated user.";
                return;
            }

            var profile = await userProfileService
                .GetProfileAsync(user.UserId);

            if (profile is null)
            {
                ProfileTestStatus = "No profile exists.";
                return;
            }

            ProfileTestStatus =
                $"Name: {profile.DisplayName}\n" +
                $"Goal: {profile.PrimaryGoal}\n" +
                $"Level: {profile.FitnessLevel}\n" +
                $"Days: {profile.DaysPerWeek}\n" +
                $"Duration: {profile.PreferredSessionMinutes}\n" +
                $"Location: {profile.TrainingLocation}\n" +
                $"Onboarding: {profile.IsOnboardingCompleted}";

            Debug.WriteLine(
                "[ProfileTest] Profile retrieved successfully.");
        }
        catch (Exception ex)
        {
            ProfileTestStatus = "Unable to retrieve profile.";

            Debug.WriteLine(
                $"[ProfileTest] Retrieval failed: {ex.GetType().Name}");
        }
    }

    /// <summary>
    /// Temporarily tests cloud-based user profile updates.
    /// </summary>
    [RelayCommand]
    private async Task TestUpdateProfileAsync()
    {
        try
        {
            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                ProfileTestStatus = "No authenticated user.";
                return;
            }

            var profile = await userProfileService
                .GetProfileAsync(user.UserId);

            if (profile is null)
            {
                ProfileTestStatus =
                    "Create a profile before updating it.";

                return;
            }

            profile.PrimaryGoal = "Muscle Gain";
            profile.DaysPerWeek = 4;
            profile.PreferredSessionMinutes = 60;

            await userProfileService.SaveProfileAsync(profile);

            ProfileTestStatus =
                "Cloud profile updated successfully.";

            Debug.WriteLine(
                "[ProfileTest] Profile updated successfully.");
        }
        catch (Exception ex)
        {
            ProfileTestStatus = "Unable to update profile.";

            Debug.WriteLine(
                $"[ProfileTest] Update failed: {ex.GetType().Name}");
        }
    }

    /// <summary>
    /// Opens the authenticated user's profile area.
    /// </summary>
    [RelayCommand]
    private async Task OpenProfileAsync()
    {
        try
        {
            await navigationService.ShowProfileAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[Dashboard] Profile navigation failed: " +
                $"{ex.GetType().Name}");

            await Shell.Current.DisplayAlertAsync(
                "Navigation unsuccessful",
                "Unable to open your profile. Please try again.",
                "OK");
        }
    }

}
