using System;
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

    public TileType[,] Grid { get; private set; } = new TileType[Rows, Cols];

    public int Score { get; private set; } = 0;
    public int Lives { get; set; } = 3;
    public int Level { get; set; } = 1;

    public int PacManX { get; set; } = 13;
    public int PacManY { get; set; } = 21;

    public int DirX { get; set; } = 0;
    public int DirY { get; set; } = 0;

    public int NextDirX { get; set; } = 0;
    public int NextDirY { get; set; } = 0;

    public bool IsOpenMouth { get; private set; } = true;

    // degrees: 0=Right, 90=Down, 180=Left, 270=Up
    public double RotationAngle { get; private set; } = 0; 

    public bool IsGameOver { get; private set; } = false;

    public event Action? OnScoreChanged;

    public GameEngine()
    {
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
    }

    public void RequestDirection(int dx, int dy)
    {
        NextDirX = dx;
        NextDirY = dy;
    }

    public void Update()
    {
        if (IsGameOver) return;

        // Cambia a la dirección solicitada si no hay pared
        if (CanMove(PacManX, PacManY, NextDirX, NextDirY))
        {
            DirX = NextDirX;
            DirY = NextDirY;

            if (DirX == 1 && DirY == 0) RotationAngle = 0;
            else if (DirX == -1 && DirY == 0) RotationAngle = 180;
            else if (DirX == 0 && DirY == 1) RotationAngle = 90;
            else if (DirX == 0 && DirY == -1) RotationAngle = 270;
        }

        // Si se puede mover en la dirección actual
        if (CanMove(PacManX, PacManY, DirX, DirY))
        {
            PacManX += DirX;
            PacManY += DirY;

            // Túneles lateral
            if (PacManX < 0) PacManX = Cols - 1;
            else if (PacManX >= Cols) PacManX = 0;

            IsOpenMouth = !IsOpenMouth;

            // Come elementos
            TileType currentTile = Grid[PacManY, PacManX];
            if (currentTile == TileType.SmallDot)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 10;
                OnScoreChanged?.Invoke();
            }
            else if (currentTile == TileType.BigDot)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 50;
                OnScoreChanged?.Invoke();
            }
            else if (currentTile == TileType.Cherry)
            {
                Grid[PacManY, PacManX] = TileType.Empty;
                Score += 100;
                OnScoreChanged?.Invoke();
            }
        }
    }

    private bool CanMove(int currentX, int currentY, int dx, int dy)
    {
        if (dx == 0 && dy == 0) return false;

        int targetX = currentX + dx;
        int targetY = currentY + dy;

        // Permitir túneles
        if (targetX < 0 || targetX >= Cols) return true;
        if (targetY < 0 || targetY >= Rows) return false;

        return Grid[targetY, targetX] != TileType.Wall;
    }
}
