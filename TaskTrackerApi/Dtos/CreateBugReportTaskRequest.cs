namespace TaskTrackerApi.Dtos;

public sealed record CreateBugReportTaskRequest(string Title, string SeverityLevel);
