using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth2D : MonoBehaviour
{
    public static PlayerHealth2D Instance; // <-- Voeg deze regel toe!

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
    public AudioClip damageSound;
    public AudioClip deathSound;

    [SerializeField] private int currentLives;
    private int currentHits;
    private Vector3 respawnPosition;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;
    private AudioSource audioSource;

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Spike") && !isInvincible)
        {
            Debug.Log("Player hit by spike!");
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        currentHits++;
        PlaySound(damageSound);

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
        PlaySound(deathSound);

        if (currentLives <= 0)
        {
            GameOver();
        }
        else
        {
            Respawn();
        }
        UpdateHealthText();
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
        Time.timeScale = 0f; // Pause het spel
        if (gameOverScreenObject)
            gameOverScreenObject.SetActive(true);

        if (gameOverScreen)
            gameOverScreen.Setup(currentLives); // Roep Setup aan op het GameOverScreen script
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource && clip)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // Voor de retry knop
    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}