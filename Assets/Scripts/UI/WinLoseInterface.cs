using System.Data.Common;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SQLite;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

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

    [SerializeField] TextMeshProUGUI yourNameText;
    [SerializeField] TMP_InputField  nameInput;
    [SerializeField] TextMeshProUGUI errorText;

    [SerializeField] GameObject hudParent;
    [SerializeField] GameObject thisParent;

    [SerializeField] int nameMaxCharacters = 15;

    void Update()
    {
        if (LevelManager.main.gameOver)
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
        if (string.IsNullOrEmpty(nameInput.text))
        {
            errorText.text = "Please insert a name";
        }
        else if (nameInput.text.Length > nameMaxCharacters)
        {
            errorText.text = "The name is too long";
        }
        else
        {     
            // Aiuto dell'IA per capire la sintassi
            // Una volta capita adattato o scritto a mano
            SQLiteConnection dbConnection = new SQLiteConnection(Db.dbPath);

            dbConnection.CreateTable<Scoreboard>();

            var score = new Scoreboard
            {
                username = nameInput.text,
                wave = LevelManager.main.currentWave,
                score = LevelManager.main.score
            };

            dbConnection.Insert(score);
            dbConnection.Dispose();

            // Non funziona...
            // Sembra che la UI non ce lo abbia bisogno quindi lo commento
            // Time.timeScale = 1.0f;
            SceneManager.LoadScene("MainMenu");
        }

    }

    void Start()
    {
        // Non viene reimpostato a 1.0 per qualche motivo
        // Quindi lo metto nello Start e non prima di cambiare scena
        Time.timeScale = 1.0f;

        yourNameText.text = $"YOUR NAME: (Max. {nameMaxCharacters})";
    }
}
