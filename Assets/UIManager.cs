using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;
    public Text endGameTitle;
    public Text endGameStats;
    private bool shown = false;

    void Update()
    {
        if (shown) return;
        if (GameController.GameOver)
        {
            shown = true;
            if (endGamePanel != null) endGamePanel.SetActive(true);
            if (endGameTitle != null)
                endGameTitle.text = GameController.Won ? "VITORIA!" : "FIM DE JOGO";
            if (endGameStats != null)
                endGameStats.text =
                    "Tempo: " + GameController.ElapsedTime.ToString("F1") + "s" +
                    "\nEstrelas: " + GameController.StarsCollected +
                    "\nScore: " + GameController.FinalScore;
        }
    }
}
