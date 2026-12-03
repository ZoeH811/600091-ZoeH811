using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Represents the initial application interface displayed whilst infrastructure and authentication state are being prepared
/// </summary>
public partial class StartupPage : ContentPage
{
    private readonly StartupViewModel viewModel;

    public StartupPage(StartupViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    /// <summary>
    /// Begins application initialisation when the startup page becomes visible.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.InitializeCommand.ExecuteAsync(null);
    }
}