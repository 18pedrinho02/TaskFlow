public class TaskConsoleUI
{
    public void DisplayTask(TaskItem task)
    {
        Console.WriteLine($"Title: {task.Title}");
        Console.WriteLine($"Description: {task.Description}");
        Console.WriteLine($"Priority: {task.Priority}");
        Console.WriteLine($"Status: {task.Status}");
        Console.WriteLine("----------------------");
    }
    public void DisplayTasks(IEnumerable<TaskItem> tasks)
    {
        if (!tasks.Any())
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        foreach (TaskItem task in tasks)
        {
            DisplayTask(task);
        }
    }
    public TaskItem? FindTaskOrNotify(TaskManager tasks)
    {
        Console.WriteLine("Enter the title of the task:");
        string? title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty!");
            return null;
        }
        
        TaskItem? titleExists = tasks.FindTask(title);
        if (titleExists  != null)
        {
            return titleExists;
        }
            
        Console.WriteLine("Task not found!");
        return null;
            
    }


    public void Run(TaskManager tasks, TaskStorage storage)
    {
        bool isRunning = true;

        while (isRunning)
{
        Console.WriteLine("TaskFlow");
        Console.WriteLine("1-Add Task");
        Console.WriteLine("2-Remove Task");
        Console.WriteLine("3-List Tasks");
        Console.WriteLine("4-Find Task");
        Console.WriteLine("5-Filter By Status");
        Console.WriteLine("6-Filter By Priority");
        Console.WriteLine("7-Edit task");
        Console.WriteLine("8-Exit");
        string? option = Console.ReadLine();
        switch (option)
        {
            case "1":
                Console.WriteLine("Add Task selected");
                Console.WriteLine("Task Title:");
                string? title = Console.ReadLine();
                Console.WriteLine("Task description:");
                string? description = Console.ReadLine();

                try{
                    TaskItem task1 = new TaskItem(title, description);
                    tasks.AddTask(task1);
                }
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

            case "2":
                TaskItem? taskToRemove = FindTaskOrNotify(tasks);
                if (taskToRemove != null)
                {
                    tasks.RemoveTask(taskToRemove);
                    Console.WriteLine("Task removed successfully!");
                }
                
                break;
                
            case "3":
                var allTasks = tasks.GetAllTasks();
                DisplayTasks(allTasks);
                break;

            case "4":
                TaskItem? titleToFind = FindTaskOrNotify(tasks);

                if (titleToFind != null)
                {
                    DisplayTask(titleToFind);            
                }
                
                break;

            case "5":
                Console.WriteLine("Filter by status selected");

                Console.WriteLine("Available statuses:");
                Console.WriteLine("1 - Pending");
                Console.WriteLine("2 - InProgress");
                Console.WriteLine("3 - Completed");
                Console.WriteLine("4 - Cancelled");

                Console.WriteLine("Choose a status(select the number):");
                string? statusInput = Console.ReadLine();

                bool statusInputIsValid = Enum.TryParse(statusInput, out TaskStatus taskStatus);
                if (statusInputIsValid && Enum.IsDefined(taskStatus))
                {
                    List<TaskItem> taskFilteredByStatus = tasks.GetTasksByStatus(taskStatus);
                    DisplayTasks(taskFilteredByStatus);
                }
                else
                {
                    Console.WriteLine("Option not valid!");
                }

                break;

            case "6":
                Console.WriteLine("Filter Task by priority selected");

                Console.WriteLine("Available priorities:");
                Console.WriteLine("1 - Low");
                Console.WriteLine("2 - Normal");
                Console.WriteLine("3 - High");
                Console.WriteLine("4 - Critical");

                Console.WriteLine("Choose a priority(select the number):");
                string? priorityInput = Console.ReadLine();

                bool priorityInputIsValid = Enum.TryParse(priorityInput, out TaskPriority taskPriority);

                if (priorityInputIsValid && Enum.IsDefined(taskPriority))
                {
                    List<TaskItem> filteredByPriority = tasks.GetTasksByPriority(taskPriority);
                    DisplayTasks(filteredByPriority);
                }
                else
                {
                    Console.WriteLine("Option not valid!");
                }


                break;

            case "7":
                Console.WriteLine("1-Edit title");
                Console.WriteLine("2-Edit description");
                Console.WriteLine("3-Edit priority");
                Console.WriteLine("4-Edit status");
                string? editTaskOption = Console.ReadLine();
                switch (editTaskOption)
                {
                    case "1":
                        TaskItem? taskToChangeTitle = FindTaskOrNotify(tasks);
                        if(taskToChangeTitle != null)
                        {
                            Console.WriteLine("Enter the new Title");
                            string? newTitle = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newTitle))
                            {
                                Console.WriteLine("New title cannot be empty!");
                            }
                            else
                            {
                                taskToChangeTitle.ChangeTitle(newTitle);
                                Console.WriteLine("Title updated successfully!");
                            }
                        }

                    break;

                    case "2":
                        TaskItem? taskToChangeDescription = FindTaskOrNotify(tasks);
                        if (taskToChangeDescription != null)
                        {
                            Console.WriteLine("Enter the new description:");
                            string? newDescription = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newDescription))
                            {
                                Console.WriteLine("New description cannot be empty!");
                            }
                            else
                            {
                                taskToChangeDescription.ChangeDescription(newDescription);
                                Console.WriteLine("Description updated successfully!");
                            }
                        }
                    break;

                    case "3":
                    TaskItem? taskToChangePriority = FindTaskOrNotify(tasks);
                        if (taskToChangePriority != null)
                        {
                                Console.WriteLine("Options:");
                                Console.WriteLine("1-Low");
                                Console.WriteLine("2-Normal");
                                Console.WriteLine("3-High");
                                Console.WriteLine("4-Critical");
                                string? taskToChangePriorityOption = Console.ReadLine();
                                bool result = Enum.TryParse(taskToChangePriorityOption, out TaskPriority priority);
                            if (result && Enum.IsDefined(priority))
                            {
                                taskToChangePriority.ChangePriority(priority);
                                Console.WriteLine("Priority updated successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Option not valid!");
                            }
                                
                        }
                    break;

                    case "4":
                        TaskItem? taskToChangeStatus = FindTaskOrNotify(tasks);
                        if (taskToChangeStatus != null)
                        {
                                Console.WriteLine("Options:");
                                Console.WriteLine("1-Pending");
                                Console.WriteLine("2-In Progress");
                                Console.WriteLine("3-Completed");
                                Console.WriteLine("4-Cancelled");
                                string? taskToChangeStatusOption = Console.ReadLine();
                            
                                bool result = Enum.TryParse(taskToChangeStatusOption, out TaskStatus status);
                                if (result && Enum.IsDefined(status))
                                {
                                    taskToChangeStatus.ChangeStatus(status);
                                    Console.WriteLine("Status updated successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("Option not valid!");
                                }
                        }
                    break;

                    default:
                        Console.WriteLine("Option not valid!");
                    break;
                }
                break;

            case "8":
                var getAllTasks = tasks.GetAllTasks();
                try{
                    storage.SaveTasks(getAllTasks);
                    isRunning = false;
                }
                catch (IOException)
                {
                    Console.WriteLine("Unable to save the tasks.");
                }
                break;

            default:
                Console.WriteLine("Invalid option");
                break;
        }
    }
    }
}