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
        LevelManager.main.towerToPlace = data;
        transform.parent.GetComponent<RightHudPanel>().SetDescription(data);
        SoundManager.main.PlaySound(SoundManager.SoundEffect.TowerPlace);
    }
}
