using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Constants;
using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;
using IntelliJ.Lang.Annotations;
using System.Diagnostics;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and interactions associated with initial user onboarding. Including initial fitness profile creation and navigation to the main application dashboard.
/// </summary>
public partial class OnboardingViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;
    private readonly INavigationService navigationService;
    private readonly IUserProfileService userProfileService;

    private string? loadedUserId;

    [ObservableProperty]
    private string displayName = string.Empty;

    [ObservableProperty]
    private string fitnessLevel = "Beginner";

    [ObservableProperty]
    private string primaryGoal = "General Fitness";

    [ObservableProperty]
    private int daysPerWeek = 3;

    [ObservableProperty]
    private int preferredSessionMinutes = 45;

    [ObservableProperty]
    private string trainingLocation = "Gym";

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isProfileLoaded;

    public IReadOnlyList<string> FitnessLevels => FitnessPreferenceOptions.FitnessLevels;

    public IReadOnlyList<string> FitnessGoals => FitnessPreferenceOptions.FitnessGoals;

    public IReadOnlyList<string> TrainingLocations => FitnessPreferenceOptions.TrainingLocations;

    public IReadOnlyList<int> TrainingDayOptions { get; } = Enumerable.Range(1, 7).ToArray();

    public OnboardingViewModel(
        IAuthenticationService authenticationService, IUserProfileService userProfileService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.userProfileService = userProfileService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Loads existing fitness preferences when the authenticated user has an incomplete profile
    /// </summary>
    [RelayCommand]
    private async Task LoadProfileAsync()
    {
        if (IsBusy || IsProfileLoaded)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                await navigationService
                    .ShowAuthenticationAsync();

                return;
            }

            var profile = await userProfileService
                .GetProfileAsync(user.UserId);

            if (profile is not null)
            {
                if (profile.IsOnboardingCompleted)
                {
                    await navigationService
                        .ShowMainApplicationAsync();

                    return;
                }

                DisplayName = profile.DisplayName;
                FitnessLevel = profile.FitnessLevel;
                PrimaryGoal = profile.PrimaryGoal;
                DaysPerWeek = profile.DaysPerWeek;

                PreferredSessionMinutes =
                    profile.PreferredSessionMinutes;

                TrainingLocation = profile.TrainingLocation;
            }

            loadedUserId = user.UserId;
            IsProfileLoaded = true;

            Debug.WriteLine(
                "[Onboarding] Profile loaded successfully.");
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to load your fitness profile. " +
                "Please try again.";

            Debug.WriteLine(
                $"[Onboarding] Load failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Validates and persists the user's fitness profile
    /// before completing onboarding.
    /// </summary>
    [RelayCommand]
    private async Task CompleteOnboardingAsync()
    {
        if (IsBusy || !IsProfileLoaded)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                await navigationService
                    .ShowAuthenticationAsync();

                return;
            }

            if (user.UserId != loadedUserId)
            {
                IsProfileLoaded = false;

                ErrorMessage =
                    "Your account has changed. Reload your profile.";

                return;
            }

            var profile = new UserProfile
            {
                UserId = user.UserId,

                DisplayName = DisplayName.Trim(),

                FitnessLevel = FitnessLevel,

                PrimaryGoal = PrimaryGoal,

                DaysPerWeek = DaysPerWeek,

                PreferredSessionMinutes =
                    PreferredSessionMinutes,

                TrainingLocation = TrainingLocation,

                IsOnboardingCompleted = true
            };

            await userProfileService
                .SaveProfileAsync(profile);

            Debug.WriteLine(
                "[Onboarding] Fitness profile saved successfully.");

            await navigationService
                .ShowMainApplicationAsync();
        }
        catch (ArgumentException ex)
        {
            // Display application-level validation errors.
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to complete setup. Please try again.";

            Debug.WriteLine(
                $"[Onboarding] Completion failed: " +
                $"{ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Allows the user to leave onboarding by ending their authenticated session.
    /// </summary>
    [RelayCommand]
    private async Task LogoutAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            await authenticationService.LogoutAsync();

            await navigationService.ShowAuthenticationAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Unable to log out. Please try again.";

            Debug.WriteLine($"[Onboarding] Logout failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}