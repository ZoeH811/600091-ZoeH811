using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.Core.Interfaces;
using System.Net.Mail;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages the presentation state, input validation and authentication interactions associated with the login page.
/// </summary>
public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public LoginViewModel(
        IAuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;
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

            // Temporary confirmation for initial testing.
            // Navigation will be implemented next.
            await Shell.Current.DisplayAlert(
                "Login successful",
                $"User ID: {result.User.UserId}",
                "OK");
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
}