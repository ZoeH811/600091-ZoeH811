using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state and user interactions associated with the application dashboard.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private int petLevel = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExperienceProgress))]
    private int petExperience = 0;

    [ObservableProperty]
    private string workoutStatus = "No workout scheduled";

    public double ExperienceProgress => PetExperience / 100.0;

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

}
