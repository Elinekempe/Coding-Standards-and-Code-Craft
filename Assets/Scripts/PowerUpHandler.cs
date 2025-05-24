using System;
using System.Collections;
using UnityEngine;

public class PowerUpHandler : MonoBehaviour
{
    [SerializeField] private float speedBoost = 2f;
    [SerializeField] private float duration = 5f;
    [SerializeField] private bool isJumpPot = false;

    private PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isJumpPot)
            {
                Debug.Log("Jump Potion collected!");
                playerMovement.GiveExtraJump();
            }
            else
            {
                Debug.Log("Power-up collected!");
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
