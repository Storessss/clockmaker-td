using TMPro;
using UnityEngine;

public class InterfaceManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI moneyText;

    [SerializeField] TowerData[] data;
    [SerializeField] GameObject towerButtonPrefab;

    void Update()
    {
        waveText.text = "Wave: " + LevelManager.main.currentWave;
        scoreText.text = "Score: " + LevelManager.main.score;
        healthText.text = LevelManager.main.health.ToString();
        moneyText.text = LevelManager.main.money.ToString();
    }

    void CreateTowerButtons()
    {
        
    }
}
