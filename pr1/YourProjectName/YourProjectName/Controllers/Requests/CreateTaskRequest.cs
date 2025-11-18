namespace TaskManager.Controllers.Requests;

public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public int UserId { get; set; }
}
