using UnityEngine;

public class BucketController : MonoBehaviour
{
    [Tooltip("Multiplier applied to the ball base value when a ball enters this bucket.")]
    public float multiplier = 1f;

    private void Reset()
    {
        // ensure the collider is a trigger for bucket detection
        Collider2D c = GetComponent<Collider2D>();
        if (c != null) c.isTrigger = true;
    }
}