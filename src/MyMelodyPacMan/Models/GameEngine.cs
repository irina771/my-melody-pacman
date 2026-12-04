using System;
using System.Collections.Generic;
using System.IO;

namespace MyMelodyPacMan.Models;

public enum TileType
{
    Empty,
    Wall,
    SmallDot,
    BigDot,
    Cherry,
    Cupcake,
    GhostHouse,
    Tunnel
}

public class GameEngine
{
    public const int Cols = 28;
    public const int Rows = 31;

    public TileType[,] Grid { get; set; } = new TileType[Rows, Cols];

    public int Score { get; set; } = 0;
    public int Lives { get; set; } = 3;
    public int Level { get; set; } = 1;
    public int PacManX { get; set; } = 13;
    public int PacManY { get; set; } = 21;
    public int PacManSpawnX { get; set; } = 13;
    public int PacManSpawnY { get; set; } = 21;

    public int DirX { get; set; } = 0;
    public int DirY { get; set; } = 0;

    public int NextDirX { get; set; } = 0;
    public int NextDirY { get; set; } = 0;

    public bool IsOpenMouth { get; set; } = true;

    public double RotationAngle { get; set; } = 0; 

    public bool IsGameOver { get; set; } = false;

    public int FrightenedTimer { get; set; } = 0;
    public int GhostsEatenCount { get; set; } = 0;

    /// <summary>Items (puntos, frutas y cupcakes) que quedan en el laberinto.</summary>
    public int RemainingItems { get; private set; } = 0;

    /// <summary>True cuando se limpió el mapa y se muestra la pantalla de nivel completado.</summary>
    public bool IsLevelComplete { get; private set; } = false;

    /// <summary>Puntaje al empezar el nivel actual.</summary>
    public int LevelStartScore { get; private set; } = 0;

    /// <summary>Puntos recolectados en el nivel actual.</summary>
    public int LevelPoints => Score - LevelStartScore;

    private string _mapContent = string.Empty;

    public List<Ghost> Ghosts { get; set; } = new();
    public Random _random = new();

    // event avisa a las otras clases cuando ocurre algo
    public event Action? OnScoreChanged;
    public event Action? OnLivesChanged;
    public event Action? OnGameOver;
    public event Action? OnLevelChanged;
    /// <summary>Se dispara al limpiar el mapa; el argumento son los puntos recolectados en el nivel.</summary>
    public event Action<int>? OnLevelCompleted;
    public event Action<TileType>? EatItem;

    public GameEngine()
    {
        InitGhosts();
    }

    public void InitGhosts()
    {
        Ghosts.Clear();
        Ghosts.Add(new Ghost(1, GhostType.Blinky, 12, 13, "kuromi1.png"));
        Ghosts.Add(new Ghost(2, GhostType.Pinky, 13, 13, "kuromi2.png"));
        Ghosts.Add(new Ghost(3, GhostType.Inky, 14, 13, "kuromi3.png"));
        Ghosts.Add(new Ghost(4, GhostType.Clyde, 15, 13, "kuromi4.png"));
    }

    public void LoadMap(string mapContent)
    {
        _mapContent = mapContent;
        IsLevelComplete = false;

        // Se limpia la rejilla para que al reiniciar un nivel no queden restos del anterior
        Grid = new TileType[Rows, Cols];

        string[] lines = mapContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        for (int r = 0; r < Rows && r < lines.Length; r++)
        {
            string line = lines[r];
            for (int c = 0; c < Cols && c < line.Length; c++)
            {
                char ch = line[c];
                switch (ch)
                {
                    case 'W':
                        Grid[r, c] = TileType.Wall;
                        break;
                    case '.':
                        Grid[r, c] = TileType.SmallDot;
                        break;
                    case 'O':
                        Grid[r, c] = TileType.BigDot;
                        break;
                    case 'F':
                        Grid[r, c] = TileType.Cherry;
                        break;
                    case 'P':
                        Grid[r, c] = TileType.Empty;
                        PacManX = c;
                        PacManY = r;
                        PacManSpawnX = c;
                        PacManSpawnY = r;
                        break;
                    case 'C':
                    case '-':
                        Grid[r, c] = TileType.GhostHouse;
                        break;
                    case 'T':
                        Grid[r, c] = TileType.Tunnel;
                        break;
                    case 'B':
                        Grid[r, c] = TileType.Cupcake;
                        break;
                    default:
                        Grid[r, c] = TileType.Empty;
                        break;

                }
            }
        }
        InitGhosts();
        RemainingItems = CountRemainingItems();
    }

