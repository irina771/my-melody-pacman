using capstone_Progra.Models;

namespace capstone_Progra.Services;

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
