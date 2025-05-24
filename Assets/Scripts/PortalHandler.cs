using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalHandler : MonoBehaviour
{
    [SerializeField] private CoinCollector coinCollector;
    [SerializeField] private int coinThreshold = 1;
    [SerializeField] private Vector2 teleportPosition = new Vector2(-28f, -13f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        Debug.Log("PortalHandler started");
    }

    void Update()
    {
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
            Debug.Log("Portal touched - teleporting player");
            other.transform.position = teleportPosition;
        }
    }
}
