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
            await Shell.Current.DisplayAlertAsync("Logout unsuccessful", "Unable to log out. Please try again.", "OK");
        }
    }

    /// <summary>
    /// Opens the authenticated users profile area.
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
            Debug.WriteLine($"[Dashboard] Profile navigation failed: " + $"{ex.GetType().Name}");

            await Shell.Current.DisplayAlertAsync("Navigation unsuccessful", "Unable to open your profile. Please try again.", "OK");
        }
    }

}
