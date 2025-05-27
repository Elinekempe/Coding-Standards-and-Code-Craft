using System;
using System.Collections;
using UnityEngine;

public class PowerUpHandler : MonoBehaviour
{
    [SerializeField] private float speedBoost = 2f;
    [SerializeField] private float duration = 5f;
    [SerializeField] private bool isJumpPot = false;

    private PlayerMovement playerMovement;
    private AudioManager audioManager; // Voeg deze regel toe

    private void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        audioManager = FindAnyObjectByType<AudioManager>(); // AudioManager zoeken
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Speel potion audio af
            if (audioManager != null)
            {
                audioManager.PlaySFX(audioManager.potion);
            }

            if (isJumpPot)
            {
                playerMovement.GiveExtraJump();
            }
            else
            {
                StartCoroutine(ActivatePowerUp());
            }
            Destroy(gameObject);
        }
    }

    private IEnumerator ActivatePowerUp()
    {
        playerMovement.speed *= speedBoost;
        yield return new WaitForSeconds(duration);
        playerMovement.speed /= speedBoost;
    }
}