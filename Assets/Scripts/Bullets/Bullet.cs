using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float destroyTime = 5f;

    bool playerBullet;
    Transform target;
    int damage;
    Vector2 direction;

    void FixedUpdate()
    {
        if (target == null)
        {
            // Si distrugge dopo un po' così si spera sia fuori dallo schermo
            StartCoroutine(DestroyBullet());
        }
        else
        {
            direction = (target.position - transform.position).normalized;

            RotateTowardsTarget();
        }
        // Se non ha una direzione perché il nemico e morto
        // Va in alto per non stare fermo
        if (direction == Vector2.zero)
        {
            direction = Vector2.up;
        }
        rb.linearVelocity = direction * moveSpeed;
    }

    public void Init(
        Transform target, 
        int damage, 
        bool playerBullet, 
        // default = (0, 0)
        // Grazie all'IA perché accetta solo primitivi
        Vector2 direction = default
        )
    {
        this.target = target;
        this.damage = damage;
        this.playerBullet = playerBullet;
        this.direction = direction;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && playerBullet)
        {
            collision.GetComponent<Enemy>().TakeDamage(damage);
            LevelManager.main.damageDealt += damage;
            Die();

            // Enemy script = collision.GetComponent<Enemy>();
            // script.TakeDamage(damage);
            // int actualDamage = Mathf.Min(damage, script.health);
            // Debug.Log(damage.ToString() + " " + script.health.ToString());
            // LevelManager.main.damageDealt += actualDamage;
        }
        else if (collision.CompareTag("Tower") && !playerBullet)
        {
            collision.GetComponent<Tower>().TakeDamage(damage);
            LevelManager.main.damageToTowers += damage;
            Die();
        }
    }

    // Serve per i missili sparati dal Seeker
    void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(
                target.position.y - transform.position.y, 
            target.position.x - transform.position.x
            ) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
            transform.rotation = targetRotation;
    }

    IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(destroyTime);
        Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
