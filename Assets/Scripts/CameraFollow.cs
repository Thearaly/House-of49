using UnityEngine;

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
    public float verticalSmoothing = 6f;
    public float rotationSmoothing = 20f;
    public float zoomSmoothing = 8f;

    [Header("Camera Collision")]
    public LayerMask obstacleMask = ~0;
    public float collisionRadius = 0.3f;
    public float collisionInSpeed = 20f;
    public float collisionOutDelay = 0.3f;
    public static Transform ViewOverride;     // the camera flies here when this is set
    public float viewBlendTime = 0.8f;        // seconds to fly there and back

    private float yaw, pitch = 20f;
    private float smoothYaw, smoothPitch;
    private float currentDistance;
    private float lastBlockedTime;
    private float viewBlend;
    private Transform activeView;
    private Vector3 smoothFocus;
    private readonly RaycastHit[] hits = new RaycastHit[16];

    void Start()
    {
        ViewOverride = null;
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

        smoothYaw = Mathf.LerpAngle(smoothYaw, yaw, Smooth(rotationSmoothing));
        smoothPitch = Mathf.Lerp(smoothPitch, pitch, Smooth(rotationSmoothing));

        Vector3 wantedFocus = target.position + targetOffset;
        smoothFocus.x = Mathf.Lerp(smoothFocus.x, wantedFocus.x, Smooth(followSmoothing));
        smoothFocus.z = Mathf.Lerp(smoothFocus.z, wantedFocus.z, Smooth(followSmoothing));
        smoothFocus.y = Mathf.Lerp(smoothFocus.y, wantedFocus.y, Smooth(verticalSmoothing));

        Quaternion rotation = Quaternion.Euler(smoothPitch, smoothYaw, 0f);
        Vector3 backDir = rotation * Vector3.back;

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

        Vector3 camPos = smoothFocus + backDir * currentDistance;
        Quaternion camRot = rotation;

        if (ViewOverride != null) activeView = ViewOverride;
        viewBlend = Mathf.MoveTowards(viewBlend, ViewOverride != null ? 1f : 0f,
                                      Time.deltaTime / viewBlendTime);
        float k = Mathf.SmoothStep(0f, 1f, viewBlend);

        if (activeView != null && k > 0f)
        {
            camPos = Vector3.Lerp(camPos, activeView.position, k);
            camRot = Quaternion.Slerp(camRot, activeView.rotation, k);
        }

        transform.SetPositionAndRotation(camPos, camRot);
    }

    float Smooth(float speed)
    {
        return 1f - Mathf.Exp(-speed * Time.deltaTime);
    }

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