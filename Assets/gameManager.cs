using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class gameManager : MonoBehaviour
{
    public int Score;
    public TextMeshProUGUI ScoreDisplay;

    public void AddScore()
    {
        Score++;
        UpdateScore();
    }
    public void UpdateScore()
    {
        ScoreDisplay.text = "Score: " + Score;
    }
}
