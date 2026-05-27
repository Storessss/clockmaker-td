using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Enemy : Entity
{
    [Header("References")]
    [SerializeField] protected Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] int scoreIncrement = 5;

    Transform target;
    int pathIndex;

    new protected void Start()
    {
        base.Start();
        target = LevelManager.main.path[0];
    }

    void Update()
    {
        // Passa da punto a punto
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

    protected void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    void DamageBase()
    {
        LevelManager.main.lives -= 1;
        LevelManager.main.livesLost += 1;
        SoundManager.main.PlaySound(SoundManager.SoundEffect.BaseHit);
        Destroy(gameObject);
    }

    protected override void Die()
    {
        LevelManager.main.money += 5;
        LevelManager.main.score += scoreIncrement;
        base.Die();
    }

    // Su OnDestroy così non devo metterlo in Die() e DamageBase()
    void OnDestroy()
    {
        LevelManager.main.enemiesAlive -= 1;
    }
}
