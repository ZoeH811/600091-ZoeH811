using System.Diagnostics;

namespace FitnessPlanner.App.Data.Cloud;

/// <summary>
/// Manages the initialisation of the shared Supabase client used for cloud authentication and database operations.
/// </summary>
public class SupabaseInitializer
{
    private readonly Supabase.Client supabase;
    private readonly SupabaseSessionPersistence sessionPersistence;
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
    /// <param name="sessionPersistence">
    /// The session persistence adapter.
    /// </param>
    public SupabaseInitializer(Supabase.Client supabase, SupabaseSessionPersistence sessionPersistence)
    {
        this.supabase = supabase;
        this.sessionPersistence = sessionPersistence;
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

            // Retrieve previously stored authentication data.
            await sessionPersistence.PrepareAsync();

            Debug.WriteLine(
                "[Supabase] Session persistence prepared.");

            // Supply the stored session to the authentication client.
            supabase.Auth.LoadSession();

            // Initialise the shared Supabase client.
            await supabase.InitializeAsync();

            // Await any storage operations triggered during restoration.
            await sessionPersistence.FlushAsync();

            IsInitialized = true;

            Debug.WriteLine(
                "[Supabase] Client initialised successfully.");

            Debug.WriteLine(
                supabase.Auth.CurrentSession is null
                    ? "[Supabase] No active session."
                    : "[Supabase] Active session available.");
        }
        finally
        {
            initializationLock.Release();
        }
    }
}