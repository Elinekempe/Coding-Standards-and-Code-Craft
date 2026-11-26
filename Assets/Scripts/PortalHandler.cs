using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalHandler : MonoBehaviour
{
    [SerializeField] private CoinCollector coinCollector;
    [SerializeField] private int coinThreshold = 1;
    [SerializeField] private string sceneToLoad;
    [SerializeField] private Vector2 teleportPosition = new Vector2(-28f, -13f);

    public static Vector2 nextSceneSpawnPosition;
    public static bool shouldTeleport = false;

    private AudioManager audioManager; // Voeg deze regel toe

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // If coinCollector is not set in inspector, try to find it via singleton
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
        }

        audioManager = FindAnyObjectByType<AudioManager>(); // AudioManager zoeken

        GetComponent<SpriteRenderer>().enabled = false;
        Debug.Log("PortalHandler started");

        // Check if player should be teleported in this scene
        if (shouldTeleport)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = nextSceneSpawnPosition;
                shouldTeleport = false;
                Debug.Log($"Player teleported to {nextSceneSpawnPosition}");
            }
        }
    }

    void Update()
    {
        // If coinCollector is still null, try to get it again (handles scene reloads)
        if (coinCollector == null)
        {
            coinCollector = CoinCollector.Instance;
            if (coinCollector == null)
                return; // Still not found, skip logic
        }

        if (coinCollector.Coin >= coinThreshold)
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
            Debug.Log("Portal touched - loading scene and teleporting player");
            nextSceneSpawnPosition = teleportPosition;
            shouldTeleport = true;

            // Speel teleport audio af
            if (audioManager == null)
                audioManager = FindAnyObjectByType<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlaySFX(audioManager.teleport);
            }

            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                SceneManager.LoadScene(sceneToLoad);
            }
            else
            {
                Debug.LogWarning("No scene specified to load.");
            }
        }
    }
}