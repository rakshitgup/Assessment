using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Sound Effects")]
    public AudioClip correctSound;
    public AudioClip wrongSound;

    [Header("Music")]
    public AudioClip gameplayMusic;
    public AudioClip victoryMusic;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Start gameplay music
        PlayGameplayMusic();
    }

    // Play sound when player selects correct letter
    public void PlayCorrect()
    {
        sfxSource.PlayOneShot(correctSound);
    }

    // Play sound when player selects wrong letter
    public void PlayWrong()
    {
        sfxSource.PlayOneShot(wrongSound);
    }

    // Play looping gameplay music
    public void PlayGameplayMusic()
    {
        bgmSource.clip = gameplayMusic;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // Play victory music once
    public void PlayVictoryMusic()
    {
        bgmSource.Stop();

        bgmSource.clip = victoryMusic;
        bgmSource.loop = false;
        bgmSource.Play();
    }
}