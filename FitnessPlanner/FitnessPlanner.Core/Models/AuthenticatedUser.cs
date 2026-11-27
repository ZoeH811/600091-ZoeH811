namespace FitnessPlanner.Core.Models;

/// <summary>
/// Represents the identity of a successfully authenticated user.
/// </summary>
public class AuthenticatedUser
{
    public string UserId { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;
}