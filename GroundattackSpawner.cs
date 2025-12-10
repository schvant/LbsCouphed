using UnityEngine;

public class GroundattackSpawner : MonoBehaviour
{
    public float timer;
    public GameObject cogWheel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer = timer + Time.deltaTime;

        if (timer > 5)
        {
            Instantiate(cogWheel, transform.position, transform.rotation);
            if (timer > 10)
            {
                timer = 0;
            }
        }

    }
}
