using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Enemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rb;
    [SerializeField] SpriteRenderer sr;
    [SerializeField] Material flashMaterial;
    [SerializeField] Material defaultMaterial;

    [Header("Attributes")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] int health = 100;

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

    public void TakeDamage(int damage)
    {
        health -= damage;
        sr.material = flashMaterial;
        StartCoroutine(StopFlash());
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        LevelManager.main.money += 5;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        LevelManager.main.enemiesAlive -= 1;
    }

    IEnumerator StopFlash()
    {
        yield return new WaitForSeconds(0.05f);
        sr.material = defaultMaterial;
    }
}
