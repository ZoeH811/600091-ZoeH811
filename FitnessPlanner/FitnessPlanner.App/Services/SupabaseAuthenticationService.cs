using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.Core.Interfaces;
using FitnessPlanner.Core.Models;
using System.Diagnostics;

namespace FitnessPlanner.App.Services;

/// <summary>
/// Provides cloud-based authentication functionality using the Supabase authentication provider.
/// </summary>
public class SupabaseAuthenticationService : IAuthenticationService
{
    private readonly Supabase.Client supabase;
    private readonly SupabaseInitializer supabaseInitializer;
    private readonly SupabaseSessionPersistence sessionPersistence;

    /// <summary>
    /// Initialises a new instance of the Supabase authentication service.
    /// </summary>
    public SupabaseAuthenticationService(Supabase.Client supabase, SupabaseInitializer supabaseInitializer, SupabaseSessionPersistence sessionPersistence)
    {
        this.supabase = supabase;
        this.supabaseInitializer = supabaseInitializer;
        this.sessionPersistence = sessionPersistence;
    }

    /// <summary>
    /// Registers a new user account using Supabase Authentication.
    /// </summary>
    public async Task<AuthenticationResult> RegisterAsync( string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return AuthenticationResult.Failure("An email address is required.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return AuthenticationResult.Failure("A password is required.");
        }

        try
        {
            await supabaseInitializer.InitializeAsync();

            if (supabase.Auth.CurrentSession is not null)
            {
                return AuthenticationResult.Failure("Log out before registering another account.");
            }

            var session = await supabase.Auth.SignUp( email.Trim(), password);

            if (session?.User is null || supabase.Auth.CurrentSession is null)
            {
                return AuthenticationResult.Failure( "No authenticated session was established. " + "Check whether email verification is required.");
            }

            // Await secure persistence of the authenticated session
            await sessionPersistence.FlushAsync();

            var user = new AuthenticatedUser
            {
                UserId = session.User.Id!,
                Email = session.User.Email ?? email.Trim()
            };

            return AuthenticationResult.Success(user);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine( $"[Authentication] Registration failed: " + $"{ex.GetType().Name}");

            return AuthenticationResult.Failure( "Unable to complete registration. " + "Please check your details and try again.");
        }
    }

    /// <summary>
    /// Authenticates an existing user using their email address and password.
    /// </summary>
    public async Task<AuthenticationResult> LoginAsync( string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return AuthenticationResult.Failure( "An email address and password are required.");
        }

        try
        {
            await supabaseInitializer.InitializeAsync();

            if (supabase.Auth.CurrentSession is not null)
            {
                return AuthenticationResult.Failure( "An account is already signed in.");
            }

            var session = await supabase.Auth.SignIn( email.Trim(), password);

            if (session?.User is null || supabase.Auth.CurrentSession is null)
            {
                return AuthenticationResult.Failure( "Unable to establish an authenticated session.");
            }

            // Await secure persistence before reporting success.
            await sessionPersistence.FlushAsync();

            var user = new AuthenticatedUser
            {
                UserId = session.User.Id!,
                Email = session.User.Email ?? email.Trim()
            };

            return AuthenticationResult.Success(user);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine( $"[Authentication] Login failed: " + $"{ex.GetType().Name}");

            return AuthenticationResult.Failure( "Unable to sign in. Check your credentials " + "and internet connection.");
        }
    }

    /// <summary>
    /// Ends the current Supabase authentication session.
    /// </summary>
    public async Task LogoutAsync()
    {
        await supabaseInitializer.InitializeAsync();

        if (supabase.Auth.CurrentSession is not null)
        {
            await supabase.Auth.SignOut();
        }

        // Ensure persisted credentials are removed.
        sessionPersistence.DestroySession();

        // Await completion of secure storage removal.
        await sessionPersistence.FlushAsync();

        Debug.WriteLine(
            "[Authentication] Logout and session removal completed.");
    }

    /// <summary>
    /// Retrieves the identity associated with the current Supabase authentication session.
    /// </summary>
    public async Task<AuthenticatedUser?> GetCurrentUserAsync()
    {
        await supabaseInitializer.InitializeAsync();

        var user = supabase.Auth.CurrentUser;

        if (user is null || supabase.Auth.CurrentSession is null || string.IsNullOrWhiteSpace(user.Id))
        {
            return null;
        }

        return new AuthenticatedUser
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty
        };
    }
}