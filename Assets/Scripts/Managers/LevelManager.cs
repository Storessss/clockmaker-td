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

    public GameObject towerPrefabToPlace;
    
    void Awake()
    {
        main = this;
    }
}
