using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject pipe;
    public float spawnTimer = 2;
    public float currentSpawnTimer = 0;
    void Update()
    {
        currentSpawnTimer += Time.deltaTime;
        if(currentSpawnTimer >= spawnTimer)
        {
            Instantiate(pipe, new Vector2(transform.position.x , Random.Range(-2.5f, 2.5f)), transform.rotation);
            currentSpawnTimer = 0f;
        }
    }
}
