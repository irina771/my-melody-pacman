using Avalonia.Controls;
using Avalonia.Interactivity;
namespace capstone_Progra.Views;

public partial class RecordView : UserControl
{
    private readonly MainWindow? _mainWindow;

    public RecordView()
    {
        InitializeComponent();
    }

    public RecordView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }

    private void Start_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow?.ShowStart();
    }
}