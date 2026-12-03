using Microsoft.Maui.Storage;
using System.Diagnostics;

namespace FitnessPlanner.App.Data.Cloud;

/// <summary>
/// Provides secure local storage for persisted Supabase authentication session data.
/// </summary>
public class SecureSessionStorage
{
    private const string SessionKey =
        "fitnessplanner_supabase_session";

    /// <summary>
    /// Securely stores serialised authentication session data on the current device
    /// </summary>
    public async Task SaveSessionAsync(string sessionData)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionData);

        await SecureStorage.Default.SetAsync(
            SessionKey,
            sessionData);

        Debug.WriteLine(
            "[SessionStorage] Session saved securely.");
    }

    /// <summary>
    /// Retrieves previously stored authentication session data if available
    /// </summary>
    public async Task<string?> LoadSessionAsync()
    {
        var sessionData = await SecureStorage.Default
            .GetAsync(SessionKey);

        Debug.WriteLine(
            sessionData is null ? "[SessionStorage] No stored session found."
                : "[SessionStorage] Stored session retrieved.");

        return sessionData;
    }

    /// <summary>
    /// Removes the persisted authentication session from secure device storage
    /// </summary>
    public void RemoveSession()
    {
        SecureStorage.Default.Remove(SessionKey);

        Debug.WriteLine("[SessionStorage] Stored session removal requested.");
    }
}