using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMov : MonoBehaviour
{
    // Variables
    public Rigidbody2D myRigidbody;
    
    private Vector2 movement;

    public float moveSpeed;
    public float jumpHeight;
    public float dashSpeed;
    public float dashTime = 0.2f;
    public float dashTimer;
    public float coolDownTime = 2.0f;
    public float coolDownTimer;

    public int facingDirection = 1;

    public bool isDashing = false;
    public bool canDash = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BasicMov();
        AdvancedMov();
    }

    // Basic movement (WASD)
    public void BasicMov()
    {
        // Acquires left + right movement
        if (!isDashing)
        {
            float input = Input.GetAxis("Horizontal");
            myRigidbody.velocity = new Vector2(input * moveSpeed, myRigidbody.velocity.y);  
        }

        // Know which way Player faces
        if (Input.GetKey(KeyCode.A))
        {
            facingDirection = -1;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            facingDirection = 1;
        }

        // JUMP
        if (Input.GetKey(KeyCode.W) && IsGrounded())
        {
            myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, jumpHeight);
        }
    }

    // Advanced movement
    public void AdvancedMov()
    {
        // Checks if can dash
        if (Input.GetKeyDown(KeyCode.E) && !isDashing && canDash)
        {
            isDashing = true;
            dashTimer = dashTime;
            coolDownTimer = coolDownTime;
        }

        // DashTime
        if (isDashing)
        {
            myRigidbody.velocity = new Vector2(facingDirection * dashSpeed, 0);
            dashTimer -= Time.deltaTime;
            if (dashTimer < 0)
            {
                isDashing = false;
                dashTimer = 0;
                canDash = false;
            }
        }
        
        // Cooldown between dash
        if (!canDash)
        {
            coolDownTimer -= Time.deltaTime;
            if (coolDownTimer < 0)
            {
                canDash = true;
                coolDownTimer = 0;
            }
        }
    }


    // Ground Check
    public float castDistance;
    public LayerMask groundLayer;
    public Vector2 boxSize;

    public bool IsGrounded()
    {
        // Raycast (I think)
        if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void OnDrawGizmos()
    {
        // See Raycast in Editor
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, boxSize);
    }
}