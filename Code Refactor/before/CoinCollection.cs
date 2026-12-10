using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Nodig voor scene-load event

public class CoinCollector : MonoBehaviour
{
  public static CoinCollector Instance;

  [SerializeField] private TextMeshProUGUI coinText;
  public int coin = 0;
  public int SecretCoin = 0;

  private AudioManager audioManager; // Verwijzing naar AudioManager

  private void Awake()
  {
    // Singleton pattern
    if (Instance == null)
    {
      Instance = this;
      DontDestroyOnLoad(gameObject);
      SceneManager.sceneLoaded += OnSceneLoaded; // Luister naar scene-wisselingen
    }
    else
    {
      Destroy(gameObject);
      return;
    }
  }

  private void Start()
  {
    // Zoek de AudioManager in de scene
    audioManager = FindAnyObjectByType<AudioManager>();
  }

  private void OnDestroy()
  {
    // Vergeet niet om het event te unsubscriben om geheugenlekken te voorkomen
    if (Instance == this)
    {
      SceneManager.sceneLoaded -= OnSceneLoaded;
    }
  }

  // Wordt aangeroepen elke keer wanneer een nieuwe scene geladen is
  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    // Zoek de nieuwe coinText in de scene en update de UI
    coinText = GameObject.Find("CoinText")?.GetComponent<TextMeshProUGUI>();
    // Zoek de AudioManager opnieuw bij scene wissel
    audioManager = FindAnyObjectByType<AudioManager>();
    UpdateCoinUI();
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Coin"))
    {
      coin++;
      UpdateCoinUI();
      if (audioManager != null)
      {
        audioManager.PlaySFX(audioManager.coin);
      }
      Destroy(other.gameObject);
    }
    
    if (other.CompareTag("SecretCoin"))
    {
      SecretCoin += 1;
      if (audioManager != null)
      {
        audioManager.PlaySFX(audioManager.coin);
      }
      Destroy(other.gameObject);
    }
  }

  // Aparte functie voor UI-update (herbruikbaar)
  private void UpdateCoinUI()
  {
    if (coinText != null)
    {
      coinText.text = "Coins: " + coin.ToString();
    }
  }

  public void ResetCoins()
  {
    coin = 0;
    SecretCoin = 0;
    UpdateCoinUI();
  }
}