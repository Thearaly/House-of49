using UnityEngine;

// Attach to: Main Camera
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0, 1.5f, 0);

    [Header("Camera Distance")]
    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 8f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    [Header("Smooth Movement (higher = faster)")]
    public float followSmoothing = 15f;
    public float verticalSmoothing = 6f;      // slower up/down, so stairs don't shake the camera
    public float rotationSmoothing = 20f;
    public float zoomSmoothing = 8f;

    [Header("Camera Collision")]
    public LayerMask obstacleMask = ~0;
    public float collisionRadius = 0.3f;
    public float collisionInSpeed = 20f;      // how fast the camera moves in at a wall
    public float collisionOutDelay = 0.3f;    // seconds to wait before moving back out (stops flicker)

    private float yaw, pitch = 20f;
    private float smoothYaw, smoothPitch;
    private float currentDistance;
    private float lastBlockedTime;
    private Vector3 smoothFocus;
    private readonly RaycastHit[] hits = new RaycastHit[16];

    void Start()
    {
        yaw = smoothYaw = transform.eulerAngles.y;
        smoothPitch = pitch;
        currentDistance = distance;
        if (target != null) smoothFocus = target.position + targetOffset;
        LockCursor(true);
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool playing =
            (GameManager.Instance == null ||
             GameManager.Instance.CurrentState == GameState.Playing)
            && !GameManager.InputBlocked;

        LockCursor(playing);

        if (playing)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            distance -= Input.GetAxis("Mouse ScrollWheel") * 3f;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        // Smooth the angles and the look point, not the final position
        smoothYaw = Mathf.LerpAngle(smoothYaw, yaw, Smooth(rotationSmoothing));
        smoothPitch = Mathf.Lerp(smoothPitch, pitch, Smooth(rotationSmoothing));

        // Sideways follows fast, up/down follows slowly (calm on stairs)
        Vector3 wantedFocus = target.position + targetOffset;
        smoothFocus.x = Mathf.Lerp(smoothFocus.x, wantedFocus.x, Smooth(followSmoothing));
        smoothFocus.z = Mathf.Lerp(smoothFocus.z, wantedFocus.z, Smooth(followSmoothing));
        smoothFocus.y = Mathf.Lerp(smoothFocus.y, wantedFocus.y, Smooth(verticalSmoothing));

        Quaternion rotation = Quaternion.Euler(smoothPitch, smoothYaw, 0f);
        Vector3 backDir = rotation * Vector3.back;

        // Wall: move in quickly. No wall: wait a moment, then ease back out.
        float wall = GetWallDistance(smoothFocus, backDir);
        float wanted = Mathf.Min(distance, wall);

        if (wall < currentDistance)
        {
            lastBlockedTime = Time.time;
            currentDistance = Mathf.Lerp(currentDistance, wanted, Smooth(collisionInSpeed));
        }
        else if (Time.time - lastBlockedTime > collisionOutDelay)
        {
            currentDistance = Mathf.Lerp(currentDistance, wanted, Smooth(zoomSmoothing));
        }

        transform.SetPositionAndRotation(
            smoothFocus + backDir * currentDistance, rotation);
    }

    // Same smoothness at any frame rate
    float Smooth(float speed)
    {
        return 1f - Mathf.Exp(-speed * Time.deltaTime);
    }

    // Distance to the nearest wall behind the player (ignores the player). Infinity = no wall.
    float GetWallDistance(Vector3 focus, Vector3 backDir)
    {
        int count = Physics.SphereCastNonAlloc(
            focus, collisionRadius, backDir, hits, distance,
            obstacleMask, QueryTriggerInteraction.Ignore);

        float nearest = float.PositiveInfinity;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].transform.IsChildOf(target) || hits[i].distance <= 0f)
                continue;

            nearest = Mathf.Min(nearest, Mathf.Max(hits[i].distance - 0.1f, 0.5f));
        }

        return nearest;
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
