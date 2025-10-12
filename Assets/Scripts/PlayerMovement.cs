using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform visuals;
    public Transform front;
    public Rigidbody2D body;

    [Header("Float Effect")]
    public float floatAmplitude = 0.05f;
    public float floatFrequency = 1f;

    [Header("Speed Boost Settings")]
    public float boostMultiplier = 1.5f;     // How much speed increases per orb
    public float boostDuration = 3f;         // How long before decay starts
    public float decayRate = 1f;             // Speed decay rate back to normal

    private Vector2 moveDirection;
    private float forwardOffsetAngle;
    private Vector3 initialVisualsPosition;
    private float moveX;
    private float moveY;
    private float previousAngle;

    private float currentSpeedMultiplier = 1f;
    private float boostTimer = 0f;

    void Start()
    {
        if (front != null)
        {
            Vector3 offsetDirection = front.position - transform.position;
            forwardOffsetAngle = Mathf.Atan2(offsetDirection.y, offsetDirection.x) * Mathf.Rad2Deg;
        }

        if (visuals != null)
        {
            initialVisualsPosition = visuals.localPosition;
        }

        previousAngle = transform.eulerAngles.z;

        if (body != null)
        {
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void Update()
    {
        ProcessInput();
        ApplyFloatEffect();
        HandleSpeedDecay();
    }

    void FixedUpdate()
    {
        HandleRotation();
        ApplyMovement();
        Flip();
    }

    void ProcessInput()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");
        moveDirection = new Vector2(moveX, moveY).normalized;
    }

    void HandleRotation()
    {
        if (moveDirection != Vector2.zero)
        {
            float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.AngleAxis(targetAngle - forwardOffsetAngle, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    void ApplyMovement()
    {
        if (moveDirection != Vector2.zero)
        {
            body.linearVelocity = moveDirection * moveSpeed * currentSpeedMultiplier;
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    void ApplyFloatEffect()
    {
        if (visuals != null)
        {
            float bobbingY = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            visuals.localPosition = initialVisualsPosition + new Vector3(0f, bobbingY, 0f);
        }
    }

    void Flip()
    {
        if (moveDirection == Vector2.zero) return;

        float currentAngle = transform.eulerAngles.z;

        if ((previousAngle < 90f && currentAngle >= 90f) ||
            (previousAngle > 90f && currentAngle <= 90f))
        {
            FlipSprite();
        }

        if ((previousAngle < 270f && currentAngle >= 270f) ||
            (previousAngle > 270f && currentAngle <= 270f))
        {
            FlipSprite();
        }

        previousAngle = currentAngle;
    }

    void FlipSprite()
    {
        if (visuals != null)
        {
            Vector3 scale = visuals.localScale;
            scale.y *= -1f;
            visuals.localScale = scale;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (LayerMask.LayerToName(other.gameObject.layer) == "powerOrb")
        {
            CollectOrb();
            // ❌ no destroy here anymore
        }
    }

    void CollectOrb()
    {
        currentSpeedMultiplier += (boostMultiplier - 1f); // stack boosts
        boostTimer = boostDuration; // reset decay timer
    }

    void HandleSpeedDecay()
    {
        if (boostTimer > 0)
        {
            boostTimer -= Time.deltaTime;
        }
        else if (currentSpeedMultiplier > 1f)
        {
            currentSpeedMultiplier = Mathf.MoveTowards(currentSpeedMultiplier, 1f, decayRate * Time.deltaTime);
        }
    }
}
