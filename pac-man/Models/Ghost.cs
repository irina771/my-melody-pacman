namespace capstone_Progra.Models;

public enum GhostType
{
    Blinky,
    Pinky,
    Inky,
    Clyde
}

public class Ghost
{
    public int Id { get; set; }
    public GhostType Type { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int SpawnX { get; set; }
    public int SpawnY { get; set; }
    public int DirX { get; set; }
    public int DirY { get; set; }
    public string ImageName { get; set; }
    //atributo para saber si kuromi esta asustado
    public bool IsFrightened { get; set; }
    public bool IsDead { get; set; }

    public Ghost(int id, GhostType type, int spawnX, int spawnY, string imageName)
    {
        Id = id;
        Type = type;
        SpawnX = spawnX;
        SpawnY = spawnY;
        X = spawnX;
        Y = spawnY;
        ImageName = imageName;
        DirX = 0;
        DirY = 0;
        IsFrightened = false;
        IsDead = false;
    }

    public void ResetPosition()
    {
        X = SpawnX;
        Y = SpawnY;
        DirX = 0;
        DirY = 0;
        IsFrightened = false;
        IsDead = false;
    }
}
