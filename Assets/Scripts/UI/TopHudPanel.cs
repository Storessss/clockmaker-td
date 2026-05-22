using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TopHudPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] TextMeshProUGUI waveToWinText;
    [SerializeField] TextMeshProUGUI timeToNextWaveText;
    [SerializeField] TextMeshProUGUI giveUpButtonText;

    bool reallyGiveUp;

    void Update()
    {
        waveText.text = "Wave: " + LevelManager.main.currentWave;
        scoreText.text = "Score: " + LevelManager.main.score;
        healthText.text = LevelManager.main.lives.ToString();
        moneyText.text = LevelManager.main.money.ToString();
        
        if (LevelManager.main.timeToNextWave > 0)
        {
            timeToNextWaveText.text = 
            LevelManager.main.timeToNextWave.ToString("0.00");
        }
        else
        {
            timeToNextWaveText.text = "0.00";
        }

        if (reallyGiveUp)
        {
            giveUpButtonText.text = "Really Give Up?";
        }
        else
        {
            giveUpButtonText.text = "Give Up";
        }
    }

    void Start()
    {
        waveToWinText.text = 
        $"Reach wave {LevelManager.main.waveToWin} to win!";
    }

    public void GiveUp()
    {
        if (reallyGiveUp)
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            reallyGiveUp = true;
            StartCoroutine(DontGiveUp());
        }
    }
    
    IEnumerator DontGiveUp()
    {
        yield return new WaitForSeconds(2.5f);
        reallyGiveUp = false;
    }
}
