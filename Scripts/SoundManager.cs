using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 1.0f;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HandleSceneMusic(scene.name);
    }

    private void HandleSceneMusic(string sceneName)
    {
        if (sceneName == "Level 1" || sceneName == "Start Screen")
        {
            // Shared music for Level 1 and Level 2
            AudioClip sharedMusic = Resources.Load<AudioClip>("Music/SharedMusic");
            PlayMusic(sharedMusic, 2.0f);
        }
        else
        {
            // Stop music in other levels
            StopMusic(2.0f);
        }
    }

    public void PlayMusic(AudioClip clip, float fadeDuration)
    {
        if (audioSource.clip == clip) return; // Prevent restarting the same track

        StartCoroutine(FadeOutAndChangeMusic(clip, fadeDuration));
    }

    public void StopMusic(float fadeDuration)
    {
        StartCoroutine(FadeOutAndStopMusic(fadeDuration));
    }

    private IEnumerator FadeOutAndChangeMusic(AudioClip newClip, float fadeDuration)
    {
        // Fade out the current music
        float startVolume = audioSource.volume;
        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        // Change music
        audioSource.clip = newClip;
        audioSource.Play();

        // Fade in the new music
        while (audioSource.volume < startVolume)
        {
            audioSource.volume += startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }
    }

    private IEnumerator FadeOutAndStopMusic(float fadeDuration)
    {
        // Fade out the current music
        float startVolume = audioSource.volume;
        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        // Stop the audio
        audioSource.Stop();
        audioSource.clip = null;
    }
}
