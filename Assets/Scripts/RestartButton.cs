using UnityEngine;

public class RestartButton : MonoBehaviour
{
    public AudioClip restartSound;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = FindAnyObjectByType<AudioSource>();
    }

    public void OnRestartButtonPressed()
    {
        // Speel restart audio af als die bestaat
        if (audioSource != null && restartSound != null)
        {
            audioSource.PlayOneShot(restartSound);
        }

        PlayerHealth2D playerHealthInstance = FindAnyObjectByType<PlayerHealth2D>();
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