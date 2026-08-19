using Avalonia.Controls;
using Avalonia.Interactivity;
using capstone_Progra.Services;

namespace capstone_Progra.Views;

public partial class GameOverView : UserControl
{
    private readonly MainWindow? _mainWindow;
    private readonly IAudioService? _audioService;

    public GameOverView()
    {
        InitializeComponent();
    }

    public GameOverView(MainWindow mainWindow, int finalScore = 0)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _audioService = new AudioService();
        FinalScoreTextBlock.Text = finalScore.ToString();
        
        AttachedToVisualTree += (s, e) => _audioService.PlayGameOverMusic();
        DetachedFromVisualTree += (s, e) => _audioService.StopGameOverMusic();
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
