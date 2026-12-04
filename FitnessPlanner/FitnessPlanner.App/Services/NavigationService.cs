using FitnessPlanner.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessPlanner.App.Services;

/// <summary>
/// Manages navigation between authenticated and unauthenticated application states by replacing the root page of the application window.
/// </summary>
public class NavigationService : INavigationService
{
    private readonly IServiceProvider serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Displays the authentication shell.
    /// </summary>
    public Task ShowAuthenticationAsync()
    {
        return SetRootPageAsync<AuthShell>();
    }

    /// <summary>
    /// Displays the authenticated application shell.
    /// </summary>
    public Task ShowMainApplicationAsync()
    {
        return SetRootPageAsync<AppShell>();
    }

    /// <summary>
    /// Navigates to the account registration page.
    /// </summary>
    public Task ShowRegistrationAsync()
    {
        return MainThread.InvokeOnMainThreadAsync(
            async () =>
            {
                await Shell.Current.GoToAsync("register");
            });
    }

    /// <summary>
    /// Returns to the root login page
    /// within the authentication shell.
    /// </summary>
    public Task ShowLoginAsync()
    {
        return MainThread.InvokeOnMainThreadAsync(
            async () =>
            {
                await Shell.Current.GoToAsync("//login");
            });
    }

    /// <summary>
    /// Displays the onboarding shell for users who
    /// have not completed their initial profile setup.
    /// </summary>
    public Task ShowOnboardingAsync()
    {
        return SetRootPageAsync<OnboardingShell>();
    }

    /// <summary>
    /// Replaces the root page of the application window with a newly resolved page instance.
    /// </summary>
    private Task SetRootPageAsync<TPage>()
        where TPage : Page
    {
        return MainThread.InvokeOnMainThreadAsync(() =>
        {
            var window = Application.Current?.Windows.FirstOrDefault();

            if (window is null)
            {
                throw new InvalidOperationException("No active application window was found.");
            }

            var page = serviceProvider.GetRequiredService<TPage>();

            window.Page = page;
        });
    }
}