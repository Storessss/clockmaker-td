using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShootingTower : Tower
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject shootingPoint;

    [HideInInspector] public Transform target;
    bool isShooting;

    void FindTarget()
    {
        RaycastHit2D[] hits = RangeRaycast();
        if (hits.Length > 0)
        {
            target = hits[0].transform;
        }
    }

    bool TargetInRange()
    {
        RaycastHit2D[] hits = RangeRaycast();
        for (int i = 0; i < hits.Length; i++)
        {
            if (target.transform == hits[i].transform)
            {
                return true;
            }
        }
        return false;
    }

    RaycastHit2D[] RangeRaycast()
    {
        return Physics2D.CircleCastAll(
            transform.position, 
            range, 
            (Vector2)transform.position, 
            0f, 
            enemyMask);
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
            if (TargetInRange())
            {
                StartCoroutine(Shoot());
            }
            else
            {
                target = null;
            }
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        yield return new WaitForSeconds(fireRate);
        GameObject bullet = Instantiate(
            bulletPrefab, 
            shootingPoint.transform.position, 
            Quaternion.identity
        );
        bullet.GetComponent<Bullet>().Init(target, damage);
        isShooting = false;
    }
}
