using UnityEngine;

public class Cogwheel : MonoBehaviour
{
    public float timeTillDeleted = 0;
    public float cogwheelSpeed;

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * cogwheelSpeed * Time.deltaTime);

        timeTillDeleted = timeTillDeleted + Time.deltaTime;

        if (timeTillDeleted > 5)
        {
            timeTillDeleted = 0;
            Destroy(gameObject);
        }
    }
}
