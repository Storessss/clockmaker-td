using System;
using System.Collections;
using UnityEngine;

public class ShootingEnemy : Enemy
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject shootingPoint;
    [SerializeField] Sprite shootSprite;

    [Header("Attributes")]
    [SerializeField] int damage = 10;
    [SerializeField] int bulletCount = 3;
    [SerializeField] float fireRate = 1.0f;
    [SerializeField] float delayTime = 2.0f;
    [SerializeField] float shootingCooldownTime = 3.0f;
    [SerializeField] int explosionBulletCount = 10;
    [SerializeField] int explosionBulletDamage = 5;

    bool isStopped;

    Sprite defaultSprite;

    new void Start()
    {
        base.Start();
        StartCoroutine(ShootingCooldown());
        defaultSprite = sr.sprite;
    }

    new void FixedUpdate()
    {
        base.FixedUpdate();
        if (isStopped)
        {
            // Ferma il movimento ereditato dalla classe base
            rb.linearVelocity = Vector2.zero;
        }
    }

    IEnumerator StopAndShoot()
    {
        isStopped = true;
        // Attesa iniziale
        yield return new WaitForSeconds(delayTime);
        // Spara X volte
        for (int i = 0; i < bulletCount; i++)
        {
            // Attesa tra proiettili
            yield return new WaitForSeconds(fireRate);
            // Trova bersaglio
            Transform target = FindTarget();
            // Se lo ha trovato
            if (target != null)
            {    
                // Animazione di un frame
                sr.sprite = shootSprite;
                SoundManager.main.PlaySound(attackSound);

                // Creazione proiettile
                GameObject bullet = Instantiate(
                    bulletPrefab, 
                    shootingPoint.transform.position, 
                    Quaternion.identity
                );
                bullet.GetComponent<Bullet>().Init(target, damage, false);
            }
            // Sprite torna l'originale
            yield return new WaitForSeconds(0.5f);
            sr.sprite = defaultSprite;
        }
        yield return new WaitForSeconds(delayTime);
        // Cooldown prima di sparare ancora
        StartCoroutine(ShootingCooldown());
        isStopped = false;
    }

    // Controlla quale torre è più vicina
    Transform FindTarget()
    {
        GameObject[] towers = GameObject.FindGameObjectsWithTag("Tower");
        if (towers.Length <= 0)
        {
            return null;
        }
        float minDistance = Mathf.Infinity;
        GameObject closestTower = towers[0];
        foreach (GameObject tower in towers)
        {
            float distance = Vector2.Distance(transform.position, 
            tower.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTower = tower;
            }
        }
        return closestTower.transform;
    }

    IEnumerator ShootingCooldown()
    {
        yield return new WaitForSeconds(shootingCooldownTime);
        StartCoroutine(StopAndShoot());
    }

    protected override void Die()
    {
        Explode();
        base.Die();
    }

    void Explode()
    {
        // Chiesto all'IA di pulire questo codice
        // Copiato e sistemato un po' 
        for (int i = 0; i < explosionBulletCount; i++)
        {
            // Cerchio di proiettili
            float angle = i * 360f / explosionBulletCount * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle), 
                Mathf.Sin(angle));

            GameObject bullet = Instantiate(
                bulletPrefab, 
                shootingPoint.transform.position, 
                Quaternion.identity);
            // Non passa bersaglio ma direzione direttamente
            bullet.GetComponent<Bullet>().Init(
                null, 
                explosionBulletDamage, 
                false, 
                direction);
        }
        SoundManager.main.PlaySound(SoundManager.SoundEffect.EnemyExplode);
    }
}
