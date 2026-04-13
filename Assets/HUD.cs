using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public Text scoreText;
    public Text timeText;
    public Text livesText;

    void Update()
    {
        GameController.Tick(Time.deltaTime);
        if (scoreText != null) scoreText.text = "Score: " + GameController.Score;
        if (timeText != null) timeText.text = "Tempo: " + GameController.ElapsedTime.ToString("F1") + "s";
        if (livesText != null) livesText.text = "Vidas: " + GameController.Lives;
    }
}
