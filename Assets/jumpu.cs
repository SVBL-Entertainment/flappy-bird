using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpu : MonoBehaviour
{
    public Rigidbody2D putabody;
    public float jumppowa = 5f;
    public KeyCode jumpbut = KeyCode.Space;
    // Start is called before the first frame update
    void Start()
    {
        putabody = GetComponent<Rigidbody2D>();

        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(jumpbut))
        {
            Jump();
        }
        
    }
    void Jump()
    {
        putabody.velocity = Vector2.up * jumppowa;
    }
}
