using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyPipe : MonoBehaviour
{
    public float deathZone;
    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= deathZone)
        {
            Destroy(gameObject);
        }
    }
}
