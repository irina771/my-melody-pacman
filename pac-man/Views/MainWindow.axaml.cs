using System;
using Avalonia.Controls;

namespace capstone_Progra.Views;

public partial class MainWindow : Window
{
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
    public void ShowGameOver(int score = 0)
    {
        MainContent.Content = new GameOverView(this, score);
    }
    
    public void ShowInstructions()
    {
        var instructionsWindow = new InstructionsView(this);
        instructionsWindow.ShowDialog(this);
    }
}
