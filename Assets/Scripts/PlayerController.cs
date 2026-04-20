using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool isGrounded = false;

    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    public AudioClip itemSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GameController.instance != null && GameController.instance.gameOver)
            return;

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameController.instance != null && GameController.instance.gameOver)
            return;

        if (other.CompareTag("Obstacle"))
        {
            GameController.instance.TakeDamage();

            if (audioSource != null && hitSound != null)
            {
                audioSource.PlayOneShot(hitSound);
            }

            Destroy(other.gameObject);
        }

        if (other.CompareTag("Item"))
        {
            GameController.instance.AddScore();

            if (audioSource != null && itemSound != null)
            {
                audioSource.PlayOneShot(itemSound);
            }

            Destroy(other.gameObject);
        }
    }
}