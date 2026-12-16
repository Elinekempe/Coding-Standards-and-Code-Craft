using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private const float GroundNormalThreshold = 0.5f;
    private const float WallNormalThreshold = 0.99f;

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
    private bool hasWallJumpedSinceGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void Update()
    {
        float horizontalInput = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            horizontalInput -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            horizontalInput += 1f;
        if (wallJumping)
        {
            wallJumpTimer -= Time.deltaTime;
            if (wallJumpTimer <= 0f)
            {
                wallJumping = false;
            }
        }

        if (!wallJumping)
        {
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }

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
        else if (extraJumpsAvailable > 0 && !isGrounded && !isOnWall && !hasWallJumpedSinceGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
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
        hasWallJumpedSinceGrounded = true;
    }

    // Detect when player enters collision with Ground or Wall
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (wallJumping)
            return;

        if (collision.gameObject.CompareTag("Ground"))
        {
            UpdateContactState(collision);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!wallJumping && collision.gameObject.CompareTag("Ground"))
        {
            UpdateContactState(collision);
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

    private void UpdateContactState(Collision2D collision)
    {
        bool hasGroundContact = false;
        bool hasWallContact = false;
        Vector2 groundNormal = Vector2.zero;
        Vector2 wallNormal = Vector2.zero;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;
            if (normal.y > GroundNormalThreshold)
            {
                hasGroundContact = true;
                groundNormal = normal;
            }
            else if (Mathf.Abs(normal.x) > WallNormalThreshold)
            {
                hasWallContact = true;
                wallNormal = normal;
            }
        }

        if (hasGroundContact)
        {
            isGrounded = true;
            isOnWall = false;
            hasWallJumpedSinceGrounded = false;
            wallDirectionX = groundNormal.x;
            wallDirectionY = groundNormal.y;
        }
        else if (hasWallContact)
        {
            isOnWall = true;
            wallDirectionX = wallNormal.x;
            wallDirectionY = wallNormal.y;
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
