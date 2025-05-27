using UnityEngine;
using TMPro;

public class WonGameScript : MonoBehaviour
{
    [SerializeField] private CoinCollector coinCollector;
    [SerializeField] private int coinThreshold = 10; // Set required coins to win
    [SerializeField] private GameObject gameOverScreenObject; // Serialized for Inspector
    [SerializeField] private GameOverScreen gameOverScreen; // Serialized for Inspector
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

        // If not set in inspector, find them
        if (gameOverScreenObject == null)
        {
            gameOverScreenObject = GameObject.FindWithTag("GameOverBackground");
        }
        if (gameOverScreen == null && gameOverScreenObject != null)
        {
            gameOverScreen = gameOverScreenObject.GetComponent<GameOverScreen>();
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
        if (gameWon && gameOverScreenObject.activeSelf && Input.GetKeyDown(KeyCode.Space))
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

        if (gameOverScreenObject)
        {
            gameOverScreenObject.SetActive(true);
        }

        if (gameOverScreen)
            gameOverScreen.Setup();

        // Play win sound
        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.Gewonnen); // Use coin sound or add a win sound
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
