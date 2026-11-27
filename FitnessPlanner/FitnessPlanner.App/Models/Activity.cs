using SQLite;

namespace FitnessPlanner.App.Models;

/// <summary>
/// Represents a physical activity recorded within the application.
/// </summary>
public class Activity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ActivityType { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.Now;

    public int DurationMinutes { get; set; }
}
