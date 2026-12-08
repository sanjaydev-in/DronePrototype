using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float verticalSpeed = 5f;
    public float acceleration = 5f;
    public float maxHight = 10f;

    public float verticalResponse = 1.5f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 100f;
    public float tiltAngle = 25f;
    public float tiltSpeed = 5f;

    [Header("Physics Settings")]
    public float hoverForce = 9.81f;
    public float hoverDamping = 2f;

    private Rigidbody rb;

    private float horizontalInput;
    private float verticalInput;
    private float heightInput;
    private float rotationInput;

    private float currentYaw;
    private float currentPitch;
    private float currentRoll;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = true;
        rb.mass = 2f;
        rb.linearDamping = 0.2f;
        rb.angularDamping = 3f;

        currentYaw = transform.eulerAngles.y;
    }

    void Update()
    {
        GetInput();
        HandleRotation();
    }

    void GetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        heightInput = 0f;

        if (Input.GetKey(KeyCode.LeftShift))
            heightInput = 5f;

        if (Input.GetKey(KeyCode.LeftControl))
            heightInput = -3f;

        rotationInput = 0f;

        if (Input.GetKey(KeyCode.Q))
            rotationInput = -1f;

        if (Input.GetKey(KeyCode.E))
            rotationInput = 1f;
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleHover();

        if (transform.position.y >= maxHight && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x,0f,rb.linearVelocity.z);
        }
    }

    // void HandleMovement()
    // {
    //     Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

    //     moveDirection.y = 0f;
    //     moveDirection.Normalize();

    //     Vector3 targetVelocity = moveDirection * moveSpeed;

    //     Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

    //     Vector3 velocityDifference = targetVelocity - currentHorizontalVelocity;

    //     rb.AddForce(velocityDifference * acceleration, ForceMode.Acceleration);

    //     float verticalDifference = heightInput * verticalSpeed;

    //     rb.AddForce(Vector3.up * verticalDifference * 2, ForceMode.Acceleration);

        
    // }
void HandleMovement()
{
    // Horizontal Movement
    Vector3 moveDirection =
        transform.forward * verticalInput +
        transform.right * horizontalInput;

    moveDirection.y = 0f;
    moveDirection.Normalize();

    Vector3 targetVelocity = moveDirection * moveSpeed;

    Vector3 currentVelocity = new Vector3(
        rb.linearVelocity.x,
        0f,
        rb.linearVelocity.z
    );

    Vector3 velocityDifference = targetVelocity - currentVelocity;

    rb.AddForce(
        velocityDifference * acceleration,
        ForceMode.Acceleration
    );

    // Vertical Movement Control
    float targetVerticalVelocity = heightInput * verticalSpeed;

    float verticalDifference =
        targetVerticalVelocity - rb.linearVelocity.y;

    float verticalAcceleration =
        verticalDifference * verticalResponse;

    // Compensate Gravity
    verticalAcceleration -= Physics.gravity.y;

    rb.AddForce(
        Vector3.up * verticalAcceleration,
        ForceMode.Acceleration
    );
}
    void HandleHover()
    {
        if (heightInput == 0)
        {
            float verticalVelocity = rb.linearVelocity.y;

            rb.AddForce(
                Vector3.up * (hoverForce - Physics.gravity.magnitude)
                - Vector3.up * verticalVelocity * hoverDamping,
                ForceMode.Acceleration
            );
        }
    }

    void HandleRotation()
    {
        currentYaw += rotationInput * rotationSpeed * Time.deltaTime;

        currentPitch = -verticalInput * tiltAngle;
        currentRoll = -horizontalInput * tiltAngle;

        Quaternion targetRotation = Quaternion.Euler(
            currentPitch,
            currentYaw,
            currentRoll
        );

        transform.rotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            tiltSpeed * Time.deltaTime
        );
    }
}
