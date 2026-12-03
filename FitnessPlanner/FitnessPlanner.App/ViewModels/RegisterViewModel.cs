using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;
using System.Diagnostics;
using System.Net.Mail;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages account registration, input validation and registration-related navigation.
/// </summary>
public partial class RegisterViewModel : ObservableObject
{
    private readonly IAuthenticationService authenticationService;
    private readonly INavigationService navigationService;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    /// <summary>
    /// Initialises the registration ViewModel with authentication and navigation dependencies.
    /// </summary>
    public RegisterViewModel(
        IAuthenticationService authenticationService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Validates registration input and attempts to
    /// create a new authenticated user account.
    /// </summary>
    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (isBusy)
            return;

        errorMessage = string.Empty;

        if (!ValidateRegistrationInput())
            return;

        try
        {
            isBusy = true;

            var result = await authenticationService.RegisterAsync(email.Trim(), Password);

            if (!result.IsSuccess || result.User is null)
            {
                ErrorMessage = result.ErrorMessage
                    ?? "Unable to create your account.";

                return;
            }

            // Remove passwords from the ViewModel.
            Password = string.Empty;
            ConfirmPassword = string.Empty;

            Debug.WriteLine(
                "[Registration] Account created successfully.");

            // Temporary destination until onboarding
            // functionality has been implemented.
            await navigationService
                .ShowMainApplicationAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[Registration] Operation failed: " +
                $"{ex.GetType().Name}");

            ErrorMessage =
                "Unable to complete registration. " +
                "Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Validates the information entered by the user
    /// before submitting a registration request.
    /// </summary>
    private bool ValidateRegistrationInput()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Enter your email address.";
            return false;
        }

        if (!MailAddress.TryCreate(Email.Trim(), out var address)
            || address.Address != Email.Trim())
        {
            ErrorMessage = "Enter a valid email address.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Enter a password.";
            return false;
        }

        if (Password.Length < 8)
        {
            ErrorMessage =
                "Your password must contain at least 8 characters.";

            return false;
        }

        if (string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            ErrorMessage = "Confirm your password.";
            return false;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Your passwords do not match.";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Returns the user to the login page.
    /// </summary>
    [RelayCommand]
    private async Task NavigateToLoginAsync()
    {
        if (IsBusy)
            return;

        Password = string.Empty;
        ConfirmPassword = string.Empty;

        await navigationService.ShowLoginAsync();
    }
}