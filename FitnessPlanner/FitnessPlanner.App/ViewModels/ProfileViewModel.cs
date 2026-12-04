using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;
using IntelliJ.Lang.Annotations;
using System.Diagnostics;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and interactions
/// associated with the authenticated user's profile.
/// </summary>
public partial class ProfileViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;
    private readonly IUserProfileService userProfileService;
    private readonly INavigationService navigationService;

    [ObservableProperty]
    private string displayName = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string fitnessLevel = string.Empty;

    [ObservableProperty]
    private string primaryGoal = string.Empty;

    [ObservableProperty]
    private int daysPerWeek;

    [ObservableProperty]
    private int preferredSessionMinutes;

    [ObservableProperty]
    private string trainingLocation = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isProfileLoaded;

    public ProfileViewModel(IAuthenticationService authenticationService, IUserProfileService userProfileService, INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.userProfileService = userProfileService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Retrieves the authenticated users account information and current fitness preferences
    /// </summary>
    [RelayCommand]
    private async Task LoadProfileAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            IsProfileLoaded = false;
            ErrorMessage = string.Empty;

            var user = await authenticationService.GetCurrentUserAsync();

            if (user is null)
            {
                await navigationService.ShowAuthenticationAsync();

                return;
            }

            var profile = await userProfileService.GetProfileAsync(user.UserId);

            if (profile is null || !profile.IsOnboardingCompleted)
            {
                await navigationService.ShowOnboardingAsync();

                return;
            }

            Email = user.Email;
            DisplayName = profile.DisplayName;
            FitnessLevel = profile.FitnessLevel;
            PrimaryGoal = profile.PrimaryGoal;
            DaysPerWeek = profile.DaysPerWeek;

            PreferredSessionMinutes = profile.PreferredSessionMinutes;

            TrainingLocation = profile.TrainingLocation;

            IsProfileLoaded = true;

            Debug.WriteLine("[Profile] User profile loaded successfully.");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Unable to load your profile. Please try again.";

            Debug.WriteLine($"[Profile] Load failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Navigates to the fitness preference editing page.
    /// </summary>
    [RelayCommand]
    private async Task EditFitnessPreferencesAsync()
    {
        if (IsBusy || !IsProfileLoaded)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            await navigationService.ShowEditFitnessPreferencesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Unable to open fitness preferences.";

            Debug.WriteLine(
                $"[Profile] Navigation failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Ends the current authenticated session and returns the user to the authentication shell.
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

            await navigationService
                .ShowAuthenticationAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "Unable to log out. Please try again.";

            Debug.WriteLine(
                $"[Profile] Logout failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}