using TaskManager.Domain;
using System.Collections.Generic;

namespace TaskManager.Application;

public interface ITaskService
{
    IEnumerable<TaskItem> GetAll();
    TaskItem Add(TaskItem task);
    TaskItem Complete(int id);
}
