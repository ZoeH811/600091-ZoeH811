namespace FitnessPlanner.Core.Constants;

/// <summary>
/// Defines the supported fitness preference values used throughout the application
/// </summary>
public static class FitnessPreferenceOptions
{
    public static IReadOnlyList<string> FitnessLevels { get; } = Array.AsReadOnly(new[]
        {
            "Beginner",
            "Intermediate",
            "Advanced"
        });

    public static IReadOnlyList<string> FitnessGoals { get; } = Array.AsReadOnly(new[]
        {
            "General Fitness",
            "Strength",
            "Muscle Gain",
            "Endurance",
            "Weight Management"
        });

    public static IReadOnlyList<string> TrainingLocations { get; } = Array.AsReadOnly(new[]
        {
            "Gym",
            "Home",
            "Both"
        });

    public const int MinimumTrainingDays = 1;

    public const int MaximumTrainingDays = 7;

    public const int MinimumSessionMinutes = 10;

    public const int MaximumSessionMinutes = 240;
}