using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks;

    public InMemoryTaskRepository()
    {
        _tasks =
        [
            new BugReportTask("Login button does not respond", "High"),
            new BugReportTask("Profile page typo", "Low"),
            new FeatureRequestTask("Add export to CSV", 8),
            new FeatureRequestTask("Implement dark mode", 12)
        ];

        foreach (var task in _tasks)
        {
            task.OnTaskCompleted += LogCompletion;
        }
    }

    public IReadOnlyCollection<BaseTask> GetAll() => _tasks.AsReadOnly();

    public BugReportTask AddBugReport(string title, string severityLevel)
    {
        var task = new BugReportTask(title, severityLevel);
        task.OnTaskCompleted += LogCompletion;

        _tasks.Add(task);
        return task;
    }

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(task => task.Id == id);

    public bool Complete(Guid id)
    {
        var task = GetById(id);
        if (task is null)
        {
            return false;
        }

        task.CompleteTask();
        return true;
    }

    private static void LogCompletion(BaseTask task)
    {
        Console.WriteLine($"Task completed: {task.Id} | {task.Title} | {task.CreatedAt:O}");
    }
}
