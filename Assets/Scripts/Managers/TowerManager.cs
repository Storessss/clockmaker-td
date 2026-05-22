using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class TowerManager : MonoBehaviour
{
    // Codice di questo file adattato da output AI (Euria Infomaniak)
    [Header("References")]
    [SerializeField] Tilemap plotTilemap;
    [SerializeField] Tilemap highlightTilemap;
    [SerializeField] TileBase highlightTile;

    Vector3Int gridPosition = Vector3Int.one * 9999;
    bool tileIsValid;

    InputAction clickAction;

    void Start()
    {
        clickAction = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        ClearHighlight();

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());
        gridPosition = plotTilemap.WorldToCell(mousePosition);

        if (plotTilemap.GetTile(gridPosition) != null &&
        !LevelManager.main.usedTiles.Contains(gridPosition))
        {
            tileIsValid = true;
            HighlightPlot(gridPosition);
        }
        else
        {
            tileIsValid = false;
        }
        
        // TODO: tolto parte di condizione controlla se funziona ancora:
        // && !LevelManager.main.usedTiles.Contains(gridPosition)
        if (clickAction.IsPressed() && tileIsValid)
        {
            PlaceTower(gridPosition);
        }
    }

    void PlaceTower(Vector3Int position)
    {
        if (LevelManager.main.towerToPlace != null)
        {
            if (LevelManager.main.money >= LevelManager.main.towerToPlace.cost)
            {    
                LevelManager.main.usedTiles.Add(gridPosition);
                LevelManager.main.money -= LevelManager.main.towerToPlace.cost;
                LevelManager.main.moneySpent += LevelManager.main.towerToPlace.
                cost;
                LevelManager.main.towersBuilt += 1;

                Vector3 worldPos = plotTilemap.CellToWorld(position);
                worldPos += new Vector3(0.5f, 0.5f, 0); 
                
                GameObject tower = Instantiate(
                    LevelManager.main.towerToPlace.prefab, 
                    worldPos, Quaternion.identity);

                tower.GetComponent<Tower>().Init(gridPosition);
                
                ClearHighlight();
                SoundManager.main.PlaySound(
                    SoundManager.SoundEffect.TowerPlace);
                tileIsValid = false;
            }
        }
    }

    void HighlightPlot(Vector3Int position)
    {
        highlightTilemap.SetTile(position, highlightTile);
    }

    void ClearHighlight()
    {
        if (gridPosition != Vector3Int.one * 9999)
        {
            highlightTilemap.SetTile(gridPosition, null);
        }
    }
}
