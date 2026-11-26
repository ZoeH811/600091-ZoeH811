namespace FitnessPlanner.Core.Models;

public class AuthenticationResult
{
    public bool IsSuccess { get; init; }

    public AuthenticatedUser? User { get; init; }

    public string? ErrorMessage { get; init; }

    public static AuthenticationResult Success(
        AuthenticatedUser user)
    {
        return new AuthenticationResult
        {
            IsSuccess = true,
            User = user
        };
    }

    public static AuthenticationResult Failure(
        string errorMessage)
    {
        return new AuthenticationResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}