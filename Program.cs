using System.Text.Json;

TaskManager tasks = new TaskManager();
TaskStorage storage = new TaskStorage();
TaskConsoleUI ui = new TaskConsoleUI();
try{
    List<TaskItem> storagedTasks = storage.LoadTasks();
    tasks.LoadTasks(storagedTasks);
    ui.Run(tasks, storage);
}
catch (JsonException)
{
    Console.WriteLine("Unable to load tasks. Application will close.");
    return;
}
catch (IOException)
{
    Console.WriteLine("A file access error occurred. Application will close.");
    return;
}

