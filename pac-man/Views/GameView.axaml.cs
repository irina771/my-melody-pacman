using Avalonia.Controls;

namespace capstone_Progra.Views;

public partial class GameView : UserControl
{
    private readonly MainWindow? _mainWindow;

    // Constructor para Avalonia / diseñador
    public GameView()
    {
        InitializeComponent();
    }

    // Constructor cuando navegas desde MainWindow
    public GameView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }
}