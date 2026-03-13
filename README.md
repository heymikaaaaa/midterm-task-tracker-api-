# Task Tracker API

ASP.NET Core Web API project for the midterm assignment "Task Management System" microservice.

## Implemented Requirements

- `BaseTask` abstract class with encapsulated `Id` and `CreatedAt`
- `BugReportTask` and `FeatureRequestTask` derived classes
- delegate and `OnTaskCompleted` event
- `TaskFilterService` with LINQ-based filtering and aggregation
- `ITaskRepository` with in-memory implementation
- `TasksController` with required endpoints
- dependency injection configuration
- `Dockerfile` with multi-stage build
- `docker-compose.yml`
- architecture note for future `NotificationService`

## Endpoints

- `GET /api/tasks`
- `POST /api/tasks/bug`
- `PUT /api/tasks/{id}/complete`

## Example Request

```http
POST /api/tasks/bug
Content-Type: application/json

{
  "title": "Payment page throws 500",
  "severityLevel": "High"
}
```

## Run Locally

Once the .NET 8 SDK is installed:

```bash
cd TaskTrackerApi
dotnet restore
dotnet run
```

## Run with Docker

```bash
docker compose up --build
```
