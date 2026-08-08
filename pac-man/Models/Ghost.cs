namespace capstone_Progra.Models;

public class Ghost
{
    public int Id { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int SpawnX { get; set; }
    public int SpawnY { get; set; }
    public int DirX { get; set; }
    public int DirY { get; set; }
    public string ImageName { get; set; }

    public Ghost(int id, int spawnX, int spawnY, string imageName)
    {
        Id = id;
        SpawnX = spawnX;
        SpawnY = spawnY;
        X = spawnX;
        Y = spawnY;
        ImageName = imageName;
        DirX = 0;
        DirY = 0;
    }

    public void ResetPosition()
    {
        X = SpawnX;
        Y = SpawnY;
        DirX = 0;
        DirY = 0;
    }
}
