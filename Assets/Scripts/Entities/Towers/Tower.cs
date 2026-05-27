using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tower : Entity, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] TowerData data;
    [SerializeField] LineRenderer lr;
    [SerializeField] protected LayerMask enemyMask;
    [SerializeField] Canvas healthBarCanvas;

    protected float range;
    protected int damage;
    protected float fireRate;

    int rangeRingSubdivisions = 30;

    Vector3Int tilePosition;

    CanvasGroup healthBarCanvasGroup;

    public void Init(Vector3Int tilePosition)
    {
        this.tilePosition = tilePosition;
    }

    new protected void Start()
    {
        Init();
        base.Start();
        healthBarCanvasGroup =healthBarCanvas.GetComponent<CanvasGroup>();
    }

    void Init()
    {
        range = data.range;
        damage = data.damage;
        fireRate = data.fireRate;
        health = data.health;
    }

    protected override void Die()
    {
        LevelManager.main.usedTiles.Remove(tilePosition);
        LevelManager.main.towersLost += 1;
        base.Die();
    }

    protected void Update()
    {
        DrawRange();
    }

    // Codice per disegnare l'anello dell'area di azione
    // Questo funziona solo nell'editor
    // void OnDrawGizmosSelected()
    // {
    //     Handles.color = Color.black;
    //     Handles.DrawWireDisc(transform.position, transform.forward, range);
    // }

    // Questo lo disegna nel gioco usando un line renderer
    // Il codice serve a impostare un numero di punti in un cerchio
    // Poi il line renderer connette quei punti
    void DrawRange()
    {
        float angleStep = 2f * Mathf.PI / rangeRingSubdivisions;

        lr.positionCount = rangeRingSubdivisions;

        for (int i = 0; i < rangeRingSubdivisions; i++)
        {
            float angle = angleStep * i;

            float xPosition = range * Mathf.Cos(angle);
            float yPosition = range * Mathf.Sin(angle);

            Vector2 pointInRing = new Vector2(
                transform.position.x + xPosition, 
                transform.position.y + yPosition
                );

            lr.SetPosition(i, pointInRing);
        }
    }

    // Creazione raycast di default
    protected RaycastHit2D[] RangeRaycast()
    {
        return Physics2D.CircleCastAll(
            transform.position, 
            range, 
            (Vector2)transform.position, 
            0f, 
            enemyMask);
    }

    // Mostra range e vita
    public void OnPointerEnter(PointerEventData eventData)
    {
        lr.enabled = true;
        healthBarCanvasGroup.alpha = 1.0f;
    }

    // Nasconde range e vita
    public void OnPointerExit(PointerEventData eventData)
    {
        lr.enabled = false;
        healthBarCanvasGroup.alpha = 0f;
    }
}
