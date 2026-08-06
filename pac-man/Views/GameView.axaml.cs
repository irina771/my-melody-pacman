using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using capstone_Progra.Models;

namespace capstone_Progra.Views;

public partial class GameView : UserControl
{
    private readonly MainWindow? _mainWindow;
    private readonly GameEngine _engine = new();
    private readonly DispatcherTimer _timer = new();

    private Bitmap? _pacmanOpen;
    private Bitmap? _pacmanClosed;
    private Bitmap? _frutillaBitmap;

    private const double TileSize = 20.0;

    public GameView()
    {
        InitializeComponent();
        InitGame();
    }

    public GameView(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        InitGame();
    }

    private void InitGame()
    {
        LoadAssets();
        LoadMapFile();

        _engine.OnScoreChanged += UpdateScoreUI;

        _timer.Interval = TimeSpan.FromMilliseconds(130);
        _timer.Tick += GameLoopTick;

        AttachedToVisualTree += (s, e) =>
        {
            GameCanvas.Focus();
            _timer.Start();
            RenderMap();
        };

        DetachedFromVisualTree += (s, e) =>
        {
            _timer.Stop();
        };

        KeyDown += OnKeyDown;
    }

    private void LoadAssets()
    {
        try
        {
            _pacmanOpen = new Bitmap(AssetLoader.Open(new Uri("avares://capstone-Progra/Assets/image/melody-pacman_open.png")));
            _pacmanClosed = new Bitmap(AssetLoader.Open(new Uri("avares://capstone-Progra/Assets/image/melody-pacman_closed.png")));
            _frutillaBitmap = new Bitmap(AssetLoader.Open(new Uri("avares://capstone-Progra/Assets/image/frutilla.png")));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error cargando recursos de imagen: {ex.Message}");
        }
    }

    private void LoadMapFile()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://capstone-Progra/Assets/map1.txt"));
            using var reader = new StreamReader(stream);
            string content = reader.ReadToEnd();
            _engine.LoadMap(content);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error cargando map1.txt: {ex.Message}");
        }
    }

    private void GameLoopTick(object? sender, EventArgs e)
    {
        _engine.Update();
        RenderMap();
    }

    private void UpdateScoreUI()
    {
        ScoreTextBlock.Text = _engine.Score.ToString();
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

        // 1. Dibujar Mapa (Paredes, Puntos, Frutilla)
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
                }
            }
        }

        // 2. Dibujar a Pac-Man con animación de boca abierta/cerrada y rotación
        Bitmap? pacmanSprite = _engine.IsOpenMouth ? _pacmanOpen : _pacmanClosed;
        if (pacmanSprite != null)
        {
            double px = _engine.PacManX * TileSize - 1;
            double py = _engine.PacManY * TileSize - 1;

            var pacmanImg = new Image
            {
                Source = pacmanSprite,
                Width = 22,
                Height = 22,
                RenderTransformOrigin = RelativePoint.Center,
                RenderTransform = new RotateTransform(_engine.RotationAngle)
            };

            Canvas.SetLeft(pacmanImg, px);
            Canvas.SetTop(pacmanImg, py);
            GameCanvas.Children.Add(pacmanImg);
        }
    }
}