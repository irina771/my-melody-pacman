using System;
using System.IO;
using Avalonia.Platform;
using NAudio.Wave;

namespace capstone_Progra.Services;

public class AudioService : IAudioService
{
    private string? _bgmPath;
    private string? _eatingPath;
    private string? _gameOverMusicPath;
    
    private bool _isMuted;
    private IWavePlayer? _bgmPlayer;
    private AudioFileReader? _bgmReader;
    private IWavePlayer? _gameOverPlayer;
    private AudioFileReader? _gameOverReader;
    
    // Pool de sonidos de comer
    private const int EatingPoolSize = 4;
    private IWavePlayer?[] _eatingPlayers = new IWavePlayer?[EatingPoolSize];
    private AudioFileReader?[] _eatingReaders = new AudioFileReader?[EatingPoolSize];
    private int _eatingPoolIndex = 0;

    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            ApplyMuteState();
        }
    }

    public AudioService()
    {
        InitializeAudioFiles();
    }

    private void InitializeAudioFiles()
    {
        try
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "PacManAudio");
            Directory.CreateDirectory(tempDir);

            _bgmPath = Path.Combine(tempDir, "cute_piano_and_bells.mp3");
            _eatingPath = Path.Combine(tempDir, "anime_girl_eating.mp3");
            _gameOverMusicPath = Path.Combine(tempDir, "cute_vibraphone.mp3");

            ExtractAsset("avares://capstone-Progra/Assets/audio/cute piano and bells mp3.mp3", _bgmPath);
            ExtractAsset("avares://capstone-Progra/Assets/audio/anime-girl-eating.mp3", _eatingPath);
            ExtractAsset("avares://capstone-Progra/Assets/audio/cute vibraphone mp3.mp3", _gameOverMusicPath);

            //inicializar el reproductor de música de fondo
            if (File.Exists(_bgmPath))
            {
                _bgmReader = new AudioFileReader(_bgmPath);
                _bgmPlayer = new WaveOutEvent();
                _bgmPlayer.Init(_bgmReader);
                _bgmPlayer.PlaybackStopped += (s, e) => 
                {
                    if (_bgmReader != null && _bgmPlayer != null)
                    {
                        // Reiniciar la música de fondo cuando termine
                        if (_bgmReader.Position >= _bgmReader.Length)
                        {
                            _bgmReader.Position = 0;
                            _bgmPlayer.Play();
                        }
                    }
                };
            }

            if (File.Exists(_gameOverMusicPath))
            {
                _gameOverReader = new AudioFileReader(_gameOverMusicPath);
                _gameOverPlayer = new WaveOutEvent();
                _gameOverPlayer.Init(_gameOverReader);
                _gameOverPlayer.PlaybackStopped += (s, e) => 
                {
                    if (_gameOverReader != null && _gameOverPlayer != null)
                    {
                        if (_gameOverReader.Position >= _gameOverReader.Length)
                        {
                            _gameOverReader.Position = 0;
                            _gameOverPlayer.Play();
                        }
                    }
                };
            }

            // iniciar el pool de sonidos de comer
            if (File.Exists(_eatingPath))
            {
                for (int i = 0; i < EatingPoolSize; i++)
                {
                    _eatingReaders[i] = new AudioFileReader(_eatingPath);
                    _eatingPlayers[i] = new WaveOutEvent();
                    _eatingPlayers[i]?.Init(_eatingReaders[i]);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error en AudioService: {ex.Message}");
        }
    }

    private void ExtractAsset(string uriString, string targetPath)
    {
        if (!File.Exists(targetPath))
        {
            using var stream = AssetLoader.Open(new Uri(uriString));
            using var fileStream = File.Create(targetPath);
            stream.CopyTo(fileStream);
        }
    }

    public void OnMusic()
    {
        if (_bgmPlayer != null && _bgmReader != null)
        {
            _bgmReader.Position = 0;
            _bgmPlayer.Play();
            ApplyMuteState();
        }
    }

    public void OffMusic()
    {
        _bgmPlayer?.Stop();
    }

    public void PlayEatingSound()
    {
        if (IsMuted) return;

        var player = _eatingPlayers[_eatingPoolIndex];
        var reader = _eatingReaders[_eatingPoolIndex];

        if (player != null && reader != null)
        {
            reader.Position = 0;
            player.Play();
            
            _eatingPoolIndex = (_eatingPoolIndex + 1) % EatingPoolSize;
        }
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
    }

    private void ApplyMuteState()
    {
        if (_bgmReader != null)
        {
            _bgmReader.Volume = _isMuted ? 0f : 1f;
        }
        if (_gameOverReader != null)
        {
            _gameOverReader.Volume = _isMuted ? 0f : 1f;
        }
    }

    public void PlayGameOverMusic()
    {
        if (_gameOverPlayer != null && _gameOverReader != null)
        {
            _gameOverReader.Position = 0;
            _gameOverPlayer.Play();
            ApplyMuteState();
        }
    }

    public void StopGameOverMusic()
    {
        _gameOverPlayer?.Stop();
    }
}
