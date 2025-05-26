using UnityEngine;
using TMPro;  // Dit is de correcte using voor TextMeshPro
using UnityEngine.UI;  //  Voor Unity's standaard UI elementen, indien nodig
using UnityEngine.SceneManagement;  // Voor scene management, indien nodig

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI coinsText;

    public void Setup(int score)
    {
        gameObject.SetActive(true);
        // Find and update the coinText only if the object exists
        coinsText = GameObject.Find("DeathCoins")?.GetComponent<TextMeshProUGUI>();
        if (coinsText != null && CoinCollector.Instance != null)
        {
            coinsText.text = CoinCollector.Instance.coin.ToString() + " Coins";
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