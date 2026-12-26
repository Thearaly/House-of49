using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    [Header("Opening")]
    public float openAngle = 90f;
    public float openSpeed = 3f;
    public float openDistance = 3f;

    [Header("Closing")]
    public float autoCloseDelay = 3f;
    public float keepOpenDistance = 1.5f;
    public bool closeAfterPassing = true;
    public float passDistance = 1.5f;
    public bool lockAfterPassing = false;

    [Header("Hinge")]
    public Transform hingePoint;

    [Header("Lock")]
    public bool isLocked = false;

    private Transform player;
    private Vector3 closedPos, hingeWorld, outsideDir;
    private Quaternion closedRot;
    private bool shouldOpen;
    private bool armed = true;
    private float openAmount;
    private float openTimer;

    void Start()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;

        closedPos = transform.position;
        closedRot = transform.rotation;
        hingeWorld = hingePoint != null ? hingePoint.position : transform.position;
    }

    void Update()
    {
        if (player != null && !isLocked)
        {
            Vector3 rel = player.position - hingeWorld;
            rel.y = 0f;
            float dist = rel.magnitude;

            if (!shouldOpen)
            {
                if (dist > openDistance) armed = true;
                else if (armed)
                {
                    shouldOpen = true;
                    armed = false;
                    outsideDir = rel.normalized;
                    openTimer = 0f;
                }
            }
            else
            {
                openTimer += Time.deltaTime;
                float side = Vector3.Dot(rel, outsideDir);

                if (closeAfterPassing && side < -passDistance)
                {
                    shouldOpen = false;
                    if (lockAfterPassing) isLocked = true;
                }
                else if (autoCloseDelay > 0f && openTimer >= autoCloseDelay && dist > keepOpenDistance)
                {
                    shouldOpen = false;
                }
            }
        }

        openAmount = Mathf.MoveTowards(openAmount, shouldOpen ? 1f : 0f, openSpeed * 0.3f * Time.deltaTime);

        Quaternion turn = Quaternion.Euler(0f, openAngle * openAmount, 0f);
        transform.position = hingeWorld + turn * (closedPos - hingeWorld);
        transform.rotation = turn * closedRot;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 p = hingePoint != null ? hingePoint.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(p, 0.08f);
    }

    public void Lock() { isLocked = true; shouldOpen = false; }
    public void Unlock() { isLocked = false; armed = true; }
}