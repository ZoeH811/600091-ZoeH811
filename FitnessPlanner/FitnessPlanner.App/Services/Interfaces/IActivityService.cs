using FitnessPlanner.App.Models;

namespace FitnessPlanner.App.Services.Interfaces;

/// <summary>
/// Defines the operations required to manage recorded physical activities within the application.
/// </summary>
public interface IActivityService
{
    void AddActivity(Activity activity);

    IReadOnlyList<Activity> GetActivities();
}
