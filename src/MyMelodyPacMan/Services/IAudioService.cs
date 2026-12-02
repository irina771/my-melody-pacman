using MyMelodyPacMan.Models;

namespace MyMelodyPacMan.Services;

public interface IAudioService
{
    bool IsMuted { get; set; }
    void OnMusic();
    void OffMusic();
    void PlayEatingSound();
    void ToggleMute();
    void PlayGameOverMusic();
    void StopGameOverMusic();
}
