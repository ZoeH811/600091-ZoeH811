using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;
using System.Diagnostics;

namespace FitnessPlanner.App.Services;

/// <summary>
/// Determines the appropriate application destination
/// for an authenticated user based on their profile
/// and onboarding completion status.
/// </summary>
public class AuthenticationNavigationCoordinator
    : IAuthenticationNavigationCoordinator
{
    private readonly IAuthenticationService authenticationService;
    private readonly IUserProfileService userProfileService;
    private readonly INavigationService navigationService;

    public AuthenticationNavigationCoordinator(
        IAuthenticationService authenticationService,
        IUserProfileService userProfileService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.userProfileService = userProfileService;
        this.navigationService = navigationService;
    }

    /// <summary>
    /// Retrieves the authenticated user's fitness profile
    /// and determines the appropriate application shell.
    /// </summary>
    public async Task NavigateAuthenticatedUserAsync()
    {
        var user = await authenticationService
            .GetCurrentUserAsync();

        if (user is null)
        {
            Debug.WriteLine(
                "[AuthNavigation] No authenticated user.");

            await navigationService.ShowAuthenticationAsync();

            return;
        }

        Debug.WriteLine(
            "[AuthNavigation] Retrieving user profile.");

        var profile = await userProfileService
            .GetProfileAsync(user.UserId);

        if (profile is null)
        {
            Debug.WriteLine(
                "[AuthNavigation] No fitness profile exists.");

            await navigationService.ShowOnboardingAsync();

            return;
        }

        if (!profile.IsOnboardingCompleted)
        {
            Debug.WriteLine(
                "[AuthNavigation] Onboarding is incomplete.");

            await navigationService.ShowOnboardingAsync();

            return;
        }

        Debug.WriteLine(
            "[AuthNavigation] Onboarding is complete.");

        await navigationService.ShowMainApplicationAsync();
    }
}