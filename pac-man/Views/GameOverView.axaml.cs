using Avalonia.Controls;

namespace capstone_Progra.Views;

public partial class GameOverView : UserControl
{
    private readonly MainWindow? _mainWindow;

    public GameOverView()
    {
        InitializeComponent();
    }

    public GameOverView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
    }
}
