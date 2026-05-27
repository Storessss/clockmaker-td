using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class ShockwaveTower : Tower
{
    [Header("References")]
    [SerializeField] GameObject shockwaveParticlesPrefab;
    [SerializeField] Sprite attackSprite;

    bool isAttacking;
    Sprite defaultSprite;

    new void Start()
    {
        base.Start();
        defaultSprite = sr.sprite;
    }

    bool TargetInRange()
    {
        RaycastHit2D[] hits = RangeRaycast();
        if (hits.Length > 0)
        {
            return true;
        }
        return false;
    }

    new void Update()
    {
        base.Update();
        if (TargetInRange() && !isAttacking)
        {
            StartCoroutine(Shockwave());
        }
    }

    IEnumerator Shockwave()
    {
        isAttacking = true;
        yield return new WaitForSeconds(fireRate);
        sr.sprite = attackSprite;
        DamageEnemies();
        Instantiate(
            shockwaveParticlesPrefab, 
            transform.position, 
            Quaternion.identity);
        SoundManager.main.PlaySound(attackSound);
        isAttacking = false;
        yield return new WaitForSeconds(0.5f);
        sr.sprite = defaultSprite;
    }

    // Danneggia tutti i nemici nel raggio
    void DamageEnemies()
    {
        RaycastHit2D[] hits = RangeRaycast();
        for (int i = 0; i < hits.Length; i++)
        {
            hits[i].transform.GetComponent<Enemy>().TakeDamage(damage);
        }
    }
}
