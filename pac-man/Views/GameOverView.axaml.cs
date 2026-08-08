using Avalonia.Controls;
using Avalonia.Interactivity;

namespace capstone_Progra.Views;

public partial class GameOverView : UserControl
{
    private readonly MainWindow? _mainWindow;

    public GameOverView()
    {
        InitializeComponent();
    }

    public GameOverView(MainWindow mainWindow, int finalScore = 0)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        FinalScoreTextBlock.Text = finalScore.ToString();
    }

    private void PlayAgain_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow?.ShowGame();
    }

    private void MainMenu_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow?.ShowStart();
    }
}
