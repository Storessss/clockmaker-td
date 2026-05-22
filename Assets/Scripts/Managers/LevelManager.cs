using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;
    public Transform[] path;
    public int enemiesAlive;
    public int currentWave;
    public int score;
    public int lives = 10;
    public int money = 500;

    public float timeToNextWave = 0;

    public TowerData towerToPlace;
    public List<Vector3Int> usedTiles = new List<Vector3Int>();

    public int damageDealt = 0;
    public int livesLost = 0;
    public int moneySpent = 0;
    public int towersBuilt = 0;
    public int damageToTowers = 0;
    public int towersLost = 0;

    public bool gameOver = false;
    public bool win = false;
    public int waveToWin;

    void Awake()
    {
        main = this;
    }

    void Update()
    {
        if (lives <= 0)
        {
            GameOver(false);
        }
        else if (currentWave >= waveToWin && enemiesAlive <= 0)
        {
            GameOver(true);
        }
    }

    void GameOver(bool win)
    {
        if (!gameOver)
        {
            gameOver = true;
            this.win = win;
            if (win)
            {
                SoundManager.main.PlaySound(SoundManager.SoundEffect.GameWin);
            }
            else
            {
                SoundManager.main.PlaySound(SoundManager.SoundEffect.GameLose);
            }
        }
    }
}
