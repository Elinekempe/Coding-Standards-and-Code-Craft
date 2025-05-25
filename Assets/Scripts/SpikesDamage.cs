using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth2D : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxLives = 3;
    public int hitsPerLife = 3;
    
    [Header("UI Elements")]
    public Image healthBar;
    public GameObject gameOverScreen;
    
    [Header("Effects")]
    public float respawnInvincibilityTime = 2f;
    public Color invincibleColor = new Color(1, 1, 1, 0.5f);
    public AudioClip damageSound;
    public AudioClip deathSound;

    private int currentLives;
    private int currentHits;
    private Vector3 respawnPosition;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;
    private AudioSource audioSource;

    void Start()
    {
        currentLives = maxLives;
        currentHits = 0;
        respawnPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;
        audioSource = GetComponent<AudioSource>();
        
        UpdateHealthBar();
        if (gameOverScreen) gameOverScreen.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike") && !isInvincible)
        {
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
        
        UpdateHealthBar();
        StartCoroutine(FlashPlayer());
    }

    private void UpdateHealthBar()
    {
        if (healthBar)
        {
            float fillAmount = (float)(maxLives * hitsPerLife - (currentLives * hitsPerLife + currentHits)) / (maxLives * hitsPerLife);
            healthBar.fillAmount = 1 - fillAmount;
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
    }

    private void Respawn()
    {
        StartCoroutine(InvincibilityFrames());
        transform.position = respawnPosition;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        UpdateHealthBar();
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
        if (gameOverScreen) gameOverScreen.SetActive(true);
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Voor de main menu knop
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}