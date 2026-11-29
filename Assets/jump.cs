using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jump : MonoBehaviour
{

    // Start is called before the first frame update
    public Rigidbody2D rigidbody2D; 
    public float jumpforce;
    public KeyCode jumpkey = KeyCode.Space;
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(jumpkey))
        {
            Jump();
        }
    }
    void Jump()
    {
        rigidbody2D.velocity = Vector2.up * jumpforce;
    }
}
