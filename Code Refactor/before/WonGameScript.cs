using UnityEngine;
using TMPro;

public class WonGameScript : MonoBehaviour
{
    [SerializeField] private CoinCollector coinCollector;
    [SerializeField] private int coinThreshold = 10; // Set required coins to win
    private PlayerHealth2D playerHealth2D; // Reference to player health
    private GameOverScreen gameOverScreen; // Now getting from player
    private AudioManager audioManager;
    private bool gameWon = false; // Track if game is won

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // If coinCollector is not set in inspector, try to find it via singleton
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
        }

        // Get reference to PlayerHealth2D and its GameOverScreen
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
        GetComponent<SpriteRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // If coinCollector is still null, try to get it again
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
            if (coinCollector == null)
                return;
        }

        // Handle restart input when game is won
        if (gameWon && gameOverScreen && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }

        if (coinCollector.coin >= coinThreshold)
        {
            GetComponent<SpriteRenderer>().enabled = true;
        }
        else
        {
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GetComponent<SpriteRenderer>().enabled && other.CompareTag("Player"))
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        gameWon = true;
        Time.timeScale = 0f; // Freeze time like in GameOver

        // Use GameOverScreen directly from PlayerMovement
        if (gameOverScreen != null)
        {
            gameOverScreen.gameObject.SetActive(true);
            gameOverScreen.Setup();
        }
        else
        {
            Debug.LogWarning("GameOverScreen not available from PlayerMovement.");
        }

        // Play win sound
        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.Gewonnen);
        }

        // Find and update GameState text
        TextMeshProUGUI gameStateText = GameObject.Find("GameState")?.GetComponent<TextMeshProUGUI>();
        if (gameStateText != null)
        {
            gameStateText.text = "YOU WIN";
        }
        else
        {
            Debug.LogWarning("GameState TextMeshProUGUI not found. Creating temporary win message.");
            // Alternative: try to find any text component that might serve as game state
            TextMeshProUGUI[] allTexts = FindObjectsOfType<TextMeshProUGUI>();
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
