using UnityEngine;

public class RestartButton : MonoBehaviour
{
    public void OnRestartButtonPressed()
    {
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
