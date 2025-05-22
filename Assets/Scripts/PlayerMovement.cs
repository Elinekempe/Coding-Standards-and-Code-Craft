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

        if (Input.GetKey(KeyCode.Space))
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed);
    }
}