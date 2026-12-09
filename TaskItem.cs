using System.Data.Common;
using System.Dynamic;

public class TaskItem
{
    public string Title { get; private set; }
    public string Description { get; private set; }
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
        if (!Enum.IsDefined(newPriority))
        {
            throw new ArgumentException("Invalid priority.");
        }

        Priority = newPriority;
    }

    public void ChangeStatus(TaskStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            throw new ArgumentException("Invalid Status.");
        }
        
        Status = newStatus;
    }

    public void ChangeTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("Title cannot be empty.");
        }
        Title=newTitle;
    }

    public void ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
        {
            throw new ArgumentException("Description cannot be empty.");
        }
        Description = newDescription;
    }

}