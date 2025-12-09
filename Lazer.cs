                    using UnityEngine;

public class Lazer : MonoBehaviour
{
    public float timeTillDeleted = 0;
    public float projectilSpeed;
    

    // Update is called once per frame
    void Update()
    {
      //moves the lazer
       transform.position = transform.position + (Vector3.left * projectilSpeed * Time.deltaTime);
       
        timeTillDeleted = timeTillDeleted + Time.deltaTime;

        if (timeTillDeleted > 3)
        {
            timeTillDeleted = 0;
            Destroy(gameObject);
        }

    }
}
