using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace capstone_Progra.Views;

public partial class InstructionsView : Window
{
    private readonly MainWindow? _mainWindow;

    public InstructionsView()
    {
        InitializeComponent();
    }

    public InstructionsView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
