using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject[] enemyPrefabs;

    [Header("Attributes")]
    [SerializeField] int baseEnemies = 5;
    [SerializeField] float timeBetweenEnemies = 0.5f;
    [SerializeField] float timeBetweenWaves = 5f;
    [SerializeField] float difficultyScalingFactor = 0.75f;

    int enemiesToSpawn;
    bool isSpawning;

    IEnumerator StartWave()
    {
        isSpawning = true;
        yield return new WaitForSeconds(timeBetweenWaves);
        LevelManager.main.currentWave += 1;
        IncreaseDifficulty();
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemy();
            LevelManager.main.enemiesAlive += 1;
            yield return new WaitForSeconds(timeBetweenEnemies);
        }
        isSpawning = false;
    }

    void Start()
    {
        StartCoroutine(StartWave());
    }

    void Update()
    {
        if (!isSpawning && LevelManager.main.enemiesAlive <= 0)
        {
            LevelManager.main.money += 100;
            StartCoroutine(StartWave());
        }
    }

    void SpawnEnemy()
    {
        Instantiate(
            enemyPrefabs[0], 
            LevelManager.main.path[0].position, 
            Quaternion.identity
            );
    }

    void IncreaseDifficulty()
    {
        enemiesToSpawn = Mathf.RoundToInt(baseEnemies * Mathf.Pow(
            LevelManager.main.currentWave, 
            difficultyScalingFactor
            ));
    }
}
