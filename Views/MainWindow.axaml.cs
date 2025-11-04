using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaPassword.ViewModels;

namespace AvaloniaPassword.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnCheckPassword_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.CheckPassword(TextBlockError);
        }
    }

    private void OnAddPersonalInfo_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.AddPersonalInfo();
        }
    }
}