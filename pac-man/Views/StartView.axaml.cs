using Avalonia.Controls;
using Avalonia.Interactivity;

namespace capstone_Progra.Views;

public partial class StartView : UserControl
{
    private readonly MainWindow? _mainWindow;

    public StartView()
    {
        InitializeComponent();
    }

    public StartView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }

    private void Play_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow?.ShowGame();
    }
}
