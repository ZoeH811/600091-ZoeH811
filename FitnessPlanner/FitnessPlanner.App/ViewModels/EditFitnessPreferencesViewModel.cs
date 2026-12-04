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
/// Manages the modification and persistence of an existing users personal fitness information and workout planning preferences
/// </summary>
public partial class EditFitnessPreferencesViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;
    private readonly IUserProfileService userProfileService;
    private readonly INavigationService navigationService;

    private UserProfile? originalProfile;

    [ObservableProperty]
    private string displayName = string.Empty;

    [ObservableProperty]
    private string fitnessLevel = string.Empty;

    [ObservableProperty]
    private string primaryGoal = string.Empty;

    [ObservableProperty]
    private int daysPerWeek;

    [ObservableProperty]
    private string preferredSessionMinutes = string.Empty;

    [ObservableProperty]
    private string trainingLocation = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isProfileLoaded;

    public IReadOnlyList<string> FitnessLevels =>
        FitnessPreferenceOptions.FitnessLevels;

    public IReadOnlyList<string> FitnessGoals =>
        FitnessPreferenceOptions.FitnessGoals;

    public IReadOnlyList<string> TrainingLocations =>
        FitnessPreferenceOptions.TrainingLocations;

    public IReadOnlyList<int> TrainingDayOptions { get; } =
        Enumerable.Range(
            FitnessPreferenceOptions.MinimumTrainingDays,
            FitnessPreferenceOptions.MaximumTrainingDays -
            FitnessPreferenceOptions.MinimumTrainingDays + 1)
        .ToArray();

    public EditFitnessPreferencesViewModel(
        IAuthenticationService authenticationService,
        IUserProfileService userProfileService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.userProfileService = userProfileService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Retrieves the existing profile and populates
    /// the editable fitness preference fields.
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

            if (profile is null ||
                !profile.IsOnboardingCompleted)
            {
                await navigationService
                    .ShowOnboardingAsync();

                return;
            }

            originalProfile = profile;

            DisplayName = profile.DisplayName;
            FitnessLevel = profile.FitnessLevel;
            PrimaryGoal = profile.PrimaryGoal;
            DaysPerWeek = profile.DaysPerWeek;

            PreferredSessionMinutes =
                profile.PreferredSessionMinutes.ToString();

            TrainingLocation = profile.TrainingLocation;

            IsProfileLoaded = true;

            Debug.WriteLine(
                "[ProfileEdit] Existing preferences loaded.");
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to load your fitness preferences. " +
                "Please try again.";

            Debug.WriteLine(
                $"[ProfileEdit] Load failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Validates and saves the user's modified
    /// personal information and fitness preferences.
    /// </summary>
    [RelayCommand]
    private async Task SaveChangesAsync()
    {
        if (IsBusy ||
            !IsProfileLoaded ||
            originalProfile is null)
        {
            return;
        }

        ErrorMessage = string.Empty;

        if (!int.TryParse(
                PreferredSessionMinutes,
                out var sessionMinutes))
        {
            ErrorMessage =
                "Please enter a valid workout duration.";

            return;
        }

        try
        {
            IsBusy = true;

            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                await navigationService
                    .ShowAuthenticationAsync();

                return;
            }

            if (user.UserId != originalProfile.UserId)
            {
                IsProfileLoaded = false;
                originalProfile = null;

                ErrorMessage =
                    "Your account has changed. " +
                    "Please reload your profile.";

                return;
            }

            var updatedProfile = new UserProfile
            {
                Id = originalProfile.Id,

                UserId = originalProfile.UserId,

                DisplayName = DisplayName?.Trim()
                    ?? string.Empty,

                FitnessLevel = FitnessLevel,

                PrimaryGoal = PrimaryGoal,

                DaysPerWeek = DaysPerWeek,

                PreferredSessionMinutes = sessionMinutes,

                TrainingLocation = TrainingLocation,

                IsOnboardingCompleted =
                    originalProfile.IsOnboardingCompleted
            };

            await userProfileService
                .SaveProfileAsync(updatedProfile);

            originalProfile = updatedProfile;

            Debug.WriteLine(
                "[ProfileEdit] Preferences saved successfully.");

            await navigationService.GoBackAsync();
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to save your changes. Please try again.";

            Debug.WriteLine(
                $"[ProfileEdit] Save failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Discards unsaved changes by returning
    /// to the previous profile page.
    /// </summary>
    [RelayCommand]
    private async Task CancelAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            await navigationService.GoBackAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to return to your profile.";

            Debug.WriteLine(
                $"[ProfileEdit] Cancel failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}