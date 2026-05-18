using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float destroyTime = 5f;

    Transform target;
    int damage;
    Vector2 direction;

    void FixedUpdate()
    {
        if (target == null)
        {
            StartCoroutine(DestroyBullet());
        }
        else
        {
            direction = (target.position - transform.position).normalized;

            RotateTowardsTarget();
        }
        if (direction == Vector2.zero)
        {
            direction = Vector2.up;
        }
        rb.linearVelocity = direction * moveSpeed;
    }

    public void Init(Transform target, int damage)
    {
        this.target = target;
        this.damage = damage;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // if (collision.transform == target)
        // {
            if (collision.CompareTag("Enemy"))
            {
                collision.GetComponent<Enemy>().TakeDamage(damage);
                Destroy(gameObject);
            }
        // }
    }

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
        Destroy(gameObject);
    }
}
