using UnityEngine;

public class Level4Button : MonoBehaviour
{
    [Header("Scaling Settings")]
    public float targetYScale = 2f; // The maximum Y scale
    public float scaleSpeed = 1f;   // How fast it scales
    private Vector3 originalScale;  // To store the object's original scale

    private Transform currentObject; // Object currently inside the trigger

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("hammerFish"))
        {
            currentObject = other.transform;
            originalScale = currentObject.localScale;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform == currentObject)
        {
            // Reset to original scale if it leaves before reaching target
            currentObject.localScale = originalScale;
            currentObject = null;
        }
    }

    void Update()
    {
        if (currentObject != null)
        {
            Vector3 scale = currentObject.localScale;
            if (scale.y < targetYScale)
            {
                scale.y += scaleSpeed * Time.deltaTime;

                // Clamp to not exceed target
                if (scale.y > targetYScale)
                    scale.y = targetYScale;

                currentObject.localScale = scale;
            }
        }
    }
}
