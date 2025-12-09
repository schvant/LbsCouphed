using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeckSwing : MonoBehaviour
{
    // Variables
    public Transform NeckPivot; // Seperate pivot point so collider rotates around base instead of center
    
    public float rotateSpeed;
    public float timer = 0;
    public float attackRate;

    public bool isAttacking = false;

    // Update is called once per frame
    void Update()
    {
        // Time between swings
        if (timer < attackRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            isAttacking = true;
            timer = 0;
        }

        // Rotates a collider (That was standing straight up first) down to detect if the player was hit
        if (isAttacking == true)
        {
            NeckPivot.localRotation = Quaternion.RotateTowards(NeckPivot.localRotation, Quaternion.Euler(0, 0, 90), rotateSpeed * Time.deltaTime);

            if (Quaternion.Angle(NeckPivot.localRotation, Quaternion.Euler(0, 0, 90)) < 1f)
            {
                isAttacking = false;
            }
        }
        else
        {
            // Rotates said collider back up in time for the next swing
            NeckPivot.localRotation = Quaternion.RotateTowards(NeckPivot.localRotation, Quaternion.Euler(0, 0, 0), rotateSpeed * Time.deltaTime);
        }
    }
}