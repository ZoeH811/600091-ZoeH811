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
    private readonly IAuthenticationService authenticationService;
    private readonly INavigationService navigationService;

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
    public StartupViewModel(AppDatabase appDatabase, SupabaseInitializer supabaseInitializer, IAuthenticationService authenticationService, INavigationService navigationService)
    {
        this.appDatabase = appDatabase;
        this.supabaseInitializer = supabaseInitializer;
        this.authenticationService = authenticationService;
        this.navigationService = navigationService;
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
            isBusy = true;
            hasError = false;
            errorMessage = string.Empty;

            statusMessage = "Initialising local database...";

            await appDatabase.InitializeAsync();

            Debug.WriteLine(
                "[Startup] Local database initialised.");

            statusMessage = "Initialising cloud services...";

            await supabaseInitializer.InitializeAsync();

            Debug.WriteLine(
                "[Startup] Cloud services initialised.");

            statusMessage = "Checking authentication...";

            var user = await authenticationService
                .GetCurrentUserAsync();

            if (user is null)
            {
                Debug.WriteLine(
                    "[Startup] No authenticated user.");

                await navigationService
                    .ShowAuthenticationAsync();
            }
            else
            {
                Debug.WriteLine(
                    "[Startup] Authenticated user available.");

                await navigationService
                    .ShowMainApplicationAsync();
            }

            hasCompletedStartup = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"[Startup] Initialisation failed: " +
                $"{ex.GetType().Name}");

            hasError = true;

            statusMessage = "Unable to start application.";

            errorMessage =
                "Application initialisation was unsuccessful. " +
                "Please try again.";
        }
        finally
        {
            isBusy = false;
        }
    }
}