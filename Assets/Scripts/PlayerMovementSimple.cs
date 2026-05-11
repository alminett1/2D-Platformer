using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Simple 2D Platformer movement script
//Left/right with A/D or Arrow Keys
//Jump when grounded (space Key)
//Add to the player. Assign Ground Check and Ground Layer in the inspector

[RequireComponent(typeof(Rigidbody2D))]

public class PlayerMovementSimple : MonoBehaviour
{
    //Declare the rigidbody2D
    private Rigidbody2D rb;

    //Movement Variable 
    [Header("Move")]
    public float moveSpeed = 7f;

    //Jump Variable
    [Header("Jump")]
    public float jumpForce = 12f;
  

    //Ground Check Variables
    [Header("Ground Check")]
    public Transform groundCheck; //tiny, empty shape at the feet
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer; //Set to ground layer in the inspector

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Horizontal movement
        float InputX = Input.GetAxisRaw("Horizontal"); // -1, 0, 1
        rb.velocity = new Vector2 (InputX * moveSpeed, rb.velocity.y);

        //Jumping
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
    //Draw a small Ground Check Circle in Scene View
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        
    }

}

