using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StoreManager : MonoBehaviour
{
    public static StoreManager instance;

    [Header("UI References")]
    public GameObject storePanel;
    public TextMeshProUGUI coinDisplayText;
    public TextMeshProUGUI shieldStatusText;
    public GameObject buyShieldButton;
    public TextMeshProUGUI notificationText; // teks notifikasi (drag dari Inspector)

    [Header("Shield Settings")]
    public int shieldPrice = 50;

    [Header("SFX")]
    public AudioClip purchaseSFX; // drag audio sfx beli shield ke sini

    private Coroutine notifCoroutine;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // sembunyikan notif di awal
        if (notificationText != null)
            notificationText.gameObject.SetActive(false);

        UpdateStoreUI();
    }

    public void OpenStore()
    {
        if (storePanel != null)
        {
            storePanel.SetActive(true);
            UpdateStoreUI();
        }
    }

    public void CloseStore()
    {
        if (storePanel != null)
        {
            storePanel.SetActive(false);
        }
    }

    public void BuyShield()
    {
        int totalCoin = PlayerPrefs.GetInt("TotalCoin", 0);
        bool alreadyOwned = PlayerPrefs.GetInt("HasShield", 0) == 1;

        if (alreadyOwned)
        {
            ShowNotification("Shield sudah dimiliki!", Color.yellow);
            return;
        }

        if (totalCoin >= shieldPrice)
        {
            // kurangi coin
            totalCoin -= shieldPrice;
            PlayerPrefs.SetInt("TotalCoin", totalCoin);

            // simpan shield
            PlayerPrefs.SetInt("HasShield", 1);
            PlayerPrefs.Save();

            ShowNotification("Shield berhasil dibeli!", Color.green);

            // mainkan SFX beli shield
            if (AudioManager.instance != null && purchaseSFX != null)
                AudioManager.instance.PlaySFX(purchaseSFX);

            Debug.Log("Shield dibeli! Sisa coin: " + totalCoin);
        }
        else
        {
            int kurang = shieldPrice - totalCoin;
            ShowNotification("Koin tidak cukup! Kurang " + kurang + " koin", Color.red);
        }

        UpdateStoreUI();
    }

    void ShowNotification(string message, Color color)
    {
        if (notificationText == null) return;

        // hentikan notif sebelumnya kalau masih jalan
        if (notifCoroutine != null)
            StopCoroutine(notifCoroutine);

        notifCoroutine = StartCoroutine(ShowNotifCoroutine(message, color));
    }

    IEnumerator ShowNotifCoroutine(string message, Color color)
    {
        notificationText.text = message;
        notificationText.color = color;
        notificationText.gameObject.SetActive(true);

        // tampilkan selama 2 detik
        yield return new WaitForSecondsRealtime(2f);

        // fade out dalam 0.5 detik
        float fadeDuration = 0.5f;
        float elapsed = 0f;
        Color startColor = notificationText.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            notificationText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        notificationText.gameObject.SetActive(false);
        // kembalikan alpha untuk penggunaan berikutnya
        notificationText.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
    }

    void UpdateStoreUI()
    {
        int totalCoin = PlayerPrefs.GetInt("TotalCoin", 0);
        bool hasShield = PlayerPrefs.GetInt("HasShield", 0) == 1;

        if (coinDisplayText != null)
            coinDisplayText.text = "Coin: " + totalCoin;

        if (shieldStatusText != null)
        {
            if (hasShield)
                shieldStatusText.text = "Shield: OWNED ";
            else
                shieldStatusText.text = "Shield: " + shieldPrice + " Coin";
        }

        if (buyShieldButton != null)
        {
            Button btn = buyShieldButton.GetComponent<Button>();
            if (btn != null)
            {
                // disable tombol kalau sudah punya atau coin kurang
                btn.interactable = !hasShield && totalCoin >= shieldPrice;
            }
        }
    }
}
