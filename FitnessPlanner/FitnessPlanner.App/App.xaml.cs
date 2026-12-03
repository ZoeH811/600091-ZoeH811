using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using System.Diagnostics;

namespace FitnessPlanner.App
{
    public partial class App : Application
    {
        private readonly AppDatabase appDatabase;
        private readonly SupabaseInitializer supabaseInitializer;

        private readonly IServiceProvider serviceProvider;

        public App(AppDatabase appDatabase, SupabaseInitializer supabaseInitializer, IServiceProvider serviceProvider)
        {
            InitializeComponent();

            this.appDatabase = appDatabase;
            this.supabaseInitializer = supabaseInitializer;
            this.serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            _ = InitializeDatabaseAsync();

            _ = InitializeCloudAsync();

            return new Window(serviceProvider.GetRequiredService<AuthShell>());
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                await appDatabase.InitializeAsync();

                Debug.WriteLine("[SQLite] Database initialised successfully.");

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SQLite] Initialisation failed: {ex}");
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