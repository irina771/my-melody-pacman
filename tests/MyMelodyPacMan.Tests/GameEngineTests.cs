using MyMelodyPacMan.Models;
using Xunit;

namespace MyMelodyPacMan.Tests;

public class GameEngineTests
{
    // Mapa mínimo: P = posición inicial, . = punto, O = punto grande, F = fruta
    private const string SmallMap =
        "WWWWW\n" +
        "W.P.W\n" +
        "W...W\n" +
        "WWWWW";

    [Fact]
    public void LoadMap_ColocaAlJugadorYCuentaLosItems()
    {
        var engine = new GameEngine();
        engine.LoadMap(SmallMap);

        Assert.Equal(2, engine.PacManX);
        Assert.Equal(1, engine.PacManY);
        Assert.Equal(5, engine.RemainingItems);
    }

    [Fact]
    public void Update_MoverHaciaUnPunto_SumaDiezYLoElimina()
    {
        var engine = new GameEngine();
        engine.LoadMap(SmallMap);

        engine.RequestDirection(-1, 0);
        engine.Update();

        Assert.Equal(1, engine.PacManX);
        Assert.Equal(10, engine.Score);
        Assert.Equal(4, engine.RemainingItems);
        Assert.Equal(TileType.Empty, engine.Grid[1, 1]);
    }

    [Fact]
    public void Update_ContraUnaPared_NoSeMueve()
    {
        var engine = new GameEngine();
        engine.LoadMap(SmallMap);

        engine.RequestDirection(0, -1); // arriba hay pared
        engine.Update();

        Assert.Equal(2, engine.PacManX);
        Assert.Equal(1, engine.PacManY);
        Assert.Equal(0, engine.Score);
    }

    [Fact]
    public void Update_ComerPuntoGrande_AsustaALosFantasmas()
    {
        var engine = new GameEngine();
        engine.LoadMap("WOW\nW W\nWPW\nW.W");

        engine.RequestDirection(0, -1);
        engine.Update(); // sube a la casilla vacía
        engine.Update(); // come el punto grande

        Assert.Equal(50, engine.Score);
        Assert.True(engine.FrightenedTimer > 0);
        Assert.All(engine.Ghosts, ghost => Assert.True(ghost.IsFrightened));
    }

    [Fact]
    public void Update_ComerElUltimoItem_SubeDeNivelYRecargaElMapa()
    {
        var engine = new GameEngine();
        engine.LoadMap("WP.");

        engine.RequestDirection(1, 0);
        engine.Update();

        Assert.Equal(2, engine.Level);
        Assert.Equal(10, engine.Score);
        // El mapa se recarga completo para el nuevo nivel
        Assert.Equal(1, engine.RemainingItems);
    }

    [Fact]
    public void LoadMap_ReiniciaLaRejillaDelNivelAnterior()
    {
        var engine = new GameEngine();
        engine.LoadMap(SmallMap);
        engine.RequestDirection(-1, 0);
        engine.Update(); // come un punto
        Assert.Equal(TileType.Empty, engine.Grid[1, 1]);

        engine.LoadMap(SmallMap);

        Assert.Equal(TileType.SmallDot, engine.Grid[1, 1]);
        Assert.Equal(5, engine.RemainingItems);
    }

    [Fact]
    public void LosFantasmasArrancanEnLaCasa()
    {
        var engine = new GameEngine();
        engine.LoadMap(SmallMap);

        Assert.Equal(4, engine.Ghosts.Count);
        Assert.Equal(3, engine.Lives);
        Assert.Equal(1, engine.Level);
    }
}
