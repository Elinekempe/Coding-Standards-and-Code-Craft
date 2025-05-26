using UnityEngine;
using TMPro;  // Dit is de correcte using voor TextMeshPro
using UnityEngine.UI;  //  Voor Unity's standaard UI elementen, indien nodig
using UnityEngine.SceneManagement;  // Voor scene management, indien nodig

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI coinsText;  // Gebruik TextMeshProUGUI i.p.v. Text

    public void Setup(int score)
    {
        gameObject.SetActive(true);
        coinsText.text = score.ToString() + " Coins";  // Toegevoegde spatie voor leesbaarheid
    }
    public void RestartButton()
    {
        SceneManager.LoadScene("Level_1");  // Zorg ervoor dat de scene naam correct is
    }
}