using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using homework3_to_do_list.Model;

namespace homework3_to_do_list.ViewModel;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<TaskVM> ListOfTasksVM { get; set; }

    public RelayCommand AddCommand { get; }
    public RelayCommand RemoveCommand { get; }
    
    private ListOfTasks _listOfTasks = new ListOfTasks();
    
    private string? _name;
    public string? Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        AddCommand = new RelayCommand(_ => Add());
        RemoveCommand = new RelayCommand(Remove);
        
        var tasks = _listOfTasks.GetTasks();

        ListOfTasksVM = new ObservableCollection<TaskVM>(tasks.Select(x => new TaskVM(x.Name, x.Number)));
    }
    
    private void Remove(object? parameter)
    {
        if (parameter is TaskVM task)
        {
            ListOfTasksVM.Remove(task);
        }
    }

    private void Add()
    {
        ListOfTasksVM.Add(new TaskVM($"{Name}", ListOfTasksVM.Count + 1));
        Name = "";
    }



    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}