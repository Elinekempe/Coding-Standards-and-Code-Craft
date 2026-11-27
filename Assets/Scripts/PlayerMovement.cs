using System;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public float speed;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float wallJumpForce = 15f;
    [SerializeField] private float maxGroundSpeed = 10f; // Maximum allowed speed on ground
    protected Rigidbody2D rb;
    private AudioManager audioManager; // Verwijzing naar AudioManager zoals in CoinCollector

    private bool isGrounded = false;
    private bool isOnWall = false;
    [SerializeField] private float wallDirectionX = 0f;
    [SerializeField] private float wallDirectionY = 0f;

    [SerializeField] private int extraJumpsAvailable = 0;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.15f;
    private float coyoteTimer = 0f;
    private float jumpBufferTimer = 0f;

    private bool wallJumping = false;
    private float wallJumpTime = 0.2f;
    private float wallJumpTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioManager = FindAnyObjectByType<AudioManager>();

    }

    private void Update()
    {
       float horizontalInput = 0f;
if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontalInput -= 1f;
if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontalInput += 1f;
        Debug.Log($"Horizontal={horizontalInput:F2}, A={Input.GetKey(KeyCode.A)}, Left={Input.GetKey(KeyCode.LeftArrow)}");
        // Prevent horizontal movement for a short time after wall jump

        if(Mathf.Abs(horizontalInput) < 0.01f && Mathf.Abs(rb.linearVelocity.x) > 0.05f)
        Debug.Log("Raw Horizontal=" + Input.GetAxisRaw("Horizontal") + 
        " | Joysticks=" + string.Join(", ", Input.GetJoystickNames()));
        if (wallJumping)
        {
            wallJumpTimer -= Time.deltaTime;
            if (wallJumpTimer <= 0f)
            {
                wallJumping = false;
            }
        }

        // Normal movement - always allow horizontal input unless wall jumping
        if (!wallJumping)
        {
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }

        // Clamp velocity when on ground
        if (isGrounded)
        {
            float clampedX = Mathf.Clamp(rb.linearVelocity.x, -maxGroundSpeed, maxGroundSpeed);
            rb.linearVelocity = new Vector2(clampedX, rb.linearVelocity.y);
        }

        coyoteTimer = isGrounded ? coyoteTime : Mathf.Max(0f, coyoteTimer - Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.deltaTime);
        }

        ExecuteJump();
    }

    private void ExecuteJump()
    {
        if (jumpBufferTimer <= 0f)
            return;

        bool onRamp = IsOnRamp();
        float velocityThreshold = 1f;
        float jumpImpulse = (onRamp && rb.linearVelocity.magnitude > velocityThreshold) ? 2f : jumpForce;

        if (isOnWall && !isGrounded && Mathf.Abs(wallDirectionX) > 0.99f)
        {
            InitiateWallJump();
            jumpBufferTimer = 0f;
        }
        else if (isGrounded || coyoteTimer > 0f)
        {
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
        }
        else if (extraJumpsAvailable > 0 && !isGrounded && !isOnWall)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            extraJumpsAvailable--;
            jumpBufferTimer = 0f;
        }
    }

    // Initiate wall jump by applying immediate impulse force away from wall
    private void InitiateWallJump()
    {
        // Reset velocity for consistent wall jump
        rb.linearVelocity = Vector2.zero;

        // Calculate direction: away from wall and up
        Vector2 wallJumpDirection = new Vector2(Mathf.Sign(wallDirectionX), 1).normalized;
        rb.AddForce(wallJumpDirection * wallJumpForce, ForceMode2D.Impulse);

        wallJumping = true;
        wallJumpTimer = wallJumpTime;
        isOnWall = false;
    }

    // Detect when player enters collision with Ground or Wall
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            Debug.Log("Player hit by spike!");
            // Handle player damage here (e.g., take damage, respawn, etc.)
        }
        if (wallJumping)
            return; // Prevent wall re-detection during wall jump

        if (collision.gameObject.CompareTag("Ground"))
        {
            CheckWallCollision(collision);
        }
    }

    // Detect when player leaves collision with Ground or Wall
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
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

        if (Mathf.Abs(wallDirectionX) < 0.99f && Mathf.Abs(wallDirectionY) > 0.5f)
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

    // Returns true if the player is on a ramp (based on wallDirectionX/Y)
    private bool IsOnRamp()
    {
        if (!isGrounded) return false;
        float absWallY = Mathf.Abs(wallDirectionY);
        float absWallX = Mathf.Abs(wallDirectionX);
        return (absWallY >= 0.13f && absWallY <= 0.98f) || (absWallX >= 0.13f && absWallX <= 0.98f);
    }

    public void GiveExtraJump()
    {
        extraJumpsAvailable++;
    }

    public void ResetExtraJumps()
    {
        extraJumpsAvailable = 0;
    }
    public GameOverScreen gameOverScreen;

    public void GameOver()
    {
        if (gameOverScreen != null)
            gameOverScreen.Setup();
        // Death sound afspelen via AudioManager (net zoals in CoinCollector)
        if (audioManager != null && audioManager.death != null) // Zorg dat je een 'death' AudioClip hebt in AudioManager
        {
            audioManager.PlaySFX(audioManager.death);
        }
        else
            Debug.LogError("gameOverScreen is niet gekoppeld in de Inspector!");
    }

}
