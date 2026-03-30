using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicSource;    // assign your AudioSource here
    public AudioClip menuMusic;        // menu track
    public AudioClip gameMusic;        // game track

    public float fadeSpeed = 0.8f;       // speed of fade in/out
    private float targetVolume = 0.5f;

    void Awake()
    {
        DontDestroyOnLoad(gameObject); // persist across scenes
        musicSource.volume = 0f;       // start silent

        // Listen for scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        // Smoothly fade to target volume
        musicSource.volume = Mathf.Lerp(musicSource.volume, targetVolume, fadeSpeed * Time.deltaTime);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Decide which track to play based on scene name
        if (scene.name == "KahuMenu")       // menu scene name
        {
            StartCoroutine(SwitchTrack(menuMusic));
        }
        else if (scene.name == "KahuGame")  //  game scene name
        {
            StartCoroutine(SwitchTrack(gameMusic));
        }
    }

    IEnumerator SwitchTrack(AudioClip newClip)
    {
        // Fade out current track
        targetVolume = 0f;
        yield return new WaitForSeconds(1f);

        // Switch clip and play
        musicSource.clip = newClip;
        musicSource.Play();

        // Fade in
        targetVolume = 0.5f;
    }

    
    public void FadeOutMusic()
    {
        targetVolume = 0f;
    }
}