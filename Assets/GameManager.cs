using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int Score;
    public TextMeshProUGUI scoreDisplay;

    public void AddScore()
    {
        Score++;
        UpdateScore();
    }

    public void UpdateScore()
    {
        scoreDisplay.text = "Score : " + Score;
    }
}
