using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [Header ("Movement")]
    public float maxSpeed = 10f;
    public float acceleration = 5f;
    public float deceleration = 4f;

    [Header ("Ship Dimensions")]
    public float shipLength = 10f;

    [Header ("Turning")]
    public float baseTurnSpeed = 90f;
    
    private float currentSpeed = 0f;

    [Header("Ocean Boundaries")]
    public float minX = -499f;
    public float maxX = 499f;
    public float minZ = -499f;
    public float maxZ = 499f;

    private Vector3 previousPosition;
    public Vector3 CurrentVelocity { get; private set; }

    private void Start()
    {
        previousPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.gameRunning)
        {
            return;
        }
        
        HandleMovement();
        HandleTurning();
    }

    private void LateUpdate()
    {
        if (Time.deltaTime > 0f)
        {
            CurrentVelocity =
                (transform.position - previousPosition) / Time.deltaTime;
        }

        previousPosition = transform.position;
    }

    private void HandleMovement()
    {
        float input = Input.GetAxis("Vertical");

        if (input > 0)
        {
            currentSpeed += acceleration * Time.deltaTime; 
        }
        else if (input < 0)
        {
            currentSpeed -= acceleration * Time.deltaTime;
        }
        else
        {
            //Decel
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0f,
                deceleration * Time.deltaTime
            );
        }
        currentSpeed = Mathf.Clamp(
            currentSpeed,
            -maxSpeed * 0.5f,
            maxSpeed
        );

        transform.position += transform.forward * currentSpeed * Time.deltaTime;

        // Keep ship inside ocean boundaries
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);

        transform.position = position;
    }

    private void HandleTurning()
    {
        float turnInput = Input.GetAxis("Horizontal");

        if (Mathf.Abs(currentSpeed) < 0.01f)
            return;

        //Longer ships turn more slowly
        float lengthFactor = 10f / shipLength;

        //Ships turn slower at high speed
        float speedFactor = Mathf.Clamp01(
            Mathf.Abs(currentSpeed) / maxSpeed
        );

        float turnSpeed = baseTurnSpeed * lengthFactor * Mathf.Lerp(1f, 0.7f, speedFactor);

        transform.Rotate(
            Vector3.up,
            turnInput * turnSpeed * Time.deltaTime
        );
    }
    public float CurrentSpeed => currentSpeed;

}