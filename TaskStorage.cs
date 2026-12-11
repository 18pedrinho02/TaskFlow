using System.Text.Json;

public class TaskStorage
{
    public void SaveTasks(IEnumerable<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks);
        var filePath = "tasks.json";
        var tempFilePath = "tasks.json.tmp";
        try{
            File.WriteAllText(tempFilePath, json);
            File.Move(tempFilePath, filePath, true);
        }
        catch (IOException)
        {
            Console.WriteLine("Unable to save the tasks file.");
            try{
                File.Delete(tempFilePath);
            }
            catch (IOException)
            {
                Console.WriteLine("Unable to delete the temporary file.");
            }
            throw;
        }
    }

    public List<TaskItem> LoadTasks()
    {
        var filePath = "tasks.json";
        if (!File.Exists(filePath))
        {
            return new List<TaskItem>();
        }
        try{
            string json = File.ReadAllText(filePath);
            List<TaskItem>? tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
            if(tasks != null)
            {
                return tasks;
            }
        return new List<TaskItem>();
        }
        catch(JsonException)
        {
            Console.WriteLine("The tasks file contains invalid JSON.");
            throw;
        }
        catch (IOException)
        {
            Console.WriteLine("Unable to read the tasks file.");
            throw;
        }

    }
}