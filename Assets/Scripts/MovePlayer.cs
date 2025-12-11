using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMover : MonoBehaviour
{
    [Header("Move / Jump")]
    [SerializeField, Range(0.1f, 50f)] float moveSpeed = 10f;
    [SerializeField, Range(1f, 5f)]   float sprintMultiplier = 10f;  
    [SerializeField, Range(1f, 20f)]  float jumpSpeed = 10f;
    [SerializeField, Range(0.01f, 0.2f)] float groundedExtra = 0.08f;

    Rigidbody rb;
    CapsuleCollider col;
    bool wantJump;
    bool sprintHeld;
    Vector3 startPos;
    bool rotateRight;
    bool rotateLeft;
    float sprintTime = 0f;          
    float sprintLimit = 10f;         
    float sprintCooldown = 3f;     
    bool sprintBlocked = false;     
    float sprintBlockedUntil = 0f;  

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (sprintMultiplier < 1f) sprintMultiplier = 2f;
    }
    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (sprintBlocked && Time.time < sprintBlockedUntil)
        {
            sprintHeld = false;  
        }
        else if (sprintBlocked && Time.time >= sprintBlockedUntil)
        {
            sprintBlocked = false;
            sprintTime = 0f;
        }
        else
        {
            sprintHeld = Input.GetKey(KeyCode.LeftShift);
        }
        if (sprintHeld)
        {
            sprintTime += Time.deltaTime;
            if (sprintTime >= sprintLimit)
            {
                sprintBlocked = true;
                sprintBlockedUntil = Time.time + sprintCooldown;
                sprintHeld = false;   
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
            rotateRight = true;
        if (Input.GetKeyDown(KeyCode.Q))
            rotateLeft = true;
        if (Input.GetKeyDown(KeyCode.Space))
            wantJump = true;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float currentSpeed = moveSpeed * (sprintHeld ? sprintMultiplier : 1f);
        Vector3 wishDir = (transform.right * h + transform.forward * v).normalized;
        Vector3 horizVel = wishDir * currentSpeed;
        rb.velocity = new Vector3(horizVel.x, rb.velocity.y, horizVel.z);
        if (wantJump)
        {
            wantJump = false;
            if (IsGrounded())
                rb.velocity = new Vector3(rb.velocity.x, jumpSpeed, rb.velocity.z);
        }
        if (rotateRight)
        {
            rotateRight = false;

            Quaternion rot = rb.rotation * Quaternion.Euler(0f, 90f, 0f);
            rb.MoveRotation(rot);
        }
        if (rotateLeft)
        {
            rotateLeft = false;

            Quaternion rot = rb.rotation * Quaternion.Euler(0f, -90f, 0f);
            rb.MoveRotation(rot);
        }
        if ((transform.position.y < 490f && transform.position.y > 400f) || (transform.position.y < -10f && transform.position.y > -100f)|| (transform.position.y < -510f && transform.position.y > -600f)|| (transform.position.y < -1010f && transform.position.y > -1100f))
        {
            Respawn();
        }
    }
    void Respawn()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPos;
    }
    bool IsGrounded()
    {
        Bounds b = col.bounds;
        float checkDist = b.extents.y + groundedExtra;
        return Physics.Raycast(b.center, Vector3.down, checkDist, ~0, QueryTriggerInteraction.Ignore);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (sprintMultiplier < 1f) sprintMultiplier = 1f;
        if (moveSpeed < 0.1f) moveSpeed = 0.1f;
    }
#endif
}
