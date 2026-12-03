using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitnessPlanner.App.Data.Cloud.Models;

/// <summary>
/// Represents a user profile record stored within the Supabase PostgreSQL database.
/// </summary>
[Table("user_profiles")]
public class SupabaseUserProfile : BaseModel
{
    /// <summary>
    /// The unique identifier of the associated Supabase authentication account.
    /// </summary>
    [PrimaryKey("id", true)]
    public Guid Id { get; set; }

    [Column("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [Column("fitness_goal")]
    public string FitnessGoal { get; set; } = string.Empty;

    [Column("experience_level")]
    public string ExperienceLevel { get; set; } = string.Empty;

    [Column("training_days_per_week")]
    public int TrainingDaysPerWeek { get; set; }

    [Column("session_duration_minutes")]
    public int SessionDurationMinutes { get; set; }

    [Column("training_location")]
    public string TrainingLocation { get; set; } = string.Empty;

    [Column("is_onboarding_completed")]
    public bool IsOnboardingCompleted { get; set; }
}