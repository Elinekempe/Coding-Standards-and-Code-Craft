using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CoinCollector : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI coinText;
  public int coin = 0;

  private void Awake()
  {
    DontDestroyOnLoad(gameObject);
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