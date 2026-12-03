using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.Core.Interfaces;
using System.Net.Mail;
using FitnessPlanner.App.Services.Interfaces;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state, input validation and authentication interactions associated with the login page.
/// </summary>
public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;

    private readonly INavigationService navigationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public LoginViewModel(IAuthenticationService authenticationService, INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.navigationService = navigationService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;

        if (!MailAddress.TryCreate(Email.Trim(), out _))
        {
            ErrorMessage = "Enter a valid email address.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Enter your password.";
            return;
        }

        try
        {
            IsBusy = true;

            var result = await authenticationService.LoginAsync(
                Email.Trim(),
                Password);

            if (!result.IsSuccess || result.User is null)
            {
                ErrorMessage = result.ErrorMessage
                    ?? "Login unsuccessful.";

                return;
            }

            Password = string.Empty;

            await navigationService.ShowMainApplicationAsync();

        }
        catch (Exception)
        {
            ErrorMessage = "Unable to sign in. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Navigates to the account registration page.
    /// </summary>
    [RelayCommand]
    private async Task NavigateToRegistrationAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;
        Password = string.Empty;

        await navigationService.ShowRegistrationAsync();
    }
}