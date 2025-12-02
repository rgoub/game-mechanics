using UnityEngine;

public class Move : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    public KeyCode left;
    public KeyCode right;
    public KeyCode jump;
    public KeyCode attack;

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Horizontal movement
        float moveX = 0f;
        if (Input.GetKey(left)) moveX = -1f;
        if (Input.GetKey(right)) moveX = 1f;

        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        // Flip sprite
        if (moveX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
        }
            

        // Jump
        if (Input.GetKeyDown(jump) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Update Animator
        anim.SetBool("isRunning", moveX != 0);
    }

    // Pick up Gem
    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerCombat playerCombat = GetComponent<PlayerCombat>();

        if (collision.gameObject.CompareTag("Gem"))
        {
            Debug.Log("Pick up gem!");

            //power up player
            playerCombat.poweredUp = true;

            //remove gem after pickup
            Destroy(collision.gameObject);
        }
    }
}
