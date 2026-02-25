using Microsoft.AspNetCore.Mvc;
using toDoList.Models;

namespace toDoList.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
private static string _filePath = "tasks.json";

private List<TodoTask> LoadTasks()
{
    if (!System.IO.File.Exists(_filePath)) return new List<TodoTask>();
    var json = System.IO.File.ReadAllText(_filePath);
    return System.Text.Json.JsonSerializer.Deserialize<List<TodoTask>>(json) ?? new List<TodoTask>();
}

private void SaveTasks(List<TodoTask> tasks)
{
    var json = System.Text.Json.JsonSerializer.Serialize(tasks);
    System.IO.File.WriteAllText(_filePath, json);
}

  [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(LoadTasks());
    }

    [HttpPost]
    public IActionResult Create(TodoTask newTask)
    {
        var tasks = LoadTasks();
        
        // ID Logic: If list is empty, ID is 1. Otherwise, Max ID + 1.
        newTask.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
        
        tasks.Add(newTask);
        SaveTasks(tasks);
        
        return Ok(newTask);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var tasks = LoadTasks();
        var taskToRemove = tasks.FirstOrDefault(t => t.Id == id);
        
        if (taskToRemove == null) return NotFound();

        tasks.Remove(taskToRemove);
        SaveTasks(tasks);
        
        return NoContent(); // Success, but nothing to show back
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        var tasks = LoadTasks();
        var taskToUpdate = tasks.FirstOrDefault(t => t.Id == id);

        if (taskToUpdate == null) return NotFound();

        // Toggle the completion status
        taskToUpdate.IsDone = !taskToUpdate.IsDone;

        SaveTasks(tasks);

        return Ok(taskToUpdate);
}

}