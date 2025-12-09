using UnityEngine;

public class LazerSpawn : MonoBehaviour
{

    public float timer;
    public GameObject lazer;



    void start()
    {
        timer = 0;
    }


    // Update is called once per frame
    void Update()
    {

        timer = timer + Time.deltaTime;
        //how long till a lazer spawns
        if (timer > 5)
        {
            timer = 0;
            Instantiate(lazer, transform.position, transform.rotation);
        }

    }
}
