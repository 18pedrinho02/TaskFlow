TaskManager tasks = new TaskManager();
bool isRunning = true;
static void DisplayTask(TaskItem task)
{
    Console.WriteLine($"Title: {task.Title}");
    Console.WriteLine($"Description: {task.Description}");
    Console.WriteLine($"Priority: {task.Priority}");
    Console.WriteLine($"Status: {task.Status}");
    Console.WriteLine("----------------------");
}
static void DisplayTasks(IEnumerable<TaskItem> tasks)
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
            Console.WriteLine("Remove Task selected");
            Console.WriteLine("Enter the title of the task you want to remove:");
            string? titleToRemove = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(titleToRemove))
            {
                Console.WriteLine("Title cannot be empty!");
                break;
            }
            TaskItem? taskToRemove = tasks.FindTask(titleToRemove);

            if(taskToRemove == null)
            {
                Console.WriteLine("Task not found!");
            }
            else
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
            Console.WriteLine("Find Task selected");
            Console.WriteLine("Enter the title of the task you want to find:");
            string? titleToFind = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(titleToFind))
            {
                Console.WriteLine("Title cannot be empty!");
                break;
            }

            TaskItem? taskToFind = tasks.FindTask(titleToFind);

            if(taskToFind == null)
            {
                Console.WriteLine("Task not found!");
            }
            else
            {
                DisplayTask(taskToFind);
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

            TaskStatus selectedStatus = TaskStatus.Pending ;

            bool validStatus = true;

            switch (statusInput)
            {
                case "1":
                    selectedStatus = TaskStatus.Pending;
                    break;

                case "2":
                    selectedStatus = TaskStatus.InProgress;
                    break;

                case "3":
                    selectedStatus = TaskStatus.Completed;
                    break;

                case "4":
                    selectedStatus = TaskStatus.Cancelled;
                    break;

                default:
                    Console.WriteLine("Invalid status!");
                    validStatus = false;
                    break;
            }

            if (!validStatus)
            {
                break;
            }

            List<TaskItem> filteredTasks = tasks.GetTasksByStatus(selectedStatus);

            DisplayTasks(filteredTasks);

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

            TaskPriority selectedPriority = TaskPriority.Normal ;

            bool validPriority = true;

            switch (priorityInput)
            {
                case "1":
                    selectedPriority = TaskPriority.Low;
                    break;

                case "2":
                    selectedPriority = TaskPriority.Normal;
                    break;

                case "3":
                    selectedPriority = TaskPriority.High;
                    break;

                case "4":
                    selectedPriority = TaskPriority.Critical;
                    break;

                default:
                    Console.WriteLine("Invalid priotity!");
                    validPriority = false;
                    break;
            }

            if (!validPriority)
            {
                break;
            }

            List<TaskItem> filteredTasksPriority = tasks.GetTasksByPriority(selectedPriority);

            DisplayTasks(filteredTasksPriority);


            break;

        case "7":
            Console.WriteLine("1-Edit title");
            Console.WriteLine("2-Edit description");
            Console.WriteLine("3-Edit priority");
            Console.WriteLine("4-Edit status");
            Console.WriteLine("5-Exit");
            string? editTaskOption = Console.ReadLine();
            switch (editTaskOption)
            {
                case "1":
                Console.WriteLine("Write the title of the task you want to change:");
                string? taskToChangeTitle = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(taskToChangeTitle))
                {
                    Console.WriteLine("Title cannot be empty!");
                }else{
                    TaskItem? taskToChangeTitleExists = tasks.FindTask(taskToChangeTitle);
                    if(taskToChangeTitleExists != null)
                        {
                            Console.WriteLine("Enter the new title:");
                            string? newTitle = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newTitle))
                            {
                                    Console.WriteLine("New title cannot be empty!");
                            }else{
                                try
                                {
                                    taskToChangeTitleExists.ChangeTitle(newTitle);
                                    Console.WriteLine("Title updated successfully!");
                                }catch(ArgumentException ex)
                                {
                                    Console.WriteLine("Error: " + ex.Message);
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Task not found!");
                        }
                }
                break;

                case "2":
                    Console.WriteLine("Enter the title of the task you want to change the description");
                    string? taskToChangeDescription = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(taskToChangeDescription))
                    {
                        Console.WriteLine("Title cannot be empty");
                    }
                    else
                    {
                        TaskItem? taskToChangeDescriptionExists = tasks.FindTask(taskToChangeDescription);
                        if(taskToChangeDescriptionExists != null)
                        {
                            Console.WriteLine("Enter the new description:");
                            string? newDescription = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newDescription))
                            {
                                Console.WriteLine("Description cannot be empty!");
                            }
                            else
                            {
                                taskToChangeDescriptionExists.ChangeDescription(newDescription);
                                Console.WriteLine("Description updated successfully!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Task not found!");
                        }
                    }
                break;

                case "3":
                Console.WriteLine("Enter the title of the task you want do change priority:");
                string? taskToChangePriority = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(taskToChangePriority))
                    {
                        Console.WriteLine("Title cannot be empty!");
                    }
                    else
                    {
                        TaskItem? taskToChangePriorityExists = tasks.FindTask(taskToChangePriority);
                        if(taskToChangePriorityExists != null)
                        {
                            Console.WriteLine("Options:");
                            Console.WriteLine("1-Low");
                            Console.WriteLine("1-Normal");
                            Console.WriteLine("1-High");
                            Console.WriteLine("1-Critical");
                            string? taskToChangePriorityOption = Console.ReadLine();
                            switch (taskToChangePriorityOption)
                            {
                                case "1":
                                    taskToChangePriorityExists.ChangePriority(TaskPriority.Low);
                                break;

                                case "2":
                                    taskToChangePriorityExists.ChangePriority(TaskPriority.Normal);
                                break;

                                case "3":
                                    taskToChangePriorityExists.ChangePriority(TaskPriority.High);
                                break;

                                case "4":
                                    taskToChangePriorityExists.ChangePriority(TaskPriority.Critical);
                                break;

                                default:
                                    Console.WriteLine("Option not valid!");
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Task not found!");
                        }
                    }
                break;

                default:
                break;
            }
            break;

        case "8":
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid option");
            break;
    }
}
