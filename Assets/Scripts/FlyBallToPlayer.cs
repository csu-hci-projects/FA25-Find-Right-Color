using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class FlyBallToPlayer : MonoBehaviour
{
    [Header("Chase")]
    [SerializeField] Transform player;
    [SerializeField] float baseSpeed = 12f;
    [SerializeField] float sprintChaseMultiplier = 3f;

    [Header("Slow Effect on Player")]
    [SerializeField] float slowDuration = 1.5f;
    [SerializeField] float slowDragMultiplier = 4f;
    [SerializeField] float slowCooldown = 0.3f;     

    [Header("Jump Reset")]
    [SerializeField] KeyCode jumpKey = KeyCode.Space;
    [SerializeField] float groundCheckExtra = 0.1f;
    Rigidbody rbBall;
    Vector3 ballStartPos;
    float lastSlowTime = -999f;

    void Awake()
    {
        rbBall = GetComponent<Rigidbody>();
        rbBall.useGravity = false;
        rbBall.isKinematic = true;

        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void Start()
    {
        ballStartPos = transform.position;
        if (!player)
        {
            var found = GameObject.FindGameObjectWithTag("Player");
            if (found) player = found.transform;
        }
    }

    void Update()
    {
        if (!player) return;

        bool sprinting = Input.GetKey(KeyCode.LeftShift);
        float speed = baseSpeed * (sprinting ? sprintChaseMultiplier : 1f);

        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - lastSlowTime < slowCooldown) return;
        lastSlowTime = Time.time;
        ApplySlowToPlayer(other.gameObject);

        Vector3 away = (transform.position - other.transform.position).normalized;
        transform.position = other.transform.position + away * 1.0f;
    }

    void ApplySlowToPlayer(GameObject playerGO)
    {
        var prb = playerGO.GetComponent<Rigidbody>();
        if (!prb) return;
        float originalDrag = prb.drag;
        prb.drag = originalDrag * slowDragMultiplier;
        StartCoroutine(RestoreDragAfter(prb, originalDrag, slowDuration));
    }

    System.Collections.IEnumerator RestoreDragAfter(Rigidbody prb, float originalDrag, float delay)
    {
        float end = Time.time + delay;
        while (Time.time < end && prb != null) yield return null;
        if (prb) prb.drag = originalDrag;
    }

    bool IsGrounded(Transform t)
    {
        var col = t.GetComponent<Collider>();
        Vector3 origin;
        float dist;
        if (col)
        {
            var b = col.bounds;
            origin = b.center;
            dist = b.extents.y + groundCheckExtra;
        }
        else
        {
            origin = t.position + Vector3.up * 0.1f;
            dist = 0.2f + groundCheckExtra;
        }
        return Physics.Raycast(origin, Vector3.down, dist, ~0, QueryTriggerInteraction.Ignore);
    }

    public void ResetToStart()
    {
        transform.position = ballStartPos;
        if (rbBall != null)
        {
            rbBall.velocity = Vector3.zero;
            rbBall.angularVelocity = Vector3.zero;
        }
    }
}
