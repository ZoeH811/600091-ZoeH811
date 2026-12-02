using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using System.Diagnostics;

namespace FitnessPlanner.App
{
    public partial class App : Application
    {
        private readonly AppDatabase appDatabase;
        private readonly SupabaseInitializer supabaseInitializer;

        public App(AppDatabase appDatabase, SupabaseInitializer supabaseInitializer)
        {
            InitializeComponent();

            this.appDatabase = appDatabase;
            this.supabaseInitializer = supabaseInitializer;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            _ = InitializeDatabaseAsync();

            _ = InitializeCloudAsync();

            return new Window(new AppShell());
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                await appDatabase.InitializeAsync();

                Debug.WriteLine("SQLite database initialised successfully.");

                await MainThread.InvokeOnMainThreadAsync(
                    () => Shell.Current.DisplayAlertAsync(
                        "SQLite Test",
                        "Database initialised successfully!",
                        "OK"
            )
        );
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"SQLite initialisation failed: {ex}");

                await MainThread.InvokeOnMainThreadAsync(
                    () => Shell.Current.DisplayAlertAsync(
                        "SQLite Error",
                        ex.Message,
                        "OK"
            )
        );
            }
        }

        /// <summary>
        /// Initialises the cloud infrastructure required for authentication and remote data persistence.
        /// </summary>
        private async Task InitializeCloudAsync()
        {
            try
            {
                await supabaseInitializer.InitializeAsync();

                System.Diagnostics.Debug.WriteLine("[Supabase] Client initialised successfully.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Supabase] Initialisation failed: {ex.Message}");
            }
        }

    }
}