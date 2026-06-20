using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenStore()
    {
        if (StoreManager.instance != null)
        {
            StoreManager.instance.OpenStore();
        }
        else
        {
            Debug.LogError("StoreManager belum ada di scene!");
        }
    }

    public void OpenSettings()
    {
        if (SettingsManager.instance != null)
        {
            SettingsManager.instance.OpenSettings();
        }
        else
        {
            Debug.LogError("SettingsManager belum ada di scene!");
        }
    }

    public void QuitGame()
    {
        Debug.Log("Keluar Game");
        Application.Quit();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Reset timeScale agar game tidak freeze/pause saat dimainkan kembali
        SceneManager.LoadScene("MainMenuScene");
    }
}