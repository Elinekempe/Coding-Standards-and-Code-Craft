using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CoinCollector : MonoBehaviour
{
    public static CoinCollector Instance;

    [SerializeField] private TextMeshProUGUI coinText;

    public int Coin = 0;
    public int SecretCoin = 0;

    private AudioManager audioManager;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        coinText = GameObject.Find("CoinText")?.GetComponent<TextMeshProUGUI>();
        audioManager = FindAnyObjectByType<AudioManager>();
        UpdateCoinUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            Coin++;
            CollectCoin(other.gameObject);
        }
        else if (other.CompareTag("SecretCoin"))
        {
            SecretCoin++;
            CollectCoin(other.gameObject);
        }
    }

    private void CollectCoin(GameObject coinObject)
    {
        UpdateCoinUI();

        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.coin);
        }

        Destroy(coinObject);
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + Coin.ToString();
        }
    }

    public void ResetCoins()
    {
        Coin = 0;
        SecretCoin = 0;
        UpdateCoinUI();
    }
}