using FitnessPlanner.App.Views;

namespace FitnessPlanner.App;

/// <summary>
/// Defines the navigation structure available to unauthenticated users, including account login and registration.
/// </summary>
public partial class AuthShell : Shell
{
    static AuthShell()
    {
        Routing.RegisterRoute(
            "register",
            typeof(RegisterPage));
    }

    /// <summary>
    /// Initialises the authentication shell.
    /// </summary>
    public AuthShell()
    {
        InitializeComponent();
    }
}