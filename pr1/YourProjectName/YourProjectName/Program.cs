using Microsoft.EntityFrameworkCore;
using TaskManager.Application;
using TaskManager.Infrastructure;
using TaskManager.Domain;

var builder = WebApplication.CreateBuilder(args);

// Додаємо DbContext з InMemory для тесту
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TaskDb"));

// Додаємо сервіси
builder.Services.AddScoped<ITaskService, TaskService>();

// Додаємо контролери та конфігуруємо JSON для ReferenceHandler.Preserve
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Додаємо Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Створюємо початкові дані
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Users.Any())
    {
        db.Users.Add(new User("Admin"));
        db.SaveChanges();
    }
}

// Конфігурація Swagger та середовища
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
