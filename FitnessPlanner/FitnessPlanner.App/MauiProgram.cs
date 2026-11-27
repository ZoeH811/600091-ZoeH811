using Microsoft.Extensions.Logging;
using FitnessPlanner.App.ViewModels;
using FitnessPlanner.App.Views;
using FitnessPlanner.App.Services;
using FitnessPlanner.App.Data;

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
            builder.Services.AddSingleton<IAuthenticationService, MockAuthenticationService>();

            return builder.Build();
        }
    }
}
