using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

public partial class DashboardPage : ContentPage
{
	public DashboardPage(DashboardViewModel viewModel)
	{
		InitializeComponent();

        BindingContext = viewModel;
    }

    private async void OnStartWorkoutClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Workout Adventure", "Your workout adventure will begin here!", "OK");
    }

    private async void OnPlannerTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//planner");
    }

    private async void OnDiaryTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//diary");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LoginPage));
    }
}