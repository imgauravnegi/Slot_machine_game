using UnityEngine;

public class AudioManager : MonoBehaviour
{
    
    //  Singleton
    
    public static AudioManager Instance { get; private set; }

    
    //  Audio Clips — assign in Inspector
    
    [Header("Sound Effects")]
    public AudioClip spinSound;

    public AudioClip reelStopSound;

    public AudioClip winSound;

    public AudioClip jackpotSound;

    public AudioClip buttonClickSound;

    
    //  AudioSource Components
    
    [Header("Audio Sources")]
    public AudioSource spinAudioSource;

    public AudioSource sfxAudioSource;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;

   
    //  Unity Lifecycle
   

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

   
    //  Public API
   

    
    public void PlaySpinSound()
    {
        if (spinAudioSource == null || spinSound == null) return;
        spinAudioSource.clip   = spinSound;
        spinAudioSource.loop   = true;
        spinAudioSource.volume = masterVolume * 0.6f;
        spinAudioSource.Play();
    }

   
    public void StopSpinSound()
    {
        if (spinAudioSource != null) spinAudioSource.Stop();
    }

  
    public void PlayReelStopSound()
    {
        PlayOneShotSFX(reelStopSound, 0.8f);
    }

   
    /// Plays the win or jackpot sound.
    /// Also stops the spin loop if it's still running.
    public void PlayWinSound(bool isJackpot)
    {
        StopSpinSound();
        AudioClip clip = isJackpot ? jackpotSound : winSound;
        PlayOneShotSFX(clip, 1.0f);
    }

    
    public void PlayButtonClick()
    {
        PlayOneShotSFX(buttonClickSound, 0.9f);
    }

    
    //  Private Helpers
    

    private void PlayOneShotSFX(AudioClip clip, float volumeScale)
    {
        if (sfxAudioSource == null || clip == null) return;
        sfxAudioSource.PlayOneShot(clip, masterVolume * volumeScale);
    }
}
