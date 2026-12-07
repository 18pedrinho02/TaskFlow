
try
{
    
    TaskManager manager = new TaskManager();

    TaskItem task1 = new TaskItem("Learn C#", "Study classes and objects");
    TaskItem task2 = new TaskItem("Practice SQL", "Learn basic queries");
    TaskItem task3 = new TaskItem("Task3", "Learn basic queries");
    TaskItem task4 = new TaskItem("Task4", "Learn basic queries");

    task1.ChangePriority(TaskPriority.High);
    task3.ChangePriority(TaskPriority.Low);
    task4.ChangePriority(TaskPriority.Critical);
    manager.AddTask(task1);
    manager.AddTask(task2);
    manager.AddTask(task3);
    manager.AddTask(task4);

    var orderByPriority = manager.OrderByPriority();
    foreach(TaskItem task in orderByPriority)
    {
        Console.WriteLine(task.Title + "/" + task.Priority);
    }
    
}
catch(ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Task creation process finished.");
}

