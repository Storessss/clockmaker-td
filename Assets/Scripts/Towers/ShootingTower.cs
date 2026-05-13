using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShootingTower : Tower
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;

    Transform target;
    bool isShooting;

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
        }
        else if (!isShooting)
        {
            StartCoroutine(Shoot());
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        yield return new WaitForSeconds(fireRate);
        GameObject bullet = Instantiate(
            bulletPrefab, 
            transform.position, 
            Quaternion.identity
        );
        bullet.GetComponent<Bullet>().Init(target, damage);
        isShooting = false;
    }
}
