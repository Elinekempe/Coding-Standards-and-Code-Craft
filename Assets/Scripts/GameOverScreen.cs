using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI secretCoinsText;
    private AudioManager audioManager; // Verwijzing naar AudioManager zoals in CoinCollector

    private void Awake()
    {
        // Zoek de AudioManager bij awake
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    public void Setup(int score)
    {
        gameObject.SetActive(true);

        // Death sound afspelen via AudioManager (net zoals in CoinCollector)
        if (audioManager != null && audioManager.death != null) // Zorg dat je een 'death' AudioClip hebt in AudioManager
        {
            audioManager.PlaySFX(audioManager.death);
        }

        UpdateCoinsUI();
    }

    private void UpdateCoinsUI()
    {
        coinsText = GameObject.Find("DeathCoins")?.GetComponent<TextMeshProUGUI>();
        if (coinsText != null && CoinCollector.Instance != null)
        {
            coinsText.text = CoinCollector.Instance.coin.ToString() + " Coins";
        }
        secretCoinsText = GameObject.Find("SecretCoins")?.GetComponent<TextMeshProUGUI>();
        if (secretCoinsText != null && CoinCollector.Instance != null)
        {
            secretCoinsText.text = CoinCollector.Instance.SecretCoin.ToString() + " / 7 Secret Coins";
        }
    }

    public void RestartButton()
    {
        Debug.Log("Restarting game...");
        PlayerHealth2D playerHealthInstance = FindObjectOfType<PlayerHealth2D>();
        if (playerHealthInstance != null)
        {
            playerHealthInstance.RetryGame();
        }
        else
        {
            Debug.LogError("PlayerHealth2D instance not found. Cannot restart game.");
        }
    }
}