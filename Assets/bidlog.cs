using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;

public class bidlog : MonoBehaviour
{
    public gemumana gemumana;

    private void Start()
    {
        gemumana = GameObject.FindGameObjectWithTag("gemumana").GetComponent<gemumana>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("pip"))
        {
            Destroy(gameObject);
        }
        if (collision.CompareTag("point"))
        {
            gemumana.addpoint();
        }
    }
}
