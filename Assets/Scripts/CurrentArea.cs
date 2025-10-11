using UnityEngine;

public class HighCurrentArea : MonoBehaviour
{
    [Header("Current Settings")]
    public Vector2 currentDirection = new Vector2(-1f, 1f); // Bottom-right to top-left

    [Header("Current Force Per Creature")]
    public float blobPushForce = 250f;
    public float smallFishPushForce = 250f;

    void OnTriggerStay2D(Collider2D other)
    {
        // Check creature type and apply appropriate force
        if (other.gameObject.layer == LayerMask.NameToLayer("Blob"))
        {
            ApplyCurrentForce(other, blobPushForce);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("smallFish"))
        {
            ApplyCurrentForce(other, smallFishPushForce);
        }
        // Add more creature types here
        // else if (other.gameObject.layer == LayerMask.NameToLayer("Fish"))
        // {
        //     ApplyCurrentForce(other, fishPushForce);
        // }
    }

    void ApplyCurrentForce(Collider2D creature, float force)
    {
        Rigidbody2D rb = creature.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 normalizedCurrent = currentDirection.normalized;
            rb.AddForce(normalizedCurrent * force, ForceMode2D.Force);
        }
    }
}