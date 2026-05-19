using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RightHudPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TowerData[] data;
    [SerializeField] GameObject towerButtonPrefab;

    [Header("Bottom Right Panel Text")]
    [SerializeField] TextMeshProUGUI towerNameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI costText;
    [SerializeField] TextMeshProUGUI damageText;
    [SerializeField] TextMeshProUGUI fireRateText;
    [SerializeField] TextMeshProUGUI rangeText;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI typeText;


    void Start()
    {
        InitTowerButtons();
    }

    void InitTowerButtons()
    {
        for (int i = 0; i < data.Length; i++)
        {
            GameObject towerButton = Instantiate(towerButtonPrefab, transform);
            towerButton.GetComponent<Image>().sprite = data[i].image;
            towerButton.GetComponent<TowerButton>().SetTowerType(data[i]);
        }
    }

    public void SetDescription(TowerData data)
    {
        towerNameText.text = data.towerName;
        descriptionText.text = data.description;
        costText.text = data.cost.ToString();
        damageText.text = data.damage.ToString();
        fireRateText.text = data.fireRate.ToString();
        rangeText.text = data.range.ToString();
        healthText.text = data.health.ToString();
        typeText.text = data.type;
    }
}
