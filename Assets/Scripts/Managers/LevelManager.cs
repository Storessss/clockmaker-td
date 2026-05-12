using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;
    public Transform[] path;

    void Awake()
    {
        main = this;
    }
}
