using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application;
using TaskManager.Domain;
using TaskManager.Infrastructure;
using TaskManager.Controllers.Requests;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly AppDbContext _db;

    public TaskController(ITaskService taskService, AppDbContext db)
    {
        _taskService = taskService;
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_taskService.GetAll());

    [HttpPost]
    public IActionResult Create(CreateTaskRequest request)
    {
        var user = _db.Users.Find(request.UserId);
        if (user == null)
            return BadRequest("User not found");

        var task = new TaskItem(request.Title, user);
        _taskService.Add(task);

        return Ok(task);
    }

    [HttpPatch("{id}/complete")]
    public IActionResult Complete(int id)
    {
        try
        {
            var task = _taskService.Complete(id);
            return Ok(task);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}
