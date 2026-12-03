using System.Text.Json;
using FitnessPlanner.App.Data.Cloud.Models;
using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using System.Diagnostics;

namespace FitnessPlanner.App.Data.Cloud;

/// <summary>
/// Connects the Supabase authentication session
/// lifecycle to secure local device storage.
/// </summary>
public class SupabaseSessionPersistence
    : IGotrueSessionPersistence<Session>
{
    private readonly SecureSessionStorage secureSessionStorage;

    private readonly object syncLock = new();

    private string? cachedSessionData;

    private Task pendingWrite = Task.CompletedTask;

    /// <summary>
    /// Initialises the session persistence adapter
    /// with the secure storage service.
    /// </summary>
    public SupabaseSessionPersistence(
        SecureSessionStorage secureSessionStorage)
    {
        this.secureSessionStorage = secureSessionStorage;
    }

    /// <summary>
    /// Loads persisted session data asynchronously
    /// before Supabase initialisation.
    /// </summary>
    public async Task PrepareAsync()
    {
        await FlushAsync();

        var sessionData = await secureSessionStorage
            .LoadSessionAsync();

        lock (syncLock)
        {
            cachedSessionData = sessionData;
        }
    }

    /// <summary>
    /// Converts a Supabase authentication session into
    /// a storage model and schedules secure persistence.
    /// </summary>
    public void SaveSession(Session session)
    {
        if (string.IsNullOrWhiteSpace(session.AccessToken) ||
            string.IsNullOrWhiteSpace(session.RefreshToken))
        {
            throw new InvalidOperationException(
                "The authentication session is incomplete.");
        }

        var storedSession = new StoredAuthenticationSession
        {
            AccessToken = session.AccessToken,
            RefreshToken = session.RefreshToken,
            TokenType = session.TokenType ?? "bearer",
            CreatedAt = session.CreatedAt,
            ExpiresIn = session.ExpiresIn,
            UserId = session.User?.Id ?? string.Empty,
            Email = session.User?.Email ?? string.Empty
        };

        var sessionData =
            JsonSerializer.Serialize(storedSession);

        lock (syncLock)
        {
            cachedSessionData = sessionData;

            QueueWrite(() =>
                secureSessionStorage.SaveSessionAsync(
                    sessionData));
        }

        Debug.WriteLine(
            "[SessionPersistence] Session save queued.");
    }

    /// <summary>
    /// Deserialises the cached storage model and
    /// reconstructs the Supabase authentication session.
    /// </summary>
    public Session? LoadSession()
    {
        lock (syncLock)
        {
            if (string.IsNullOrWhiteSpace(cachedSessionData))
                return null;

            var storedSession =
                JsonSerializer.Deserialize
                    <StoredAuthenticationSession>(
                        cachedSessionData);

            if (storedSession is null ||
                string.IsNullOrWhiteSpace(
                    storedSession.AccessToken) ||
                string.IsNullOrWhiteSpace(
                    storedSession.RefreshToken))
            {
                return null;
            }

            return new Session
            {
                AccessToken = storedSession.AccessToken,
                RefreshToken = storedSession.RefreshToken,
                TokenType = storedSession.TokenType,
                CreatedAt = storedSession.CreatedAt,
                ExpiresIn = storedSession.ExpiresIn,

                User = string.IsNullOrWhiteSpace(
                    storedSession.UserId)
                    ? null
                    : new User
                    {
                        Id = storedSession.UserId,
                        Email = storedSession.Email
                    }
            };
        }
    }

    /// <summary>
    /// Clears the cached session and schedules removal
    /// from secure device storage.
    /// </summary>
    public void DestroySession()
    {
        lock (syncLock)
        {
            cachedSessionData = null;

            QueueWrite(() =>
            {
                secureSessionStorage.RemoveSession();

                return Task.CompletedTask;
            });
        }

        Debug.WriteLine(
            "[SessionPersistence] Session removal queued.");
    }

    /// <summary>
    /// Waits for scheduled storage operations to complete.
    /// </summary>
    public Task FlushAsync()
    {
        lock (syncLock)
        {
            return pendingWrite;
        }
    }

    /// <summary>
    /// Schedules storage operations sequentially to
    /// preserve their execution order.
    /// </summary>
    private void QueueWrite(Func<Task> operation)
    {
        var previousWrite = pendingWrite;

        pendingWrite = Task.Run(async () =>
        {
            try
            {
                await previousWrite;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[SessionPersistence] Previous write failed: " +
                    ex.GetType().Name);
            }

            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[SessionPersistence] Storage operation failed: " +
                    ex.GetType().Name);

                throw;
            }
        });
    }
}