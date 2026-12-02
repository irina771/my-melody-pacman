using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MyMelodyPacMan.Services;

namespace MyMelodyPacMan.Views;

public partial class GameOverView : UserControl
{
    private readonly MainWindow? _mainWindow;
    private readonly IAudioService? _audioService;

    public GameOverView()
    {
        InitializeComponent();
    }

    public GameOverView(MainWindow mainWindow, int finalScore = 0, int level = 1)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _audioService = mainWindow.Audio;
        FinalScoreTextBlock.Text = finalScore.ToString();

        ScoreService.Instance.AddScore(Environment.UserName, finalScore, level);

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
