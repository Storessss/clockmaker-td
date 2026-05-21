using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Entity : MonoBehaviour
{
    [Header("References")]
    [SerializeField] protected SpriteRenderer sr;
    [SerializeField] Material flashMaterial;
    [SerializeField] Material defaultMaterial;

    [Header("Attributes")]
    public int health = 100;
    [HideInInspector]
    public int maxHealth;

    protected void Start()
    {
        maxHealth = health;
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

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    IEnumerator StopFlash()
    {
        yield return new WaitForSeconds(0.05f);
        sr.material = defaultMaterial;
    }
}
