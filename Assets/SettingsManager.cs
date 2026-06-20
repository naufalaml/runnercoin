using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager instance;

    [Header("UI Panel")]
    public GameObject settingsPanel;

    [Header("Audio Sliders")]
    public Slider musicSlider;       // slider untuk musik
    public Slider sfxSlider;         // slider untuk efek suara

    [Header("Mute Toggle")]
    public Toggle muteToggle;        // toggle untuk mute semua audio

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // muat pengaturan dari AudioManager
        float savedMusic = 0.75f;
        float savedSfx = 0.75f;
        bool savedMute = false;

        if (AudioManager.instance != null)
        {
            savedMusic = AudioManager.instance.GetMusicVolume();
            savedSfx = AudioManager.instance.GetSFXVolume();
            savedMute = AudioManager.instance.GetMute();
        }

        // set slider ke nilai yang tersimpan
        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfx;
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        if (muteToggle != null)
        {
            muteToggle.isOn = savedMute;
            muteToggle.onValueChanged.AddListener(OnMuteChanged);
        }

        // sembunyikan panel di awal
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        PlayerPrefs.Save();
    }

    void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetMusicVolume(value);
    }

    void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetSFXVolume(value);
    }

    void OnMuteChanged(bool isMuted)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetMute(isMuted);
    }
}
