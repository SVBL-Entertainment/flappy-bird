using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jump : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody2D rigidbody2D;
    public float jumpForce = 30f;
    public KeyCode jumpKey = KeyCode.Space;
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(jumpKey))
        {
            Debug.Log("space pressed");
            Jump();
        }
    }

    void Jump()
    {
        rigidbody2D.velocity = Vector2.up * jumpForce;
    }
}
