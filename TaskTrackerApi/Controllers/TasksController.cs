using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Dtos;
using TaskTrackerApi.Repositories;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TasksController(ITaskRepository repository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<TaskResponse>> GetAll()
    {
        var tasks = repository.GetAll()
            .Select(TaskResponse.FromModel)
            .ToList();

        return Ok(tasks);
    }

    [HttpPost("bug")]
    public ActionResult<TaskResponse> CreateBugReport([FromBody] CreateBugReportTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.SeverityLevel))
        {
            return BadRequest("Title and severity level are required.");
        }

        var task = repository.AddBugReport(request.Title, request.SeverityLevel);

        return Created($"/api/tasks/{task.Id}", TaskResponse.FromModel(task));
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult CompleteTask(Guid id)
    {
        var completed = repository.Complete(id);

        return completed ? NoContent() : NotFound();
    }
}
