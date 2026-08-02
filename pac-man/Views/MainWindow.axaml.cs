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
    public void ShowGameOver()
    {
        MainContent.Content = new GameOverView(this);
    }
}
