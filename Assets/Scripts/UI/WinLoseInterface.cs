using System.Threading;
using TMPro;
using UnityEngine;

public class WinLoseInterface : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI titleText;

    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI damageDealtText;
    [SerializeField] TextMeshProUGUI livesLostText;
    [SerializeField] TextMeshProUGUI moneySpentText;
    [SerializeField] TextMeshProUGUI towersBuiltText;
    [SerializeField] TextMeshProUGUI damageToTowersText;
    [SerializeField] TextMeshProUGUI towersLostText;

    [SerializeField] TMP_InputField  nameInput;
    [SerializeField] TextMeshProUGUI errorText;

    [SerializeField] GameObject hudParent;
    [SerializeField] GameObject thisParent;

    void Update()
    {
        if (!LevelManager.main.gameOver)
        {    
            waveText.text = LevelManager.main.currentWave.ToString();
            scoreText.text = LevelManager.main.score.ToString();
            damageDealtText.text = LevelManager.main.damageDealt.ToString();
            livesLostText.text = LevelManager.main.livesLost.ToString();
            moneySpentText.text = LevelManager.main.moneySpent.ToString();
            towersBuiltText.text = LevelManager.main.towersBuilt.ToString();
            damageToTowersText.text = LevelManager.main.damageToTowers.ToString();
            towersLostText.text = LevelManager.main.towersLost.ToString();

            if (LevelManager.main.win)
            {
                titleText.text = "Victory!";
            }
            else
            {
                titleText.text = "Defeat!";
            }
        }
        else
        {
            CanvasGroup hudCanvasGroup = hudParent.GetComponent<CanvasGroup>(); 
            CanvasGroup thisCanvasGroup = thisParent.GetComponent<CanvasGroup>();

            hudCanvasGroup.blocksRaycasts = false; 
            hudCanvasGroup.interactable = false;
            LevelManager.main.towerToPlace = null;

            thisCanvasGroup.alpha = 1.0f;
            thisCanvasGroup.blocksRaycasts = true;
            thisCanvasGroup.interactable = true;

            Time.timeScale = 0f;
        }
    }

    public void SaveAndQuit()
    {
        Debug.Log("I am working!");
    }
}
