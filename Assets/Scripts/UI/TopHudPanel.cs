using TMPro;
using UnityEngine;

public class TopHudPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] TextMeshProUGUI waveToWinText;

    void Update()
    {
        waveText.text = "Wave: " + LevelManager.main.currentWave;
        scoreText.text = "Score: " + LevelManager.main.score;
        healthText.text = LevelManager.main.lives.ToString();
        moneyText.text = LevelManager.main.money.ToString();
    }

    void Start()
    {
        waveToWinText.text = 
        $"Reach wave {LevelManager.main.waveToWin} to win!";
    }
}
