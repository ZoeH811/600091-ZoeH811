using Microsoft.Extensions.Logging;
using FitnessPlanner.App.ViewModels;
using FitnessPlanner.App.Views;
using FitnessPlanner.App.Services;
using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.App.Configuration;

using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Services;
using FitnessPlanner.App.Data.Repositories;
using FitnessPlanner.App.Services.Interfaces;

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

            builder.Services.AddTransient<AuthShell>();
            builder.Services.AddTransient<AppShell>();



            // Application startup
            builder.Services.AddTransient<StartupViewModel>();
            builder.Services.AddTransient<StartupPage>();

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

            // Local database
            builder.Services.AddSingleton<AppDatabase>();

            // User profile management
            builder.Services.AddSingleton<IUserProfileRepository, SQLiteUserProfileRepository>();
            builder.Services.AddTransient<IUserProfileService, UserProfileService>();

            // Temporary authentication
            //builder.Services.AddSingleton<IAuthenticationService, MockAuthenticationService>();

            // Register a shared Supabase client for cloud authentication and database operations throughout the application.
            builder.Services.AddSingleton<Supabase.Client>(_ =>
            {
                var options = new Supabase.SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = false
                };

                return new Supabase.Client(SupabaseConfig.Url, SupabaseConfig.PublishableKey, options);
            });

            // Register the cloud infrastructure initialisation service.
            builder.Services.AddSingleton<SupabaseInitializer>();

            // Cloud-based authentication
            builder.Services.AddSingleton<
                IAuthenticationService,
                SupabaseAuthenticationService>();

            return builder.Build();
        }
    }
}
