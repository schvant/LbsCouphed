using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Legattack : MonoBehaviour
{
    // Variables
    public float timer = 0;
    public float delay;
    public float upTo;
    public float downTo;
    public float speed;
    public float leftTo;
    public float rightTo;

    public bool legAttackActive = false;
    public bool hasGoneLeft = false;
    public bool startTimer = true;
    
    // Update is called once per frame
    void Update()
    {
        // Time between leg attacks
        if (timer < delay && startTimer == true)
        {
            timer += Time.deltaTime;
        }
        else
        {
            legAttackActive = true;
            timer = 0;
            startTimer = false;
        }
        
        // Moves Småg up, then left, then right, then down
        if (legAttackActive)
        {
            if (!hasGoneLeft && transform.position.y < upTo)
            {
                transform.position += (Vector3.up * speed) * Time.deltaTime;
            }
            else if (!hasGoneLeft && transform.position.x > leftTo)
            {
                transform.position += (Vector3.left * speed) * Time.deltaTime;
            }
            else
            {
                hasGoneLeft = true;
            }

            if (hasGoneLeft && transform.position.x < rightTo)
            {
                transform.position += (Vector3.right * speed) * Time.deltaTime;
            }
            else if (hasGoneLeft && transform.position.y > downTo)
            {
                transform.position += (Vector3.down * speed) * Time.deltaTime;
            }
            else if (legAttackActive && transform.position.y <= downTo && transform.position.x >= rightTo)
            {
                hasGoneLeft = false;
                legAttackActive = false;
                startTimer = true;
            }
        }
    }
}
