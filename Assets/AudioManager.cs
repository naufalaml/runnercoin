using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Music Clips")]
    public AudioClip menuMusic;     // drag musik menu ke sini
    public AudioClip gameMusic;     // drag musik gameplay ke sini

    [Header("Audio Sources")]
    public AudioSource musicSource; // untuk musik background
    public AudioSource sfxSource;   // untuk efek suara

    private const string MUSIC_VOL_KEY = "MusicVolume";
    private const string SFX_VOL_KEY = "SFXVolume";
    private const string MUTE_KEY = "IsMuted";

    void Awake()
    {
        // singleton - pastikan hanya ada 1 AudioManager
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // jangan hancurkan saat pindah scene

        // dengarkan perpindahan scene
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // muat pengaturan volume yang tersimpan
        LoadAndApplySettings();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ganti musik berdasarkan nama scene
        if (scene.name == "MainMenuScene")
        {
            PlayMusic(menuMusic);
        }
        else if (scene.name == "SampleScene")
        {
            PlayMusic(gameMusic);
        }
    }

    void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;

        // jangan restart kalau musik yang sama masih jalan
        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    // === Dipanggil oleh SettingsManager ===

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat(MUSIC_VOL_KEY, volume);
        if (musicSource != null)
            musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat(SFX_VOL_KEY, volume);
        if (sfxSource != null)
            sfxSource.volume = volume;
    }

    public void SetMute(bool isMuted)
    {
        PlayerPrefs.SetInt(MUTE_KEY, isMuted ? 1 : 0);
        if (musicSource != null)
            musicSource.mute = isMuted;
        if (sfxSource != null)
            sfxSource.mute = isMuted;
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 0.75f);
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat(SFX_VOL_KEY, 0.75f);
    }

    public bool GetMute()
    {
        return PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
    }

    void LoadAndApplySettings()
    {
        float musicVol = GetMusicVolume();
        float sfxVol = GetSFXVolume();
        bool isMuted = GetMute();

        if (musicSource != null)
        {
            musicSource.volume = musicVol;
            musicSource.mute = isMuted;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVol;
            sfxSource.mute = isMuted;
        }
    }

    // untuk memainkan efek suara sekali (one-shot)
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null && !sfxSource.mute)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
