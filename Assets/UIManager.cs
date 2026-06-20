using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Victory")]
    public GameObject victoryPanel;

    [Header("Boss HP")]
    public GameObject bossHPBarObject;    // parent object HP bar
    public Slider bossHPSlider;           // slider HP boss
    public TextMeshProUGUI bossHPText;    // teks HP boss (opsional)

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // sembunyikan panel di awal
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (bossHPBarObject != null)
            bossHPBarObject.SetActive(false);
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ShowBossHP()
    {
        if (bossHPBarObject != null)
            bossHPBarObject.SetActive(true);
    }

    public void UpdateBossHP(int currentHP, int maxHP)
    {
        if (bossHPSlider != null)
        {
            bossHPSlider.maxValue = maxHP;
            bossHPSlider.value = currentHP;
        }

        if (bossHPText != null)
        {
            bossHPText.text = "BOSS: " + currentHP + " / " + maxHP;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}