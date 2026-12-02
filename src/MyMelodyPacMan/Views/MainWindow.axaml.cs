using System;
using Avalonia.Controls;
using MyMelodyPacMan.Services;

namespace MyMelodyPacMan.Views;

public partial class MainWindow : Window
{
    /// <summary>Servicio de audio compartido por todas las vistas.</summary>
    public IAudioService Audio { get; } = new AudioService();

    public MainWindow()
    {
        InitializeComponent();

        MainContent.Content = new StartView(this);
    }

    public void ShowGame()
    {
        MainContent.Content = new GameView(this);
    }

    public void ShowStart()
    {
        MainContent.Content = new StartView(this);
    }

    public void ShowRecords()
    {
        MainContent.Content = new RecordView(this);
    }
    public void ShowGameOver(int score = 0, int level = 1)
    {
        MainContent.Content = new GameOverView(this, score, level);
    }
    
    public void ShowInstructions()
    {
        var instructionsWindow = new InstructionsView(this);
        instructionsWindow.ShowDialog(this);
    }
}
