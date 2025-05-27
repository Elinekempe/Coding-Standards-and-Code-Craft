using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth2D : MonoBehaviour
{
    public static PlayerHealth2D Instance; // <-- Singleton

    [Header("Health Settings")]
    public int maxLives = 3;
    public int hitsPerLife = 3;

    [Header("UI Elements")]
    public GameObject gameOverScreenObject; // Het UI GameObject
    public GameOverScreen gameOverScreen; // Verwijzing naar het GameOverScreen script
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Effects")]
    public float respawnInvincibilityTime = 2f;
    public Color invincibleColor = new Color(1, 1, 1, 0.5f);
    public AudioClip deathSound;
    public AudioClip SpikeSound; // <-- Toegevoegd

    [SerializeField] private int currentLives;
    private int currentHits;
    private Vector3 respawnPosition;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;
    private AudioSource audioSource;
    private Vector2 teleportPositionLevel1 = new Vector2(-28f, -13f);
    private AudioManager audioManager;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        gameOverScreenObject = GameObject.FindWithTag("GameOverBackground");
        gameOverScreen = gameOverScreenObject.GetComponent<GameOverScreen>();
        healthText = GameObject.FindWithTag("HealthText")?.GetComponent<TextMeshProUGUI>();
        audioManager = FindAnyObjectByType<AudioManager>();

        currentLives = maxLives;
        currentHits = 0;
        respawnPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;
        audioSource = GetComponent<AudioSource>();

        UpdateHealthText();
        if (gameOverScreenObject)
            gameOverScreenObject.SetActive(false);
    }

    private void Update()
    {
        if (currentLives <= 0 && gameOverScreenObject.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            RetryGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Spike") && !isInvincible)
        {
            TakeDamage();
            audioManager.PlaySFX(audioManager.Spike); // Speel spike geluid af

        }
    }

    public void TakeDamage()
    {
        currentHits++;

        if (currentHits >= hitsPerLife)
        {
            LoseLife();
            currentHits = 0;
        }

        UpdateHealthText();
        StartCoroutine(FlashPlayer());
    }

    private void UpdateHealthText()
    {
        if (healthText)
        {
            healthText.text = $"Health: {currentLives} / {maxLives}";
        }
    }

    private System.Collections.IEnumerator FlashPlayer()
    {
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = invincibleColor;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = normalColor;
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void LoseLife()
    {
        currentLives--;
        UpdateHealthText();
        PlaySound(deathSound);

        if (currentLives <= 0)
        {
            GameOver();
        }
        else
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        StartCoroutine(InvincibilityFrames());
        transform.position = respawnPosition;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; UpdateHealthText();
    }

    private System.Collections.IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        spriteRenderer.color = invincibleColor;

        yield return new WaitForSeconds(respawnInvincibilityTime);

        isInvincible = false;
        spriteRenderer.color = normalColor;
    }

    private void GameOver()
    {
        Time.timeScale = 0f;
        if (gameOverScreenObject)
        {
            gameOverScreenObject.SetActive(true);
        }

        if (gameOverScreen)
            gameOverScreen.Setup(currentLives);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource && clip)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void RetryGame()
    {
        SceneManager.LoadScene("Level_1");
        CoinCollector.Instance.ResetCoins();
        gameOverScreenObject.SetActive(false);

        currentLives = maxLives;
        UpdateHealthText();
        Respawn();

        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}