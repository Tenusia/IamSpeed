using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] TextMeshProUGUI scoreText;

    public void UpdateSpeed(int speed)
    {
        speedText.text = speed.ToString() + "Km/u";
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Points: " + score.ToString();
    }
}