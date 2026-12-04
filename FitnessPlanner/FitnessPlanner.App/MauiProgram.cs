using Microsoft.Extensions.Logging;

using FitnessPlanner.App.ViewModels;
using FitnessPlanner.App.Views;
using FitnessPlanner.App.Services;
using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.App.Configuration;
using FitnessPlanner.App.Data.Repositories;
using FitnessPlanner.App.Services.Interfaces;

using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Services;


namespace FitnessPlanner.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();


#endif
            // Application navigation & shells
            builder.Services.AddSingleton<INavigationService,NavigationService>();
            builder.Services.AddTransient<IAuthenticationNavigationCoordinator, AuthenticationNavigationCoordinator>();

            builder.Services.AddTransient<AuthShell>();
            builder.Services.AddTransient<AppShell>();
            builder.Services.AddTransient<OnboardingShell>();

            // Application startup
            builder.Services.AddTransient<StartupViewModel>();
            builder.Services.AddTransient<StartupPage>();

            // User onboarding
            builder.Services.AddTransient<OnboardingViewModel>();
            builder.Services.AddTransient<OnboardingPage>();

            // Dashboard
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();

            // Activity management
            builder.Services.AddSingleton<IActivityService, ActivityService>(); //Temporary in-memory activity data

            // Diary
            builder.Services.AddTransient<DiaryViewModel>();
            builder.Services.AddTransient<DiaryPage>();

            // Login
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            // Account registration
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();

            // Local database
            builder.Services.AddSingleton<AppDatabase>();

            // Cloud-based user profile persistence
            builder.Services.AddSingleton< IUserProfileRepository, SupabaseUserProfileRepository>();

            builder.Services.AddTransient<IUserProfileService, UserProfileService>();

            // User profile management

            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<ProfilePage>();

            builder.Services.AddTransient<EditFitnessPreferencesViewModel>();
            builder.Services.AddTransient<EditFitnessPreferencesPage>();

            // Temporary authentication
            //builder.Services.AddSingleton<IAuthenticationService, MockAuthenticationService>();

            // Secure authentication session storage
            builder.Services.AddSingleton<SecureSessionStorage>();

            // Supabase session persistence adapter
            builder.Services.AddSingleton<SupabaseSessionPersistence>();

            // Shared Supabase client
            builder.Services.AddSingleton<Supabase.Client>(
                serviceProvider =>
                {
                    var sessionPersistence = serviceProvider
                        .GetRequiredService<SupabaseSessionPersistence>();

                    var options = new Supabase.SupabaseOptions
                    {
                        AutoRefreshToken = true,
                        AutoConnectRealtime = false,
                        SessionHandler = sessionPersistence
                    };

                    return new Supabase.Client(
                        SupabaseConfig.Url,
                        SupabaseConfig.PublishableKey,
                        options);
                });

            // Register the cloud infrastructure initialisation service.
            builder.Services.AddSingleton<SupabaseInitializer>();

            // Secure authentication session storage
            builder.Services.AddSingleton<SecureSessionStorage>();

            // Cloud-based authentication
            builder.Services.AddSingleton<
                IAuthenticationService,
                SupabaseAuthenticationService>();

            return builder.Build();
        }
    }
}
