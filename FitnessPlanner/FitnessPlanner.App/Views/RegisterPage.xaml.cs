using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Displays the account registration interface.
/// </summary>
public partial class RegisterPage : ContentPage
{
    /// <summary>
    /// Initialises the registration page with its ViewModel.
    /// </summary>
    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}