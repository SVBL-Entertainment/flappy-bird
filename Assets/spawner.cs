using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject pipe;
    public float spawnTimer;
    public float currentSpawnTimer;
    void Update()
    {
        currentSpawnTimer += Time.deltaTime;
        if (currentSpawnTimer >= spawnTimer)
        {
            Instantiate(pipe, new Vector2(transform.position.x, Random.Range(-3.5f, 3.5f)), transform.rotation);
            currentSpawnTimer = 0f;
        }
    }
}
