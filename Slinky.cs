using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slinky : MonoBehaviour
{
    // Variables
    public float moveSpeed;
    public float deadZone;

    // Update is called once per frame
    void Update()
    {
        // Moves slinky left
        transform.position += (Vector3.left * moveSpeed) * Time.deltaTime;

        // Deletes when off screen
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Deletes when hits player
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}