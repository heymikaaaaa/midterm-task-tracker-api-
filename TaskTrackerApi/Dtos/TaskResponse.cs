using TaskTrackerApi.Models;

namespace TaskTrackerApi.Dtos;

public sealed record TaskResponse(
    Guid Id,
    string Title,
    DateTime CreatedAt,
    bool IsCompleted,
    string Type,
    string? SeverityLevel,
    int? EstimatedHours)
{
    public static TaskResponse FromModel(BaseTask task) =>
        task switch
        {
            BugReportTask bug => new TaskResponse(
                bug.Id,
                bug.Title,
                bug.CreatedAt,
                bug.IsCompleted,
                nameof(BugReportTask),
                bug.SeverityLevel,
                null),
            FeatureRequestTask feature => new TaskResponse(
                feature.Id,
                feature.Title,
                feature.CreatedAt,
                feature.IsCompleted,
                nameof(FeatureRequestTask),
                null,
                feature.EstimatedHours),
            _ => new TaskResponse(
                task.Id,
                task.Title,
                task.CreatedAt,
                task.IsCompleted,
                task.GetType().Name,
                null,
                null)
        };
}
