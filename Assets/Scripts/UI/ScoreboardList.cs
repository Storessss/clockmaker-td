using System.Linq;
using SQLite;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreboardList : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject entryPrefab;
    [SerializeField] TextMeshProUGUI eraseDataButtonText;
    [SerializeField] GameObject scoreboardHeader;
    [SerializeField] GameObject emptyScoreboardTextPrefab;

    int eraseProgress = 0;
    string[] eraseTexts = {"Erase Data", "Really Erase?", "Erased"};

    GameObject emptySocoreboardText;

    void Start()
    {
        UpdateScoreboard();
    }

    void UpdateScoreboard()
    {
        foreach (Transform entry in transform) {
            Destroy(entry.gameObject);
        }

        Instantiate(scoreboardHeader, transform);

        SQLiteConnection dbConnection = new SQLiteConnection(Db.dbPath);

        dbConnection.CreateTable<Scoreboard>();

        // Stackoverflow non IA
        // Non c'è la funzione per prendere tutti :(
        var scores = dbConnection.CreateCommand(
            "SELECT * FROM Scoreboard ORDER BY score DESC"
            ).ExecuteDeferredQuery<Scoreboard>();

        if (scores.Count() > 0)
        {
            if (emptySocoreboardText != null)
            {
                Destroy(emptySocoreboardText);
            }
        }
        else
        {
            emptySocoreboardText = Instantiate(
                emptyScoreboardTextPrefab, 
                transform
                );
        }

        int place = 1;
        foreach (var score in scores)
        {
            GameObject entry = Instantiate(entryPrefab, transform);
            ScoreboardEntry entryScript = entry.GetComponent<ScoreboardEntry>();
            entryScript.Init(
                place, 
                score.username, 
                score.date, 
                score.wave, 
                score.score
                );

            place += 1;
        }

        dbConnection.Dispose();
    }

    void Update()
    {
        eraseDataButtonText.text = eraseTexts[eraseProgress];
    }

    public void EraseData()
    {
        eraseProgress += 1;
        if (eraseProgress == 2)
        {
            SQLiteConnection dbConnection = new SQLiteConnection(Db.dbPath);
            dbConnection.CreateTable<Scoreboard>();
            dbConnection.DeleteAll<Scoreboard>();
            dbConnection.Dispose();
            UpdateScoreboard();
        }
        else if (eraseProgress >= 3)
        {
            eraseProgress = 0;
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
