using UnityEngine;
using TMPro;

public class WonGameScript : MonoBehaviour
{
    [SerializeField] private CoinCollector coinCollector;
    [SerializeField] private int coinThreshold = 10;

    private PlayerHealth2D playerHealth2D;
    private GameOverScreen gameOverScreen;
    private AudioManager audioManager;
    private SpriteRenderer spriteRenderer;
    private bool gameWon = false;

    private void Start()
    {
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
        }

        playerHealth2D = FindObjectOfType<PlayerHealth2D>();
        if (playerHealth2D != null)
        {
            gameOverScreen = playerHealth2D.gameOverScreen;
        }
        else
        {
            Debug.LogWarning("PlayerHealth2D not found. GameOverScreen won't work properly.");
        }

        audioManager = FindAnyObjectByType<AudioManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
    }

    private void Update()
    {
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
            if (coinCollector == null)
            {
                return;
            }
        }

        if (gameWon && gameOverScreen && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }

        spriteRenderer.enabled = coinCollector.Coin >= coinThreshold;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spriteRenderer.enabled && other.CompareTag("Player"))
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        gameWon = true;
        Time.timeScale = 0f;

        if (gameOverScreen != null)
        {
            gameOverScreen.gameObject.SetActive(true);
            gameOverScreen.Setup();
        }
        else
        {
            Debug.LogWarning("GameOverScreen not available from PlayerMovement.");
        }

        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.Gewonnen);
        }

        var gameStateText = GameObject.Find("GameState")?.GetComponent<TextMeshProUGUI>();
        if (gameStateText != null)
        {
            gameStateText.text = "YOU WIN";
        }
        else
        {
            Debug.LogWarning("GameState TextMeshProUGUI not found. Creating temporary win message.");
            var allTexts = FindObjectsOfType<TextMeshProUGUI>();
            foreach (var text in allTexts)
            {
                if (text.name.ToLower().Contains("gamestate") || text.name.ToLower().Contains("state"))
                {
                    text.text = "You Win!";
                    Debug.Log($"Updated {text.name} with win message");
                    break;
                }
            }
        }

        Debug.Log("Player won the game!");
    }

    private void RestartGame()
    {
        Debug.Log("Restarting game from win screen...");
        Time.timeScale = 1f; // Restore time scale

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
