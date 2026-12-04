using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.App.Services.Interfaces;
using FitnessPlanner.Core.Interfaces;

using System.Diagnostics;

namespace FitnessPlanner.App.ViewModels;

/// <summary>
/// Manages application startup, infrastructureinitialisation and initial authentication-aware navigation
/// </summary>
public partial class StartupViewModel : ObservableObject
{
    private readonly AppDatabase appDatabase;
    private readonly SupabaseInitializer supabaseInitializer;

    private readonly IAuthenticationNavigationCoordinator authenticationNavigationCoordinator;

    private bool hasCompletedStartup;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Preparing application...";

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool hasError;

    /// <summary>
    /// Initialises the startup ViewModel with the infrastructure and navigation dependencies.
    /// </summary>
    public StartupViewModel(AppDatabase appDatabase, SupabaseInitializer supabaseInitializer, IAuthenticationNavigationCoordinator authenticationNavigationCoordinator)
    {
        this.appDatabase = appDatabase;
        this.supabaseInitializer = supabaseInitializer;
        this.authenticationNavigationCoordinator = authenticationNavigationCoordinator;
    }

    /// <summary>
    /// Initialises application infrastructure and determines the appropriate initial navigation state.
    /// </summary>
    [RelayCommand]
    private async Task InitializeAsync()
    {
        if (isBusy || hasCompletedStartup)
            return;

        try
        {
            IsBusy = true;
            HasError = false;
            ErrorMessage = string.Empty;

            StatusMessage = "Initialising local database...";

            await appDatabase.InitializeAsync();

            Debug.WriteLine(
                "[Startup] Local database initialised.");

            StatusMessage = "Initialising cloud services...";

            await supabaseInitializer.InitializeAsync();

            Debug.WriteLine(
                "[Startup] Cloud services initialised.");

            StatusMessage = "Checking account and profile...";

            await authenticationNavigationCoordinator
                .NavigateAuthenticatedUserAsync();

            hasCompletedStartup = true;

            Debug.WriteLine(
                "[Startup] Startup completed successfully.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[Startup] Initialisation failed: " +
                $"{ex.GetType().Name}");

            HasError = true;

            StatusMessage = "Unable to start application.";

            ErrorMessage =
                "Unable to initialise your account or retrieve " +
                "your profile. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}