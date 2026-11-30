using System.Collections;
using System.Collections.Generic;
using System.IO.Pipes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class birblogic : MonoBehaviour
{
    public gameManager gamemanager;
    void Start()
    {
        gamemanager = GameObject.FindGameObjectWithTag("Game Manager").GetComponent<gameManager>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("pipe"))
        {
            Destroy(gameObject);
        }
        if (collision.CompareTag("score"))
        {
            gamemanager.AddScore();
        }
    }
}
