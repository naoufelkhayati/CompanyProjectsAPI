var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
   app.MapOpenApi();
   app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "My API V1"
        );
    });
//}

var tasks = new List<TaskItem>
{
    new(1, "Configure the Docker Environment", "In Progress", "High"),
    new(2, "Write the GitHub Actions Workflow", "To Do", "Urgent"),
    new(3, "Test the DB Persistence", "Done", "Medium")
};

// Endpoint de santé (Health check)
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "TasksApi", timestamp = DateTime.UtcNow }));

// Endpoints API
app.MapGet("/api/tasks/all", () => Results.Ok(tasks));

app.MapGet("/api/tasks/{id:int}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    return task is not null ? Results.Ok(task) : Results.NotFound(new { message = $"Task {id} Not Found" });
});

app.MapPost("/api/tasks/create", (TaskItem task) =>
{
    var nextId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
    var newTask = task with { Id = nextId };

    tasks.Add(newTask);

    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});

app.Run();

public record TaskItem(int Id, string Title, string Status, string Priority);
public partial class Program { }