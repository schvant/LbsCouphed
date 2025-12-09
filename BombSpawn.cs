using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombSpawn : MonoBehaviour
{
    // Variables
    public GameObject Bomb;

    public float timer = 0;
    public float spawnRate = 1;

    // Update is called once per frame
    void Update()
    {
        // Time between bomb throws
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnBomb();
            timer = 0;
        }
    }

    void SpawnBomb()
    {
        // Generates bomb
        Instantiate(Bomb, new Vector3(transform.position.x, transform.position.y, 0), transform.rotation);
    }
}
