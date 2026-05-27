using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject[] enemyPrefabs;

    [Header("Attributes")]
    [SerializeField] int[] baseEnemies;
    [SerializeField] int[] enemyShowUpWave;
    [SerializeField] float timeBetweenEnemies = 0.5f;
    [SerializeField] float timeBetweenWaves = 5f;
    [SerializeField] float difficultyScalingFactor = 0.75f;
    [SerializeField] int waveToWin = 35;

    int[] enemiesToSpawn;
    bool isSpawning;

    IEnumerator StartWave()
    {
        isSpawning = true;
        LevelManager.main.timeToNextWave = timeBetweenWaves;
        // Attesa tra ondate
        yield return new WaitForSeconds(timeBetweenWaves);
        // Aumenta difficoltà e numero ondata
        LevelManager.main.currentWave += 1;
        IncreaseDifficulty();
        // Conta tutti i nemici da spaware assieme
        int allEnemiesToSpawn = 0;
        foreach (int enemyToSpawn in enemiesToSpawn)
        {
            allEnemiesToSpawn += enemyToSpawn;
        }
        // Cicla il numero appena trovato
        for (int i = 0; i < allEnemiesToSpawn; i++)
        {    
            // Fa passare tutti i prefab
            for (int j = 0; j < enemyPrefabs.Length; j++)
            {
                // Se quel prefab ha ancora nemici da spawnare
                if (enemiesToSpawn[j] > 0)
                {
                    // Se è passata la prima ondata dove si presenta questo tipo di nemico
                    if (LevelManager.main.currentWave >= enemyShowUpWave[j])
                    {
                        SpawnEnemy(j);
                        LevelManager.main.enemiesAlive += 1;
                        yield return new WaitForSeconds(timeBetweenEnemies);
                    }
                    enemiesToSpawn[j] -= 1;
                }
            }
        }
        isSpawning = false;
    }

    void Start()
    {
        LevelManager.main.waveToWin = waveToWin;
        enemiesToSpawn = new int[enemyPrefabs.Length];
        StartCoroutine(StartWave());
    }

    void Update()
    {
        if (!isSpawning && LevelManager.main.enemiesAlive <= 0)
        {
            LevelManager.main.money += 100;
            StartCoroutine(StartWave());
        }
        LevelManager.main.timeToNextWave -= Time.deltaTime;
    }

    void SpawnEnemy(int index)
    {
        Instantiate(
            enemyPrefabs[index], 
            LevelManager.main.path[0].position, 
            Quaternion.identity
            );
    }

    void IncreaseDifficulty()
    {
        for (int i = 0; i < enemyPrefabs.Length; i++)
        {    
            // Aumenta il numero di quel nemico solo se è già apparso
            if (LevelManager.main.currentWave >= enemyShowUpWave[i])
            {
                enemiesToSpawn[i] = Mathf.RoundToInt(baseEnemies[i] * Mathf.Pow(
                    LevelManager.main.currentWave, 
                    difficultyScalingFactor
                    ));
            }
        }
    }
}
