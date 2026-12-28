namespace homework3_to_do_list.Model;

public class Task
{
    public string Name { get; set; }
    public bool IsChecked { get; set; }
    
    public int Number { get; set; }
    public Task(string name, int number)
    {
        Name = name;
        Number = number;
        IsChecked = false;
    }
}