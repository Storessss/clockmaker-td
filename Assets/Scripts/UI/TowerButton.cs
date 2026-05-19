using UnityEngine;

public class TowerButton : MonoBehaviour
{
    TowerData data;

    public void SetTowerType(TowerData data)
    {
        this.data = data;
    }

    public void SelectTower()
    {
        LevelManager.main.towerPrefabToPlace = data.prefab;
        transform.parent.GetComponent<RightHudPanel>().SetDescription(data);
    }
}