    private int CountRemainingItems()
    {
        int count = 0;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                if (Grid[r, c] is TileType.SmallDot or TileType.BigDot or TileType.Cherry or TileType.Cupcake)
                {
                    count++;
                }
            }
        }
        return count;
    }

    //guarda la dirección que solicita el jugador sin cambiar todavia la dirección actual
    public void RequestDirection(int dx, int dy)
    {
        NextDirX = dx;
        NextDirY = dy;
    }

    public void Update()
    {
        if (IsGameOver || IsLevelComplete) return;

        if (FrightenedTimer > 0)
        {
            FrightenedTimer--;
            if (FrightenedTimer == 0)
            {
                GhostsEatenCount = 0;
                foreach (var g in Ghosts) g.IsFrightened = false;
            }
        }

        int prevPacX = PacManX;
        int prevPacY = PacManY;

        //Cambia a la dirección solicitada si no hay pared
        if (CanMove(PacManX, PacManY, NextDirX, NextDirY))
        {
            DirX = NextDirX;
            DirY = NextDirY;

            if (DirX == 1 && DirY == 0) RotationAngle = 0;
            else if (DirX == -1 && DirY == 0) RotationAngle = 180;
            else if (DirX == 0 && DirY == 1) RotationAngle = 90;
            else if (DirX == 0 && DirY == -1) RotationAngle = 270;
        }

        // Si se puede mover en la dirección actual...
        if (CanMove(PacManX, PacManY, DirX, DirY))
        {
            PacManX += DirX;
            PacManY += DirY;

            // Tuneles laterales
            if (PacManX < 0) PacManX = Cols - 1;
            else if (PacManX >= Cols) PacManX = 0;

            IsOpenMouth = !IsOpenMouth;

            // Come los items
            TileType currentTile = Grid[PacManY, PacManX];
            if (currentTile == TileType.SmallDot)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 10;
                OnScoreChanged?.Invoke();
                EatItem?.Invoke(currentTile);
            }
            else if (currentTile == TileType.BigDot)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 50;
                FrightenedTimer = 50; // dura aprox 6.5 segundos
                GhostsEatenCount = 0;
                foreach (var g in Ghosts) g.IsFrightened = true;
                
                OnScoreChanged?.Invoke();
                EatItem?.Invoke(currentTile);
            }
            else if (currentTile == TileType.Cherry)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 100;
                OnScoreChanged?.Invoke();
                EatItem?.Invoke(currentTile);
            }
            else if (currentTile == TileType.Cupcake)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 200;
                OnScoreChanged?.Invoke();
                EatItem?.Invoke(currentTile);
            }

            if (currentTile is TileType.SmallDot or TileType.BigDot or TileType.Cherry or TileType.Cupcake)
            {
                RemainingItems--;
                if (RemainingItems <= 0)
                {
                    IsLevelComplete = true;
                    OnLevelCompleted?.Invoke(LevelPoints);
                    return;
                }
            }
        }

        // Mueven los fantasmas
        MoveGhosts(prevPacX, prevPacY);
    }

    /// <summary>
    /// Sube de nivel tras mostrar la pantalla de nivel completado: recarga el mapa,
    /// mantiene el puntaje y las vidas, reinicia las posiciones y actualiza la base del puntaje.
    /// </summary>
    public void StartNextLevel()
    {
        if (!IsLevelComplete) return;

        Level++;
        LevelStartScore = Score;
        IsLevelComplete = false;
        FrightenedTimer = 0;
        GhostsEatenCount = 0;
        DirX = 0;
        DirY = 0;
        NextDirX = 0;
        NextDirY = 0;

        LoadMap(_mapContent);

        OnLevelChanged?.Invoke();
    }

    private void MoveGhosts(int prevPacX, int prevPacY)
    {
        (int dx, int dy)[] directions = { (0, -1), (0, 1), (-1, 0), (1, 0) };
        var prevGhostPositions = new Dictionary<Ghost, (int x, int y)>();
        
        Ghost blinky = Ghosts.Find(g => g.Type == GhostType.Blinky) ?? Ghosts[0];

        foreach (var ghost in Ghosts)
        {
            if (ghost.IsDead) continue;
            
            prevGhostPositions[ghost] = (ghost.X, ghost.Y);
            List<(int dx, int dy)> validDirs = new();

            // Direcciones validas
            foreach (var d in directions)
            {
                if (CanMove(ghost.X, ghost.Y, d.dx, d.dy))
                {
                    validDirs.Add(d);
                }
            }

            if (validDirs.Count > 0)
            {
                // Preferir no retroceder salvo que sea callejón sin salida
                List<(int dx, int dy)> preferredDirs = validDirs.FindAll(d => !(d.dx == -ghost.DirX && d.dy == -ghost.DirY));
                if (preferredDirs.Count == 0) preferredDirs = validDirs;

                (int dx, int dy) choice = preferredDirs[0];

                if (ghost.IsFrightened)
                {
                    choice = preferredDirs[_random.Next(preferredDirs.Count)];
                }
                else
                {
                    int targetX = PacManX;
                    int targetY = PacManY;
                    
                    switch (ghost.Type)
                    {
                        case GhostType.Blinky:
                            targetX = PacManX;
                            targetY = PacManY;
                            break;
                        case GhostType.Pinky:
                            targetX = PacManX + (DirX * 4);
                            targetY = PacManY + (DirY * 4);
                            break;
                        case GhostType.Inky:
                            int refX = PacManX + (DirX * 2);
                            int refY = PacManY + (DirY * 2);
                            targetX = refX + (refX - blinky.X);
                            targetY = refY + (refY - blinky.Y);
                            break;
                        case GhostType.Clyde:
                            int distSq = (ghost.X - PacManX) * (ghost.X - PacManX) + (ghost.Y - PacManY) * (ghost.Y - PacManY);
                            if (distSq > 64)
                            {
                                targetX = PacManX;
                                targetY = PacManY;
                            }
                            else
                            {
                                targetX = 0;
                                targetY = Rows - 1;
                            }
                            break;
                    }

                    //calcula la distancia al objetivo
                    double minDist = double.MaxValue;
                    foreach (var d in preferredDirs)
                    {
                        //hace el calculo de la posición siguiente
                        int nextX = ghost.X + d.dx;
                        int nextY = ghost.Y + d.dy;
                        //hace el calculo de que tan lejos esta del objetivo
                        double dist = (nextX - targetX) * (nextX - targetX) + (nextY - targetY) * (nextY - targetY);
                        //si la distancia es menor, se queda con esa dirección
                        if (dist < minDist)
                        {
                            minDist = dist;
                            choice = d;
                        }
                    }
                }

                ghost.DirX = choice.dx;
                ghost.DirY = choice.dy;
                ghost.X += ghost.DirX;
                ghost.Y += ghost.DirY;

                // Tuneles laterales para fantasmas
                if (ghost.X < 0) ghost.X = Cols - 1;
                else if (ghost.X >= Cols) ghost.X = 0;
            }
        }

        // Verifica la colisión tras el movimiento
        CheckCollisions(prevPacX, prevPacY, prevGhostPositions);
    }

    private void CheckCollisions(int prevPacX, int prevPacY, Dictionary<Ghost, (int x, int y)>? prevGhostPositions)
    {
        if (IsGameOver) return;

        bool collision = false;
        foreach (var ghost in Ghosts)
        {
            // Mismo casillero
            if (ghost.X == PacManX && ghost.Y == PacManY)
            {
                collision = true;
                break;
            }
        }

        if (collision)
        {
            var collidedGhost = Ghosts.Find(g => g.X == PacManX && g.Y == PacManY);
            if (collidedGhost == null && prevGhostPositions != null)
            {
                collidedGhost = Ghosts.Find(g => g.X == prevPacX && g.Y == prevPacY);
            }
            
            if (collidedGhost != null && collidedGhost.IsFrightened)
            {
                GhostsEatenCount++;
                Score += 200 * (int)Math.Pow(2, GhostsEatenCount - 1);
                OnScoreChanged?.Invoke();
                collidedGhost.ResetPosition();
            }
            else
            {
                Lives--;
                OnLivesChanged?.Invoke();

                if (Lives <= 0)
                {
                    IsGameOver = true;
                    OnGameOver?.Invoke();
                }
                else
                {
                    // Reiniciar las posiciones
                    PacManX = PacManSpawnX;
                    PacManY = PacManSpawnY;
                    DirX = 0;
                    DirY = 0;
                    NextDirX = 0;
                    NextDirY = 0;

                    foreach (var g in Ghosts)
                    {
                        g.ResetPosition();
                    }
                }
            }
        }
    }

    private bool CanMove(int currentX, int currentY, int dx, int dy)
    {
        if (dx == 0 && dy == 0) return false;

        int targetX = currentX + dx;
        int targetY = currentY + dy;

        // Permitir llstúneles
        if (targetX < 0 || targetX >= Cols) return true;
        if (targetY < 0 || targetY >= Rows) return false;

        return Grid[targetY, targetX] != TileType.Wall;
    }
}

