using UnityEngine;
using TMPro;  // Dit is de correcte using voor TextMeshPro

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI coinsText;  // Gebruik TextMeshProUGUI i.p.v. Text
    
    public void Setup(int score)
    {
        gameObject.SetActive(true);
        coinsText.text = score.ToString() + " Coins";  // Toegevoegde spatie voor leesbaarheid
    }
}