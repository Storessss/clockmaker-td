using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ScoreboardEntry : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject medal;
    [SerializeField] TextMeshProUGUI usernameText;
    [SerializeField] TextMeshProUGUI dateText;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] Sprite[] medalSprites;

    public void Init(int place, string username, DateTime date, int wave, int score)
    {
        Image medalImage = medal.GetComponent<Image>();
        if (place <= medalSprites.Length)
        {
            medalImage.sprite = medalSprites[place - 1];
        }
        else
        {
            medalImage.enabled = false;
        }
        usernameText.text = username;
        dateText.text = date.ToString("dd.MM.yyyy");
        waveText.text = wave.ToString();
        scoreText.text = score.ToString();
    }
}
