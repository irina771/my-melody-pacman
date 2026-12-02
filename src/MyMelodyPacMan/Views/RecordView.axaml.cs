using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MyMelodyPacMan.Services;

namespace MyMelodyPacMan.Views;

public partial class RecordView : UserControl
{
    private readonly MainWindow? _mainWindow;

    public RecordView()
    {
        InitializeComponent();
        ShowScores();
    }

    public RecordView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        ShowScores();
    }

    private void ShowScores()
    {
        IReadOnlyList<ScoreEntry> scores = ScoreService.Instance.Load();

        HighScoreText.Text = scores.Count == 0 ? "0" : scores[0].Score.ToString();
        ScoresList.ItemsSource = scores
            .Take(5)
            .Select((entry, index) => $"{index + 1}.  {entry.Score}  ·  nivel {entry.Level}  ·  {entry.Player}")
            .ToList();

        EmptyScoresText.IsVisible = scores.Count == 0;
    }

    private void Start_Click(object? sender, RoutedEventArgs e)
    {
        _mainWindow?.ShowStart();
    }
}
