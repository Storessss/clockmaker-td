using System.Threading;
using TMPro;
using UnityEngine;

public class WinLoseInterface : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI damageDealtText;
    [SerializeField] TextMeshProUGUI livesLostText;
    [SerializeField] TextMeshProUGUI moneySpentText;
    [SerializeField] TextMeshProUGUI towersBuiltText;
    [SerializeField] TextMeshProUGUI damageToTowersText;
    [SerializeField] TextMeshProUGUI towersLostText;

    void Update()
    {
        waveText.text = LevelManager.main.currentWave.ToString();
        scoreText.text = LevelManager.main.score.ToString();
        damageDealtText.text = LevelManager.main.damageDealt.ToString();
        livesLostText.text = LevelManager.main.livesLost.ToString();
        moneySpentText.text = LevelManager.main.moneySpent.ToString();
        towersBuiltText.text = LevelManager.main.towersBuilt.ToString();
        damageToTowersText.text = LevelManager.main.damageToTowers.ToString();
        towersLostText.text = LevelManager.main.towersLost.ToString();
    }
}
