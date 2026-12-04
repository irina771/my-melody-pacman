using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using MyMelodyPacMan.Models;
using MyMelodyPacMan.ViewModels;
using MyMelodyPacMan.Services;

namespace MyMelodyPacMan.Views;

public partial class GameView : UserControl
{
    private MainWindow? _mainWindow;
    private GameEngine _engine = new();
    private DispatcherTimer _timer = new();
    private GameViewModel _viewModel;
    private Bitmap? _pacmanOpen;
    private Bitmap? _pacmanClosed;
    private Bitmap? _frutillaBitmap;
    private Bitmap? _cupcakeBitmap;
    private Dictionary<string, Bitmap> _ghostBitmaps = new();

    public const double EntitySize = 22.0;
    private const double TileSize = 20.0;

    public GameView()
    {
        InitializeComponent();
        _viewModel = new GameViewModel(_engine, new AudioService());
        DataContext = _viewModel;
        InitGame();
    }

    public GameView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _viewModel = new GameViewModel(_engine, mainWindow.Audio);
        DataContext = _viewModel;
        InitGame();
    }

    private void InitGame()
    {
        LoadAssets();
        LoadMapFile();

        _engine.OnLivesChanged += UpdateLivesUI;
        _engine.OnGameOver += HandleGameOver;
        _engine.OnLevelChanged += HandleLevelChanged;
        _engine.OnLevelCompleted += HandleLevelCompleted;

        _timer.Interval = TimeSpan.FromMilliseconds(130);
        _timer.Tick += GameLoopTick;

        // Se ejecuta cuando el control se carga en la pantalla
        AttachedToVisualTree += (s, e) =>
        {
            GameCanvas.Focus();
            _timer.Start();
            UpdateLivesUI();
            RenderMap();
            _viewModel.OnMusic();
        };

        DetachedFromVisualTree += (s, e) =>
        {
            _timer.Stop();
            _viewModel.OffMusic();
        };

        KeyDown += OnKeyDown;
    }

    private void LoadAssets()
    {
        try
        {
            _pacmanOpen = new Bitmap(AssetLoader.Open(new Uri("avares://MyMelodyPacMan/Assets/image/melody-pacman_open.png")));
            _pacmanClosed = new Bitmap(AssetLoader.Open(new Uri("avares://MyMelodyPacMan/Assets/image/melody-pacman_closed.png")));
            _frutillaBitmap = new Bitmap(AssetLoader.Open(new Uri("avares://MyMelodyPacMan/Assets/image/frutilla.png")));
            _cupcakeBitmap = new Bitmap(AssetLoader.Open(new Uri("avares://MyMelodyPacMan/Assets/image/cupcake.png")));

            string[] kuromiFiles = { "kuromi1.png", "kuromi2.png", "kuromi3.png", "kuromi4.png" };
            foreach (var file in kuromiFiles)
            {
                _ghostBitmaps[file] = new Bitmap(AssetLoader.Open(new Uri($"avares://MyMelodyPacMan/Assets/image/{file}")));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error cargando los assets: {ex.Message}");
        }
    }

    private void LoadMapFile()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://MyMelodyPacMan/Assets/map1.txt"));
            using var reader = new StreamReader(stream);
            string content = reader.ReadToEnd();
            _engine.LoadMap(content);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error cargando el mapa: map1.txt: {ex.Message}");
        }
    }

    private void GameLoopTick(object? sender, EventArgs e)
    {
        _engine.Update();
        RenderMap();
    }

    private void UpdateLivesUI()
    {
        Life1.IsVisible = _engine.Lives >= 1;
        Life2.IsVisible = _engine.Lives >= 2;
        Life3.IsVisible = _engine.Lives >= 3;
    }

    private void HandleGameOver()
    {
        _timer.Stop();
        _mainWindow?.ShowGameOver(_engine.Score, _engine.Level);
    }

    private void HandleLevelChanged()
    {
        // Cada nivel acelera ligeramente el ritmo del juego.
        double milliseconds = Math.Max(80, 130 - ((_engine.Level - 1) * 10));
        _timer.Interval = TimeSpan.FromMilliseconds(milliseconds);

        RenderMap();
    }

    private void HandleLevelCompleted(int levelPoints)
    {
        _timer.Stop();

        LevelCompletedNumberText.Text = _engine.Level.ToString();
        LevelPointsText.Text = levelPoints.ToString();

        LevelCompleteOverlay.IsVisible = true;
        ContinueButton.Focus();
    }

    private void Continue_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        LevelCompleteOverlay.IsVisible = false;

        _engine.StartNextLevel();

        _timer.Start();
        GameCanvas.Focus();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Up:
            case Key.W:
                _engine.RequestDirection(0, -1);
                break;
            case Key.Down:
            case Key.S:
                _engine.RequestDirection(0, 1);
                break;
            case Key.Left:
            case Key.A:
                _engine.RequestDirection(-1, 0);
                break;
            case Key.Right:
            case Key.D:
                _engine.RequestDirection(1, 0);
                break;
        }
    }

    private void RenderMap()
    {
        GameCanvas.Children.Clear();

        // Dibujo Mapa (paredes, puntos y frutilla)
        for (int r = 0; r < GameEngine.Rows; r++)
        {
            for (int c = 0; c < GameEngine.Cols; c++)
            {
                double x = c * TileSize;
                double y = r * TileSize;

                TileType tile = _engine.Grid[r, c];
                switch (tile)
                {
                    case TileType.Wall:
                        var wall = new Border
                        {
                            Width = TileSize,
                            Height = TileSize,
                            Background = SolidColorBrush.Parse("#4E2B4B"),
                            BorderBrush = SolidColorBrush.Parse("#D485B0"),
                            BorderThickness = new Thickness(1),
                            CornerRadius = new CornerRadius(3)
                        };
                        Canvas.SetLeft(wall, x);
                        Canvas.SetTop(wall, y);
                        GameCanvas.Children.Add(wall);
                        break;

                    case TileType.SmallDot:
                        var smallDot = new Ellipse
                        {
                            Width = 6,
                            Height = 6,
                            Fill = SolidColorBrush.Parse("#FFC8DD")
                        };
                        Canvas.SetLeft(smallDot, x + (TileSize - 6) / 2);
                        Canvas.SetTop(smallDot, y + (TileSize - 6) / 2);
                        GameCanvas.Children.Add(smallDot);
                        break;

                    case TileType.BigDot:
                        var bigDot = new Ellipse
                        {
                            Width = 12,
                            Height = 12,
                            Fill = SolidColorBrush.Parse("#FF5C93")
                        };
                        Canvas.SetLeft(bigDot, x + (TileSize - 12) / 2);
                        Canvas.SetTop(bigDot, y + (TileSize - 12) / 2);
                        GameCanvas.Children.Add(bigDot);
                        break;

                    case TileType.Cherry:
                        if (_frutillaBitmap != null)
                        {
                            var cherryImg = new Image
                            {
                                Source = _frutillaBitmap,
                                Width = 18,
                                Height = 18
                            };
                            Canvas.SetLeft(cherryImg, x + 1);
                            Canvas.SetTop(cherryImg, y + 1);
                            GameCanvas.Children.Add(cherryImg);
                        }
                        break;
                        
                    case TileType.Cupcake:
                        if (_cupcakeBitmap != null)
                        {
                            var cupcakeImg = new Image
                            {
                                Source = _cupcakeBitmap,
                                Width = 18,
                                Height = 18
                            };
                            Canvas.SetLeft(cupcakeImg, x + 1);
                            Canvas.SetTop(cupcakeImg, y + 1);
                            GameCanvas.Children.Add(cupcakeImg);
                        }
                        break;
                }
            }
        }

        //dibujo a Pac-Man con animación de boca abierta/cerrada y rotación (Lo tengo que hacer mas grande al lab)
        Bitmap? pacmanSprite = _engine.IsOpenMouth ? _pacmanOpen : _pacmanClosed;
        if (pacmanSprite != null)
        {
            double px = _engine.PacManX * TileSize - 1;
            double py = _engine.PacManY * TileSize - 1;

            var pacmanImg = new Image
            {
                Source = pacmanSprite,
                Width = EntitySize,
                Height = EntitySize,
                RenderTransformOrigin = RelativePoint.Center,
                RenderTransform = new RotateTransform(_engine.RotationAngle)
            };

            Canvas.SetLeft(pacmanImg, px);
            Canvas.SetTop(pacmanImg, py);
            GameCanvas.Children.Add(pacmanImg);
        }

        //Dibujo Fantasmas
        foreach (var ghost in _engine.Ghosts)
        {
            if (_ghostBitmaps.TryGetValue(ghost.ImageName, out var ghostBitmap))
            {
                double gx = ghost.X * TileSize - 1;
                double gy = ghost.Y * TileSize - 1;

                var ghostImg = new Image
                {
                    Source = ghostBitmap,
                    Width = EntitySize,
                    Height = EntitySize
                };

                Canvas.SetLeft(ghostImg, gx);
                Canvas.SetTop(ghostImg, gy);
                GameCanvas.Children.Add(ghostImg);

                if (ghost.IsFrightened)
                {
                    var blueFilter = new Rectangle
                    {
                        Width = EntitySize,
                        Height = EntitySize,
                        Fill = new SolidColorBrush(Color.FromArgb(128, 0, 0, 255)),
                        RadiusX = EntitySize / 2,
                        RadiusY = EntitySize / 2
                    };
                    Canvas.SetLeft(blueFilter, gx);
                    Canvas.SetTop(blueFilter, gy);
                    GameCanvas.Children.Add(blueFilter);
                }
            }
        }
    }
}