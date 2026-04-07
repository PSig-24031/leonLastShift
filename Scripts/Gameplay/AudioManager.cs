using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    public AudioClip backgroundMusic;

    [Header("SFX")]
    public AudioClip shootSound;
    public AudioClip zombieDeathSound;
    public AudioClip zombieGrowlSound;
    public AudioClip playerHurtSound;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Two audio sources: one for looping music, one for SFX
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.volume = 0.5f;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.volume = 0.8f;
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic == null) return;
        _musicSource.clip = backgroundMusic;
        _musicSource.Play();
    }

    public void PlayShoot() => PlaySFX(shootSound);
    public void PlayZombieDeath() => PlaySFX(zombieDeathSound);
    public void PlayZombieGrowl() => PlaySFX(zombieGrowlSound);
    public void PlayPlayerHurt() => PlaySFX(playerHurtSound);

    void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _sfxSource.PlayOneShot(clip);
    }
}