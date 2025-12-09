using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlinkySpawner : MonoBehaviour
{
    // Variables
    public GameObject Slinky;

    public float timer = 0;
    public float spawnRate = 1;

    // Update is called once per frame
    void Update()
    {
        // Time between slinky shots
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnSlinky();
            timer = 0;
        }
    }

    void SpawnSlinky()
    {
        // Generates slinky
        Instantiate(Slinky, new Vector3(transform.position.x, transform.position.y, 0), transform.rotation);
    }
}
