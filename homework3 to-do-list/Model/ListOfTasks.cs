using System.Collections.Generic;

namespace homework3_to_do_list.Model;

public class ListOfTasks
{
    public List<Task> GetTasks()
    {
        return new List<Task>
        {
            new Task("task1", 1),
            new Task("task2", 2),
        };
    }
}