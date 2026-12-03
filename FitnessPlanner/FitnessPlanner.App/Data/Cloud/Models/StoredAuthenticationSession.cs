namespace FitnessPlanner.App.Data.Cloud.Models;

/// <summary>
/// Represents the authentication session information persisted securely on the users device
/// </summary>
public class StoredAuthenticationSession
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "bearer";

    public DateTime CreatedAt { get; set; }

    public long ExpiresIn { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}