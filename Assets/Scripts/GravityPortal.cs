using UnityEngine;

// Flips the player's gravity when they pass through.
[RequireComponent(typeof(Collider2D))]
public class GravityPortal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // TryGetComponent avoids a null reference if something other than the player enters
        if (other.TryGetComponent(out PlayerController player))
        {
            player.FlipGravity();
        }
    }
}