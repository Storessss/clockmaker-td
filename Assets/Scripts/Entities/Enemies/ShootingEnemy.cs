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
            rb.linearVelocity = Vector2.zero;
        }
    }

    IEnumerator StopAndShoot()
    {
        isStopped = true;
        yield return new WaitForSeconds(delayTime);
        for (int i = 0; i < bulletCount; i++)
        {
            yield return new WaitForSeconds(fireRate);
            Transform target = FindTarget();
            if (target != null)
            {    
                sr.sprite = shootSprite;
                SoundManager.main.PlaySound(attackSound);

                GameObject bullet = Instantiate(
                    bulletPrefab, 
                    shootingPoint.transform.position, 
                    Quaternion.identity
                );
                bullet.GetComponent<Bullet>().Init(target, damage, false);
            }
            yield return new WaitForSeconds(0.5f);
            sr.sprite = defaultSprite;
        }
        yield return new WaitForSeconds(delayTime);
        StartCoroutine(ShootingCooldown());
        isStopped = false;
    }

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
            float angle = i * 360f / explosionBulletCount * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle), 
                Mathf.Sin(angle));

            GameObject bullet = Instantiate(
                bulletPrefab, 
                shootingPoint.transform.position, 
                Quaternion.identity);
            bullet.GetComponent<Bullet>().Init(
                null, 
                explosionBulletDamage, 
                false, 
                direction);
        }
        SoundManager.main.PlaySound(SoundManager.SoundEffect.EnemyExplode);
    }
}
