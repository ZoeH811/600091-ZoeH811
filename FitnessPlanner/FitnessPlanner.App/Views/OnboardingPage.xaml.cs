using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Displays the initial user onboarding interface.
/// </summary>
public partial class OnboardingPage : ContentPage
{
    private readonly OnboardingViewModel viewModel;

    public OnboardingPage(OnboardingViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    /// <summary>
    /// Loads existing user preferences when the onboarding page becomes visible.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadProfileCommand.ExecuteAsync(null);
    }
}