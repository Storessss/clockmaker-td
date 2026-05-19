using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;
    public Transform[] path;
    public int enemiesAlive;
    public int currentWave;
    public int score;
    public int health = 10;
    public int money = 500;

    public TowerData towerToPlace;
    public List<Vector3Int> usedTiles = new List<Vector3Int>();

    void Awake()
    {
        main = this;
    }
}
