using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kys : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= -10f)
        {
            Destroy(gameObject);
        }
    }
}
