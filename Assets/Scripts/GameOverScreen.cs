using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI secretCoinsText;
    public void Setup()
    {
        gameObject.SetActive(true);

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