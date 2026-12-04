namespace FitnessPlanner.App.Services.Interfaces;

/// <summary>
/// Defines navigation operations between the primary application states
/// </summary>
public interface INavigationService
{
    Task ShowAuthenticationAsync();

    Task ShowMainApplicationAsync();

    Task ShowRegistrationAsync();

    Task ShowLoginAsync();

    Task ShowOnboardingAsync();
}
