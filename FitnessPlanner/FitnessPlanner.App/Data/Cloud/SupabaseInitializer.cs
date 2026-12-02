namespace FitnessPlanner.App.Data.Cloud;

/// <summary>
/// Manages the initialisation of the shared Supabase client used for cloud authentication and database operations.
/// </summary>
public class SupabaseInitializer
{
    private readonly Supabase.Client supabase;
    private readonly SemaphoreSlim initializationLock = new(1, 1);

    /// <summary>
    /// Indicates whether the Supabase client has been successfully initialised
    /// </summary>
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// Initialises a new instance of the Supabase initializer.
    /// </summary>
    /// <param name="supabase">
    /// The shared Supabase client.
    /// </param>
    public SupabaseInitializer(Supabase.Client supabase)
    {
        this.supabase = supabase;
    }

    /// <summary>
    /// Initialises the Supabase client if it has not already been initialised.
    /// </summary>
    public async Task InitializeAsync()
    {
        await initializationLock.WaitAsync();

        try
        {
            if (IsInitialized)
                return;

            await supabase.InitializeAsync();

            IsInitialized = true;
        }
        finally
        {
            initializationLock.Release();
        }
    }
}