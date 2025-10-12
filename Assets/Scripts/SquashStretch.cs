using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BlobSquashStretch : MonoBehaviour
{
    public Rigidbody2D body;
    public float maxStretch = 0.25f;   // maximum stretch intensity
    public float stretchSmooth = 6f;   // how fast stretch reacts to speed
    public float returnSpeed = 5f;     // how fast it returns when slowing down

    private Vector3 originalScale;
    private float currentStretch = 0f; // interpolated stretch value

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float speed = body.linearVelocity.magnitude; // overall movement speed

        // desired stretch based on speed
        float targetStretch = Mathf.Clamp(speed / 5f, 0f, 1f) * maxStretch;

        // smoothly interpolate toward target stretch
        currentStretch = Mathf.Lerp(currentStretch, targetStretch, Time.deltaTime * (speed > 0.1f ? stretchSmooth : returnSpeed));

        // apply the scale
        float xScale = originalScale.x * (1f + currentStretch);
        float yScale = originalScale.y * (1f - currentStretch);
        transform.localScale = new Vector3(xScale, yScale, originalScale.z);
    }
}