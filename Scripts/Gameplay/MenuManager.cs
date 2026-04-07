using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip menuMusic;
    private AudioSource _audioSource;

    void Awake()
    {
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.loop = true;
        _audioSource.volume = 0.5f;
    }

    void Start()
    {
        if (menuMusic != null)
        {
            _audioSource.clip = menuMusic;
            _audioSource.Play();
        }
    }

    public void OnPlayButton()
    {
        _audioSource.Stop();
        SceneManager.LoadScene(1); 
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}