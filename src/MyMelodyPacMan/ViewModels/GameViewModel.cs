using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyMelodyPacMan.Models;
using MyMelodyPacMan.Services;

namespace MyMelodyPacMan.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    private GameEngine _engine;
    private IAudioService _audioService;

    [ObservableProperty]
    private int _score;

    [ObservableProperty]
    private int _lives;

    [ObservableProperty]
    private int _level;

    [ObservableProperty]
    private bool _isMuted;

    [ObservableProperty]
    private string _muteButton = "avares://MyMelodyPacMan/Assets/image/soundOn.png";

    public GameViewModel(GameEngine engine, IAudioService audioService)
    {
        _engine = engine;
        _audioService = audioService;

        _score = _engine.Score;
        _lives = _engine.Lives;
        _level = _engine.Level;

        _engine.OnScoreChanged += () => Score = _engine.Score;
        _engine.OnLivesChanged += () => Lives = _engine.Lives;
        _engine.OnLevelChanged += () => Level = _engine.Level;
        _engine.EatItem += OnItemEaten;
    }

    private void OnItemEaten(TileType tileType)
    {
        if (tileType == TileType.SmallDot || tileType == TileType.BigDot || tileType == TileType.Cherry || tileType == TileType.Cupcake)
        {
            _audioService.PlayEatingSound();
        }
    }

    [RelayCommand]
    private void ToggleMute()
    {
        _audioService.ToggleMute();
        IsMuted = _audioService.IsMuted;
        MuteButton = IsMuted ? "avares://MyMelodyPacMan/Assets/image/soundMute.png" : "avares://MyMelodyPacMan/Assets/image/soundOn.png";
    }

    public void OnMusic()
    {
        _audioService.OnMusic();
    }

    public void OffMusic()
    {
        _audioService.OffMusic();
    }
}
