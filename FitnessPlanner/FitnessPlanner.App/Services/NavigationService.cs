using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.App.Views;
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

    /// <summary>
    /// Navigates to the authenticated user's profile.
    /// </summary>
    public Task ShowProfileAsync()
    {
        return NavigateWithinShellAsync(nameof(ProfilePage));
    }

    /// <summary>
    /// Navigates to the fitness preference editing page.
    /// </summary>
    public Task ShowEditFitnessPreferencesAsync()
    {
        return NavigateWithinShellAsync(
            nameof(EditFitnessPreferencesPage));
    }

    /// <summary>
    /// Returns to the previous page in the
    /// current Shell navigation stack.
    /// </summary>
    public Task GoBackAsync()
    {
        return NavigateWithinShellAsync("..");
    }

    /// <summary>
    /// Performs navigation within the currently active
    /// Shell on the application's main thread.
    /// </summary>
    private Task NavigateWithinShellAsync(string route)
    {
        return MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var shell = Shell.Current;

            if (shell is null)
            {
                throw new InvalidOperationException(
                    "No active application shell was found.");
            }

            await shell.GoToAsync(route);
        });
    }
}