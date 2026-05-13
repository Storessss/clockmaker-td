using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;
    public Transform[] path;
    public int enemiesAlive;

    void Awake()
    {
        main = this;
    }
}
