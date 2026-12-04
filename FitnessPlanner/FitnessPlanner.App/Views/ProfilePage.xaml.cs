using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Displays the authenticated users personal information and fitness preferences.
/// </summary>
public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel viewModel;

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    /// <summary>
    /// Refreshes the profile whenever the page becomes visible.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadProfileCommand.ExecuteAsync(null);
    }
}