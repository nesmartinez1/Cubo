using UnityEngine;

// Keeps the camera on the player horizontally while the height stays fixed.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    // Positive offset keeps the player left of center so you can see what's coming
    [SerializeField] float xOffset = 4f;

    // LateUpdate runs after the player has moved this frame, which prevents jitter
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 position = transform.position;
        position.x = target.position.x + xOffset;
        transform.position = position;
    }
}