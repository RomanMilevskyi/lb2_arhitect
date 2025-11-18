namespace TaskManager.Domain;

public class User
{
    public int Id { get; set; }      // EF Core + JSON може встановлювати
    public string Name { get; set; } // EF Core + JSON може встановлювати

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    // Публічний конструктор для бізнес-логіки
    public User(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");
        Name = name;
    }

    // Публічний порожній конструктор для EF Core і JSON
    public User() { }

    // БІзнес-метод
    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name cannot be empty");
        Name = newName;
    }
}
