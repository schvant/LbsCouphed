using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmågBomb : MonoBehaviour
{
    // Variables
    public Rigidbody2D myRigidbody;
    public GameObject AOE;
    public CircleCollider2D AOECollider;

    public float throwSpeedX;
    public float throwSpeedY;
    public float xSpeedOffset;
    public float timer = 0;
    public float delay = 1;
    public float deadZone;

    // Start is called before the first frame update
    void Start()
    {
        // Throw Angle
        float slowestThrowSpeedX = throwSpeedX - xSpeedOffset;
        float fastestThrowSpeedX = throwSpeedX + xSpeedOffset;
        myRigidbody.velocity = new Vector2(Random.Range(slowestThrowSpeedX, fastestThrowSpeedX), throwSpeedY);
    }
    
    // Update is called once per frame
    void Update()
    {
        // Delets when off screen
        if (transform.position.y < deadZone)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        // Enables AOE
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ground"))
        {
            AOE.SetActive(true);
        }

        // Checks if should go BOOM
        if (collision.gameObject.CompareTag("Ground"))
        {
            // Bomb lays on ground for 1 sec before exploding
            if (timer < delay)
            {
                timer += Time.deltaTime;
            }
            else
            {
                Destroy(gameObject);
                timer = 0;
            }
        }

        // KABOOM
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}