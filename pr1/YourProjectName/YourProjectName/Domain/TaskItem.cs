namespace TaskManager.Domain;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsCompleted { get; private set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    // Конструктор для бізнес-логіки
    public TaskItem(string title, User user)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");
        Title = title;
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserId = user.Id;
        IsCompleted = false;
    }

    // Публічний конструктор для EF Core / JSON
    public TaskItem() { }

    // Бізнес-методи
    public void Complete() => IsCompleted = true;

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");
        Title = title;
    }
}
