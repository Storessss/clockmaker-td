using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tower : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] TowerData data;
    [SerializeField] protected SpriteRenderer sr;
    [SerializeField] LineRenderer lr;
    [SerializeField] protected LayerMask enemyMask;

    protected float range;
    protected int damage;
    protected float fireRate;
    int health;

    int rangeRingSubdivisions = 30;

    protected void Start()
    {
        Init();
    }

    void Init()
    {
        range = data.range;
        damage = data.damage;
        fireRate = data.fireRate;
        health = data.health;
    }

    protected void Update()
    {
        DrawRange();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    // Codice per disegnare l'anello dell'area di azione
    // Questo funziona solo nell'editor
    void OnDrawGizmosSelected()
    {
        Handles.color = Color.black;
        Handles.DrawWireDisc(transform.position, transform.forward, range);
    }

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

    protected RaycastHit2D[] RangeRaycast()
    {
        return Physics2D.CircleCastAll(
            transform.position, 
            range, 
            (Vector2)transform.position, 
            0f, 
            enemyMask);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        lr.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        lr.enabled = false;
    }
}
