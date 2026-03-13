using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static IReadOnlyList<BugReportTask> GetHighSeverityIncompleteBugReports(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && IsHighSeverity(task))
            .OrderByDescending(task => task.CreatedAt)
            .ToList();
    }

    public static int GetTotalEstimatedHoursForIncompleteFeatureRequests(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);
    }

    private static bool IsHighSeverity(BugReportTask task) =>
        task.SeverityLevel.Equals("High", StringComparison.OrdinalIgnoreCase) ||
        task.SeverityLevel.Equals("Critical", StringComparison.OrdinalIgnoreCase);
}
