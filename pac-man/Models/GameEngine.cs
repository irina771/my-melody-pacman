using System;
using System.Collections.Generic;
using System.IO;

namespace capstone_Progra.Models;

public enum TileType
{
    Empty,
    Wall,
    SmallDot,
    BigDot,
    Cherry,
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

    public List<Ghost> Ghosts { get; set; } = new();
    public Random _random = new();

    // event avisa a las otras clases cuando ocurre algo
    public event Action? OnScoreChanged;
    public event Action? OnLivesChanged;
    public event Action? OnGameOver;
    public event Action<TileType>? EatItem;

    public GameEngine()
    {
        InitGhosts();
    }

    public void InitGhosts()
    {
        Ghosts.Clear();
        Ghosts.Add(new Ghost(1, 12, 13, "kuromi1.png"));
        Ghosts.Add(new Ghost(2, 13, 13, "kuromi2.png"));
        Ghosts.Add(new Ghost(3, 14, 13, "kuromi3.png"));
        Ghosts.Add(new Ghost(4, 15, 13, "kuromi4.png"));
    }

    public void LoadMap(string mapContent)
    {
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
                    default:
                        Grid[r, c] = TileType.Empty;
                        break;

                }
            }
        }
        InitGhosts();
    }

    public void RequestDirection(int dx, int dy)
    {
        NextDirX = dx;
        NextDirY = dy;
    }

    public void Update()
    {
        if (IsGameOver) return;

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
        }

        // Mueven los fantasmas de forma aleatoria
        MoveGhosts(prevPacX, prevPacY);

        // Verifica lacolisión tras movimiento
        CheckCollisions(prevPacX, prevPacY, null);
    }

    private void MoveGhosts(int prevPacX, int prevPacY)
    {
        (int dx, int dy)[] directions = { (0, -1), (0, 1), (-1, 0), (1, 0) };
        var prevGhostPositions = new Dictionary<Ghost, (int x, int y)>();

        foreach (var ghost in Ghosts)
        {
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
                (int selectedDx, int selectedDy) choice;
                if (preferredDirs.Count > 0)
                {
                    choice = preferredDirs[_random.Next(preferredDirs.Count)];
                }
                else
                {
                    choice = validDirs[_random.Next(validDirs.Count)];
                }

                ghost.DirX = choice.selectedDx;
                ghost.DirY = choice.selectedDy;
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

            // Intercambio de casilleros
            if (prevGhostPositions != null && prevGhostPositions.TryGetValue(ghost, out var prevPos))
            {
                if (ghost.X == prevPacX && ghost.Y == prevPacY && prevPos.x == PacManX && prevPos.y == PacManY)
                {
                    collision = true;
                    break;
                }
            }
        }

        if (collision)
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

