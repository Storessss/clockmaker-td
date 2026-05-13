using System.IO;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] float moveSpeed = 2f;

    Transform target;
    int pathIndex;

    void Start()
    {
        target = LevelManager.main.path[0];
    }

    void Update()
    {
        if (Vector2.Distance(target.position, transform.position) <= 0.1f)
        {
            transform.position = target.position;
            pathIndex += 1;
            if (pathIndex >= LevelManager.main.path.Length)
            {
                DamageBase();
                return;
            }
            else
            {    
                target = LevelManager.main.path[pathIndex];
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    void DamageBase()
    {
        LevelManager.main.health -= 1;
        Destroy(gameObject);
    }

    void Die()
    {
        LevelManager.main.money += 5;
    }

    void OnDestroy()
    {
        LevelManager.main.enemiesAlive -= 1;
    }
}
