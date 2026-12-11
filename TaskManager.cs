
public class TaskManager
{
    private readonly List<TaskItem> tasks = new List<TaskItem>();

    
    // Add new Task
    public void AddTask(TaskItem newTask)
    {
        tasks.Add(newTask);
    }


    // Return all the tasks
    public IReadOnlyList<TaskItem> GetAllTasks()
    {
        return tasks.AsReadOnly();
    }


    // Remove Task
    public bool RemoveTask(TaskItem task)
    {
        return tasks.Remove(task);
    }


    // Search for a task
    public TaskItem? FindTask(string title)
    {
        var foundTask = tasks.Find(task => string.Equals(task.Title,title,StringComparison.OrdinalIgnoreCase));
        return foundTask;
    }

    // Search by priority
    public List<TaskItem> GetTasksByPriority(TaskPriority priority)
    {
        return tasks.Where(task => task.Priority == priority).ToList();
    }

    // Search by status
    public List<TaskItem> GetTasksByStatus(TaskStatus status)
    {
        return tasks.Where(task => task.Status == status).ToList();
    }

    // Order by priority(high to low)
    public List<TaskItem> OrderByPriority()
    {
        return tasks.OrderByDescending(task => task.Priority).ThenBy(task => task.Title).ToList();
    }

    public void LoadTasks(IEnumerable<TaskItem> loadTasks)
    {
        tasks.AddRange(loadTasks);
    }
}