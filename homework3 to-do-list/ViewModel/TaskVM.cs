namespace homework3_to_do_list.ViewModel;

public class TaskVM
{
    public string Name { get; set; }
    public bool IsChecked { get; set; }
    
    public int Number { get; set; }
    public TaskVM(string name, int number)
    {
        Name = name;
        Number = number;
        IsChecked = false;
    }
}