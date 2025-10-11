using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform visuals;
    public float floatAmplitude = 0.05f;
    public float floatFrequency = 1f;
    public Transform front;
    public Rigidbody2D body;
    
    private Vector2 moveDirection;
    private float forwardOffsetAngle;
    private Vector3 initialVisualsPosition;
    private float moveX;
    private float moveY;
    private float previousAngle;
    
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
        
        // Lock rotation to prevent physics-based rotation
        if (body != null)
        {
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
    
    void Update()
    {
        ProcessInput();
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
    
    void HandleRotation()
    {
        // Only rotate when there's actual input
        if (moveDirection != Vector2.zero)
        {
            float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.AngleAxis(targetAngle - forwardOffsetAngle, Vector3.forward);
            // Use Time.fixedDeltaTime since we're in FixedUpdate now
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }
    
    void ApplyMovement()
    {
        if (moveDirection != Vector2.zero)
        {
            body.linearVelocity = moveDirection * moveSpeed;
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
        // Only flip when moving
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