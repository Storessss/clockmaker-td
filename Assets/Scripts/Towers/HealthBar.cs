using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] RectTransform rt;

    float defaultWidth;
    float defaultHeight;
    Entity entity;

    void Start()
    {
        defaultWidth = rt.rect.width;
        defaultHeight = rt.rect.height;
        Transform entityTransform = transform.parent.transform.parent
        .transform.parent;
        entity = entityTransform.GetComponent<Entity>();
    }

    void UpdateHealthBar()
    {
        float newWidth = (float)entity.health / entity.maxHealth * defaultWidth;
        Debug.Log(entity.health / entity.maxHealth * defaultWidth);
        Debug.Log(entity.health.ToString() + " " + entity.maxHealth.ToString() + " " + defaultWidth.ToString());
        Debug.Log(defaultHeight);
        rt.sizeDelta = new Vector2(newWidth, defaultHeight);
    }

    void Update()
    {
        UpdateHealthBar();
    }
}
