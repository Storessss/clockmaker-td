using UnityEngine;

public class Cannon : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] float rotationSpeed = 0.5f;

    Transform target;

    void Update()
    {
        target = transform.parent.GetComponent<ShootingTower>().target;
        if (target != null)
        {    
            float angle = Mathf.Atan2(
                target.position.y - transform.position.y, 
            target.position.x - transform.position.x
            ) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, 
                targetRotation, 
                // Serve deltaTime
                rotationSpeed * Time.deltaTime
                );
        }
        else
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, 
                Quaternion.Euler(new Vector3(0f, 0f, 0f)), 
                rotationSpeed * Time.deltaTime
                );
        }
    }
}
