using System;
using UnityEngine;

// Moves the player forward automatically, handles jumping, and reports death or reaching the finish.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    // Raised when the player touches a Hazard.
    // Static events so GameManager and UI can react without holding a reference to the player
    public static event Action Died;

    // Raised when the player reaches the Finish trigger.
    public static event Action Finished;

    [SerializeField] float speed = 8f;
    [SerializeField] float jumpForce = 12f;
    [SerializeField] LayerMask groundLayer;
    [Tooltip("Optional. Spawned where the player dies.")]
    [SerializeField] ParticleSystem deathEffect;

    Rigidbody2D rb;
    SpriteRenderer sprite;
    Vector2 boxSize;
    Vector2 boxOffset;
    bool jumpHeld;
    bool stopped;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        // Without this the cube tips over on block edges and gets stuck
        rb.freezeRotation = true;
        // Slightly smaller than the collider so the ground check doesn't start inside the floor
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        boxSize = box.size * 0.95f;
        // The collider may be offset to fit the sprite's feet, so the ground check must use the same center
        boxOffset = box.offset;
    }

    void Update()
    {
        // Holding keeps jumping on every landing, like Geometry Dash
        jumpHeld = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
    }

    void FixedUpdate()
    {
        if (stopped)
        {
            return;
        }

        float yVelocity = rb.linearVelocity.y;
        if (jumpHeld && IsGrounded())
        {
            // Jump against gravity so it still works upside down after a portal
            yVelocity = jumpForce * Mathf.Sign(rb.gravityScale);
        }

        rb.linearVelocity = new Vector2(speed, yVelocity);
    }

    bool IsGrounded()
    {
        // "Down" is whichever way gravity currently pulls
        Vector2 down = rb.gravityScale > 0 ? Vector2.down : Vector2.up;
        Vector2 center = (Vector2)transform.position + boxOffset;
        return Physics2D.BoxCast(center, boxSize, 0f, down, 0.1f, groundLayer);
    }

    // Inverts gravity so the player falls toward the ceiling (or back to the floor).
    public void FlipGravity()
    {
        rb.gravityScale = -rb.gravityScale;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (stopped)
        {
            return;
        }

        if (other.CompareTag("Hazard"))
        {
            Stop();
            if (deathEffect != null)
            {
                Instantiate(deathEffect, transform.position, Quaternion.identity);
            }
            // Hide the player so only the burst is visible during the restart delay
            if (sprite != null)
            {
                sprite.enabled = false;
            }
            Died?.Invoke();
        }
        else if (other.CompareTag("Finish"))
        {
            Stop();
            Finished?.Invoke();
        }
    }

    void Stop()
    {
        stopped = true;
        // Turning off physics keeps the player from sliding or falling during the delay
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }
}