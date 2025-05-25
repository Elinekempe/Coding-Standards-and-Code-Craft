using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CoinCollector : MonoBehaviour
{
  public static CoinCollector Instance; // Singleton instance

  [SerializeField] private TextMeshProUGUI coinText;
  public int coin = 0;

  private void Awake()
  {
    if (Instance == null)
    {
      Instance = this;
      DontDestroyOnLoad(gameObject);
    }
    else
    {
      Destroy(gameObject);
      return;
    }
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Coin"))
    {
      coin++;
      coinText.text = "Coins: " + coin.ToString();
      Destroy(other.gameObject);
    }
  }
}