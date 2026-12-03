using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and user interactions associated with the application dashboard.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private readonly INavigationService navigationService;
    private readonly IAuthenticationService authenticationService;

    [ObservableProperty]
    private int petLevel = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExperienceProgress))]
    private int petExperience = 0;

    [ObservableProperty]
    private string workoutStatus = "No workout scheduled";

    public double ExperienceProgress => PetExperience / 100.0;

    public DashboardViewModel(INavigationService navigationService, IAuthenticationService authenticationService)
    {
        this.navigationService = navigationService;
        this.authenticationService = authenticationService;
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

}
