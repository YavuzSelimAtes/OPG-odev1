using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.UI;

public class ScoreBar : MonoBehaviour
{
    public static ScoreBar Instance { get; private set; }
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI comboText;
    float currentScore = 0f;
    float comboDuration = 2f;
    float comboTimer = 0f;
    float comboCount = 0f;
     void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        updateScoreText();
        comboText.text = "";
    }

    public void addScore(float score)
    {
        if(comboTimer == 0f) comboTimer = Time.time ;
        else if(Time.time - comboTimer <= comboDuration)
        {
            comboCount++;
        }
        else
        {
            comboCount = 0f;
        }

        comboTimer = Time.time;
        currentScore += score + score * comboCount;
        updateScoreText();
    }

    void updateScoreText()
    {
        scoreText.text = currentScore.ToString();
        if(comboCount > 0)
        {
            comboText.gameObject.SetActive(true);
            comboText.text = (comboCount + 1).ToString() + "x";
        }
        else
        {
            comboText.text = "";
        }
    }
}
