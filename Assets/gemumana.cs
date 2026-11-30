using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class gemumana : MonoBehaviour
{
    public int point;
    public TextMeshProUGUI pointdisplay;

    public void addpoint()
    {
        point++;
        updatepoint();
    }

    void updatepoint()
    {
        pointdisplay.text = "point : " + point;
    }
  
}
