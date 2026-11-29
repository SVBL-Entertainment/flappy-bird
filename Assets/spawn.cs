using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawn : MonoBehaviour
{
    public GameObject pip;
    public float spawntimer;
    public float currentspawntimer;
  
    // Update is called once per frame
    void Update()
    {
        currentspawntimer += Time.deltaTime;
        if (currentspawntimer >= spawntimer)
        {
            Instantiate(pip, new Vector2(transform.position.x, Random.Range(1f, 2.81f)), transform.rotation);
            currentspawntimer = 0f;  
        }
        
    }
}
