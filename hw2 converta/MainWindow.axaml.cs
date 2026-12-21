using Avalonia.Controls;
using hw2_converta.ViewModel;

namespace hw2_converta;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}