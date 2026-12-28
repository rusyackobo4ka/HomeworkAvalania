using Avalonia.Controls;
using homework3_to_do_list.ViewModel;

namespace homework3_to_do_list;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}