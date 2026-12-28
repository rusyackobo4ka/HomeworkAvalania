using System;
using System.Windows.Input;

namespace homework3_to_do_list.ViewModel;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;

    public RelayCommand(Action<object?> execute) => _execute = execute;
    
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute.Invoke(parameter);

    public event EventHandler? CanExecuteChanged;
}