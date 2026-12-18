using UnityEngine;

// Simple patrol AI: moves a hazard back and forth between its start position and an offset.
[RequireComponent(typeof(Rigidbody2D))]
public class MovingHazard : MonoBehaviour
{
    [Tooltip("Where the hazard travels to, relative to where it starts.")]
    [SerializeField] Vector2 travel = new Vector2(0f, 2f);
    [SerializeField] float speed = 2f;

    Rigidbody2D rb;
    Vector2 start;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Kinematic so gravity and collisions don't push it; only this script moves it
        rb.bodyType = RigidbodyType2D.Kinematic;
        start = rb.position;

        // A zero travel distance would divide by zero in FixedUpdate
        if (travel.magnitude < 0.01f)
        {
            Debug.LogWarning("MovingHazard on " + name + ": travel is zero, so it won't move.");
            enabled = false;
        }
    }

    void FixedUpdate()
    {
        // PingPong gives a smooth back-and-forth from 0 to 1 without tracking direction by hand
        float t = Mathf.PingPong(Time.time * speed / travel.magnitude, 1f);
        // MovePosition keeps physics in sync; moving the transform directly would make triggers miss
        rb.MovePosition(start + travel * t);
    }

    // Draws the patrol path in the Scene view so it's easy to place in the level
    void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? (Vector3)start : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(from, from + (Vector3)travel);
    }
}