using System.Collections;
using UnityEngine;

public class ShootingTower : Tower
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;

    Transform target;

    void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            transform.position, 
            range, 
            (Vector2)transform.position, 
            0f, 
            enemyMask);
        if (hits.Length > 0)
        {
            target = hits[0].transform;
        }
    }

    new void Update()
    {
        base.Update();

        if (target == null)
        {
            FindTarget();
            Shoot();
        }
    }

    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(fireRate);
        GameObject bullet = Instantiate(bulletPrefab);
        bullet.GetComponent<Bullet>.SetTarget(target);
        if (target != null)
        {
            Shoot();
        }
    }
}
