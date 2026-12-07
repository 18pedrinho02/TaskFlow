using System.Dynamic;

public class TaskItem
{
    public string Title { get; set; }
    public string Description { get; set; }
    public TaskStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }

    public TaskItem(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.");
        }
        
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }
        
        Title = title;
        Description=description;
        Status = TaskStatus.Pending;
        Priority = TaskPriority.Normal;
    }

    public void CompleteTask()
    {
        Status = TaskStatus.Completed;
    }

    public void ChangePriority(TaskPriority newPriority)
    {
        Priority = newPriority;
    }


}