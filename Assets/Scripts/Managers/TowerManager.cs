using System.Collections;
using TMPro;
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

    [SerializeField] TextMeshProUGUI moneyText;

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

        // Posizione mouse in world pos
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());
        // Posizione mouse in celle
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
        // Se una torre è selezionata
        if (LevelManager.main.towerToPlace != null)
        {
            // Se si hanno soldi
            if (LevelManager.main.money >= LevelManager.main.towerToPlace.cost)
            {    
                // Aggiunge a celle occupate
                LevelManager.main.usedTiles.Add(gridPosition);
                // Statistiche
                LevelManager.main.money -= LevelManager.main.towerToPlace.cost;
                LevelManager.main.moneySpent += LevelManager.main.towerToPlace.
                cost;
                LevelManager.main.towersBuilt += 1;

                // Posiziona torre al centro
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
            else
            {
                StartCoroutine(NotEnoughMoney());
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

    // Lampeggia i soldi di rosse se non si hanno abbastanza fondi
    IEnumerator NotEnoughMoney()
    {
        for (int i = 0; i < 3; i++)
        {     
            moneyText.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            moneyText.color = Color.black;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
