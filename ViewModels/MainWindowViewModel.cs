using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaPassword.ViewModels;
using Password;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _oneInfo = "";
    [ObservableProperty] private ObservableCollection<string> _personalInfo = new ObservableCollection<string>();
    [ObservableProperty] private string _error = "";

    public void CheckPassword(object? sender)
    {
        try
        {
            var password = new SecurePassword(Password, PersonalInfo);
            if (sender is not null)
            {
                if (sender is TextBlock block)
                {
                    block.Foreground = Brushes.Green;
                }
            }

            Error = "It is secure )))";
        }
        catch (Exception ex)
        {
            if (sender is not null)
            {
                if (sender is TextBlock block)
                {
                    block.Foreground = Brushes.Red;
                }
            }
            Error = ex.Message;
        }
    }

    public void AddPersonalInfo()
    {
        PersonalInfo.Add(OneInfo);
        OneInfo = string.Empty;
    }
}