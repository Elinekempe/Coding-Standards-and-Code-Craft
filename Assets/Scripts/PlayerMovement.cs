using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce = 7f; // Jump force value to control jump height
    protected Rigidbody2D rb;
    
    private bool isGrounded = false; // Track if player is on ground

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * speed, rb.linearVelocity.y);

        // Only jump when grounded and space is pressed
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            // rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed * 0.8f);
            // Alternative approach using AddForce:
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
    
    // Detect when player enters collision with Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    
    // Detect when player leaves collision with Ground
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}