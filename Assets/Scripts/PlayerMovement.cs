using System;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public float speed;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float wallJumpForce = 15f;
    protected Rigidbody2D rb;

    private bool isGrounded = false;
    private bool isOnWall = false;
    [SerializeField] private float wallDirectionX = 0f;
    [SerializeField] private float wallDirectionY = 0f;

    [SerializeField] private int extraJumpsAvailable = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        // Normal movement - always allow horizontal input
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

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
            else if (extraJumpsAvailable > 0 && !isGrounded && !isOnWall)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

                // Use extra jump when in the air
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                extraJumpsAvailable--;
            }
        }
    }

    // Initiate wall jump by applying immediate impulse force
    private void InitiateWallJump()
    {
        // Zero horizontal velocity first for consistent wall jump
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.x);

        // Apply both vertical and horizontal forces for the wall jump
        Vector2 wallJumpDirection = new Vector2(wallDirectionX * wallJumpForce, jumpForce);
        rb.AddForce(wallJumpDirection, ForceMode2D.Impulse);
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
            isGrounded = true;
        }
        else
        {
            // Player is on the side of the wall
            isOnWall = true;
        }
    }

    public void GiveExtraJump()
    {
        extraJumpsAvailable++;
    }
}