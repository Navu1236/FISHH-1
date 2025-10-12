using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class swordFishMovemnt : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform visuals;
    public float floatAmplitude = 0.05f;
    public float floatFrequency = 1f;
    public Transform front;
    public Rigidbody2D body;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 0.5f;

    private Vector2 moveDirection;
    private float forwardOffsetAngle;
    private Vector3 initialVisualsPosition;
    private float moveX;
    private float moveY;
    private float previousAngle;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float cooldownTimer = 0f;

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
        HandleDash();
        ApplyFloatEffect();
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

    void HandleDash()
    {
        // Update cooldown timer
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // Check for dash input
        if (Input.GetMouseButtonDown(1) && cooldownTimer <= 0 && !isDashing && moveDirection != Vector2.zero)
        {
            isDashing = true;
            dashTimer = dashDuration;
            cooldownTimer = dashCooldown;
        }

        // Update dash timer
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                isDashing = false;
            }
        }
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
            // Use dash speed if dashing, normal speed otherwise
            float currentSpeed = isDashing ? dashSpeed : moveSpeed;
            body.linearVelocity = moveDirection * currentSpeed;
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
}