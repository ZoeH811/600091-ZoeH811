using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Displays the fitness preference editing interface
/// </summary>
public partial class EditFitnessPreferencesPage : ContentPage
{
    private readonly EditFitnessPreferencesViewModel viewModel;

    public EditFitnessPreferencesPage(EditFitnessPreferencesViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    /// <summary>
    /// Loads the users existing fitness preferences when the editing page becomes visible
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadProfileCommand.ExecuteAsync(null);
    }
}