using System.Collections;
using System.IO;
using UnityEditor.Callbacks;
using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class ShootingEnemy : Enemy
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;

    [Header("Attributes")]
    [SerializeField] int damage = 10;
    [SerializeField] int bulletCount = 3;
    [SerializeField] float fireRate = 1.0f;
    [SerializeField] float delayTime = 2.0f;
    [SerializeField] float shootingCooldownTime = 3.0f;

    bool isStopped;

    new void Start()
    {
        base.Start();
        StartCoroutine(ShootingCooldown());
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
            Transform target = FindTarget();
            if (target != null)
            {    
                GameObject bullet = Instantiate(bulletPrefab, 
                transform.position, 
                Quaternion.identity
                );
                bullet.GetComponent<Bullet>().Init(target, damage, false);
            }
            yield return new WaitForSeconds(fireRate);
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
}
