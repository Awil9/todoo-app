using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

[ApiController]
[Route("tasks")]
public class TodoController : ControllerBase
{
    private readonly AppDbContext _db;

    public TodoController(AppDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public IActionResult GetTasks()
    {
        var tasks = _db.Tasks.ToList();
        return Ok(tasks);
    }
    [HttpPost]
    public IActionResult CreateTask(TodoItem newTask)
    {
        _db.Tasks.Add(newTask);
        _db.SaveChanges();

        return CreatedAtAction(nameof(GetTasks), new {id = newTask.Id}, newTask);
    }
    [HttpDelete( "{id}" )]
    public IActionResult DeleteTask(int id)
    {
        var task = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }
        _db.Tasks.Remove(task);
        _db.SaveChanges();

        return Ok(task);
    }
    [HttpPut("{id}")]
    public IActionResult UpdateTask(int id, TodoItem task)
    {
        var existingTask = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask == null)
        {
            return NotFound();
        }
        existingTask.Title = task.Title;
        existingTask.IsDone = task.IsDone;

        _db.SaveChanges();
        return Ok(existingTask);
    }
}

