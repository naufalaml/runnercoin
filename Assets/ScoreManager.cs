using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int coin = 0;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI highScoreText;

    private int highScore;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // ambil total coin tersimpan
        coin = PlayerPrefs.GetInt("TotalCoin", 0);

        // ambil highscore
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        UpdateUI();
        UpdateHighScoreUI();
    }
    void Update()
{
    if (Keyboard.current.deleteKey.wasPressedThisFrame)
    {
        PlayerPrefs.DeleteAll();

        coin = 0;
        highScore = 0;

        UpdateUI();
        UpdateHighScoreUI();

        Debug.Log("Save direset!");
    }
}

    // tambah coin
    public void AddCoin(int amount)
    {
        coin += amount;

        // save coin
        PlayerPrefs.SetInt("TotalCoin", coin);
        PlayerPrefs.Save();

        UpdateUI();
    }

    // update ui coin
    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Coin " + coin;
    }

    // update score distance
    public void UpdateDistance(float dist)
    {
        int meter = Mathf.FloorToInt(dist);

        if (distanceText != null)
        {
            distanceText.text = "Score " + meter.ToString("N0") + " m";
        }

        // highscore
        if (meter > highScore)
        {
            highScore = meter;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            UpdateHighScoreUI();
        }
    }

    // update ui highscore
    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            highScoreText.text = "High Score " + highScore.ToString("N0") + " m";
        }
    }
}