using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FishAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 3f;
    public Transform visuals;
    public Transform front;
    public Rigidbody2D body;

    [Header("Wandering Settings")]
    public float directionChangeInterval = 2f;
    public float rayDistance = 1.2f;

    [Tooltip("Add multiple obstacle layers here")]
    public LayerMask[] obstacleLayers;

    private LayerMask combinedObstacleMask;
    private float targetAngle;
    private float previousAngle;
    private float changeTimer;
    private bool avoiding = false;
    private float avoidTimer = 0f;

    void Start()
    {
        if (body != null)
            body.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Combine all specified layer masks into one
        combinedObstacleMask = 0;
        foreach (LayerMask mask in obstacleLayers)
            combinedObstacleMask |= mask;

        previousAngle = transform.eulerAngles.z;
        PickRandomDirection();
    }

    void Update()
    {
        WanderLogic();
        HandleRotation();
        Flip();
    }

    void FixedUpdate()
    {
        MoveForward();
    }

    void WanderLogic()
    {
        if (front == null) return;

        if (avoiding)
        {
            avoidTimer -= Time.deltaTime;
            if (avoidTimer <= 0f)
            {
                avoiding = false;
                PickRandomDirection();
            }
            return;
        }

        changeTimer -= Time.deltaTime;
        if (changeTimer <= 0f)
            PickRandomDirection();

        Vector2 forwardDir = front.right;
        RaycastHit2D hit = Physics2D.Raycast(front.position, forwardDir, rayDistance, combinedObstacleMask);

        if (hit.collider != null)
        {
            // Begin avoidance mode
            avoiding = true;
            avoidTimer = Random.Range(1f, 1.8f);

            // Calculate a direction angled away from the wall's normal
            Vector2 escapeDir = Vector2.Reflect(forwardDir, hit.normal).normalized;
            targetAngle = Mathf.Atan2(escapeDir.y, escapeDir.x) * Mathf.Rad2Deg;

            // Add some randomness
            targetAngle += Random.Range(-30f, 30f);
            changeTimer = Random.Range(1f, 2f);
        }

        Debug.DrawRay(front.position, forwardDir * rayDistance, hit.collider ? Color.red : Color.green);
    }

    void PickRandomDirection()
    {
        float randomAngleOffset = Random.Range(-90f, 90f);
        targetAngle = transform.eulerAngles.z + randomAngleOffset;
        changeTimer = Random.Range(directionChangeInterval * 0.5f, directionChangeInterval);
    }

    void HandleRotation()
    {
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void MoveForward()
    {
        if (front == null || body == null) return;
        Vector2 forwardDir = front.right;
        body.linearVelocity = forwardDir * moveSpeed;
    }

    void Flip()
    {
        float currentAngle = transform.eulerAngles.z;

        if ((previousAngle < 90f && currentAngle >= 90f) ||
            (previousAngle > 90f && currentAngle <= 90f))
            FlipSprite();

        if ((previousAngle < 270f && currentAngle >= 270f) ||
            (previousAngle > 270f && currentAngle <= 270f))
            FlipSprite();

        previousAngle = currentAngle;
    }

    void FlipSprite()
    {
        if (visuals == null) return;
        Vector3 scale = visuals.localScale;
        scale.y *= -1f;
        visuals.localScale = scale;
    }
}