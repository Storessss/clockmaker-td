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

    [SerializeField] SoundManager.SoundEffect hitSound;
    [SerializeField] SoundManager.SoundEffect deathSound;
    [SerializeField] protected SoundManager.SoundEffect attackSound;

    protected void Start()
    {
        maxHealth = health;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        sr.material = flashMaterial;
        StartCoroutine(StopFlash());
        SoundManager.main.PlaySound(hitSound);
        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        SoundManager.main.PlaySound(deathSound);
        Destroy(gameObject);
    }

    IEnumerator StopFlash()
    {
        yield return new WaitForSeconds(0.05f);
        sr.material = defaultMaterial;
    }
}
