using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;
using IntelliJ.Lang.Annotations;
using System.Diagnostics;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and interactions
/// associated with initial user onboarding.
/// </summary>
public partial class OnboardingViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;
    private readonly INavigationService navigationService;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public OnboardingViewModel(
        IAuthenticationService authenticationService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Allows the user to leave onboarding by ending
    /// their authenticated session.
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

            Debug.WriteLine(
                $"[Onboarding] Logout failed: {ex.GetType().Name}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}