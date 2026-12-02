using MyMelodyPacMan.Services;
using Xunit;

namespace MyMelodyPacMan.Tests;

public class ScoreServiceTests : IDisposable
{
    private readonly string _directory;
    private readonly string _file;

    public ScoreServiceTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "MyMelodyPacManTests", Guid.NewGuid().ToString("N"));
        _file = Path.Combine(_directory, "scores.json");
    }

    [Fact]
    public void Load_SinArchivo_DevuelveListaVacia()
    {
        var service = new ScoreService(_file);

        Assert.Empty(service.Load());
        Assert.Equal(0, service.HighScore());
    }

    [Fact]
    public void AddScore_GuardaYPersisteLaPuntuacion()
    {
        var service = new ScoreService(_file);

        Assert.True(service.AddScore("Irina", 1250, 3));

        var nuevoServicio = new ScoreService(_file);
        var entries = nuevoServicio.Load();

        Assert.Single(entries);
        Assert.Equal(1250, entries[0].Score);
        Assert.Equal(3, entries[0].Level);
        Assert.Equal("Irina", entries[0].Player);
        Assert.Equal(1250, nuevoServicio.HighScore());
    }

    [Fact]
    public void AddScore_OrdenaDeMayorAMenor()
    {
        var service = new ScoreService(_file);
        service.AddScore("A", 100, 1);
        service.AddScore("B", 900, 2);
        service.AddScore("C", 400, 1);

        var entries = service.Load();

        Assert.Equal(new[] { 900, 400, 100 }, entries.Select(e => e.Score));
    }

    [Fact]
    public void AddScore_IgnoraPuntuacionesNoPositivas()
    {
        var service = new ScoreService(_file);

        Assert.False(service.AddScore("Irina", 0, 1));
        Assert.Empty(service.Load());
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
