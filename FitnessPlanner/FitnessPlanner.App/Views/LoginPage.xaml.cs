using FitnessPlanner.App.ViewModels;

namespace FitnessPlanner.App.Views;

/// <summary>
/// Represnets the login interface through which users provide their authentication credentials.
/// </summary>
public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}