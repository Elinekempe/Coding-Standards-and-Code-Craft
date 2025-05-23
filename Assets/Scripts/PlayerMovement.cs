using System;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce = 7f; // Jump force value to control jump height
    [SerializeField] private float wallJumpDuration = 0.5f; // Duration of wall jump effect
    [SerializeField] private float wallJumpForce = 5f; // Force applied when wall jumping
    protected Rigidbody2D rb;

    private bool isGrounded = false; // Track if player is on ground
    private bool isOnWall = false; // Track if player is on wall
    private bool isWallJumping = false; // Track if player is currently wall jumping
    private float wallJumpTimer = 0f; // Timer for wall jump duration
    [SerializeField] private float wallDirectionX = 0f; // Direction of wall relative to player
    [SerializeField] private float wallDirectionY = 0f; // Direction of wall relative to player

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        // Handle wall jump timer and movement
        if (isWallJumping)
        {
            wallJumpTimer -= Time.deltaTime;

            // During wall jump, push player away from wall
            rb.linearVelocity = new Vector2(wallDirectionX * wallJumpForce, rb.linearVelocity.y);

            // End wall jump state after timer expires
            if (wallJumpTimer <= 0f)
            {
                isWallJumping = false;
            }
        }
        else
        {
            // Normal movement when not wall jumping
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }

        // Handle jumping
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            if (isOnWall && Mathf.Abs(wallDirectionX) > 0.5f && !isGrounded) // On wall side (not top)
            {
                InitiateWallJump();
            }
            else if (isGrounded)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            else if (isOnWall && isGrounded)
            {
                // If on wall and grounded, allow jumping
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }

    // Initiate wall jump pushing away from wall
    private void InitiateWallJump()
    {
        isWallJumping = true;
        wallJumpTimer = wallJumpDuration;

        // Apply vertical force for the jump
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    // Detect when player enters collision with Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            CheckWallCollision(collision);
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            CheckWallCollision(collision);
        }
    }

    // Detect when player leaves collision with Ground
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnWall = false;
            isGrounded = false;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            isOnWall = false;
            isGrounded = false;
        }
    }

    private void CheckWallCollision(Collision2D collision)
    {
        // Get collision contact point for accurate direction detection with tilemaps
        ContactPoint2D[] contacts = new ContactPoint2D[1];
        collision.GetContacts(contacts);

        // Normal points away from the surface
        Vector2 normal = contacts[0].normal;

        // Store wall direction for wall jumping
        wallDirectionX = normal.x;
        wallDirectionY = normal.y;

        if (Mathf.Abs(wallDirectionX) < 0.9f && Mathf.Abs(wallDirectionY) > 0.5f)
        {
            // Player is on top of the wall
            isOnWall = false;
            isGrounded = true; // Set grounded to true if on top of wall
        }
        else
        {
            // Player is on the side of the wall
            isOnWall = true;
        }
    }


}