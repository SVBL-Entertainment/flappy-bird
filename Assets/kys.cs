using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kys : MonoBehaviour
{
   
    // Update is called once per frame
    void Update()
    {
        if(transform.position.x <= -11f)
        {
            Destroy(gameObject);
        }
        
    }
}
