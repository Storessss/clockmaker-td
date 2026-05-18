using Unity.Multiplayer.Center.Common;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    public GameObject prefab;
    public Sprite image;

    public string towerName;
    public string description;
    public int cost;
    public int damage;
    public float fireRate;
    public float range;
    public int health;
    public string type;
}
