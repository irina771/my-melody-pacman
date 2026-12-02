using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MyMelodyPacMan.Services;

/// <summary>Una puntuación registrada al terminar una partida.</summary>
public sealed record ScoreEntry(string Player, int Score, int Level, DateTimeOffset Date);

/// <summary>
/// Guarda y recupera las mejores puntuaciones en un archivo JSON dentro de
/// la carpeta de datos del usuario, para que sobrevivan al cierre del juego.
/// </summary>
public sealed class ScoreService
{
    public const int MaxEntries = 10;

    public static ScoreService Instance { get; } = new();

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath;

    public ScoreService()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MyMelodyPacMan",
            "scores.json"))
    {
    }

    public ScoreService(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>Puntuaciones ordenadas de mayor a menor. Nunca devuelve null.</summary>
    public IReadOnlyList<ScoreEntry> Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return Array.Empty<ScoreEntry>();
            }

            string json = File.ReadAllText(_filePath);
            var entries = JsonSerializer.Deserialize<List<ScoreEntry>>(json, JsonOptions) ?? new List<ScoreEntry>();
            return entries.OrderByDescending(e => e.Score).ThenBy(e => e.Date).Take(MaxEntries).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"No se pudieron leer las puntuaciones: {ex.Message}");
            return Array.Empty<ScoreEntry>();
        }
    }

    public int HighScore()
    {
        var entries = Load();
        return entries.Count == 0 ? 0 : entries[0].Score;
    }

    /// <summary>Registra una partida y devuelve true si entró en el top 10.</summary>
    public bool AddScore(string player, int score, int level)
    {
        if (score <= 0)
        {
            return false;
        }

        try
        {
            var entries = Load().ToList();
            entries.Add(new ScoreEntry(player, score, level, DateTimeOffset.Now));

            var top = entries
                .OrderByDescending(e => e.Score)
                .ThenBy(e => e.Date)
                .Take(MaxEntries)
                .ToList();

            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(top, JsonOptions));

            return top.Any(e => e.Score == score && e.Level == level);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"No se pudo guardar la puntuación: {ex.Message}");
            return false;
        }
    }
}
