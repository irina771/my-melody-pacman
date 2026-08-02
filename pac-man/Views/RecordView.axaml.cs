using Avalonia.Controls;

namespace capstone_Progra.Views;

public partial class RecordView : UserControl
{
    private readonly MainWindow? _mainWindow;

    // Constructor para Avalonia / diseñador
    public RecordView()
    {
        InitializeComponent();
    }

    // Constructor para navegar desde MainWindow
    public RecordView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }
}