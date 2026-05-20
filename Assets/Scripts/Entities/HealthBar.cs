using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] RectTransform rt;
    [SerializeField] GameObject EntityGameObject;

    float defaultWidth;
    float defaultHeight;
    Entity entity;

    void Start()
    {
        defaultWidth = rt.rect.width;
        defaultHeight = rt.rect.height;
        entity = EntityGameObject.GetComponent<Entity>();
    }

    void UpdateHealthBar()
    {
        float newWidth = (float)entity.health / entity.maxHealth * defaultWidth;
        rt.sizeDelta = new Vector2(newWidth, defaultHeight);
    }

    void Update()
    {
        UpdateHealthBar();
    }
}
