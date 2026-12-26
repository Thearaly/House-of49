using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Attach to: the "Door" object (or any empty object).
// AutoDoor opens/closes the door. ExitDoor locks it behind the player and unlocks it with all the keys.
public class ExitDoor : MonoBehaviour
{
    [Header("Doors (drag doorL and doorR, the ones that have AutoDoor)")]
    public AutoDoor[] doors;

    [Header("Where is INSIDE the house? (optional)")]
    [Tooltip("Leave empty: the side where the player starts the game is treated as OUTSIDE.")]
    public Transform insidePoint;

    [Header("Lock zone (recommended)")]
    [Tooltip("A box covering the floor just INSIDE the door. When the player steps in, the door locks.")]
    public BoxCollider insideZone;

    [Header("Keys")]
    public int keysRequired = 3;

    [Header("Distances")]
    public float useDistance = 4f;       // how close to the door to get the locked message / unlock
    public float enterDistance = 1f;     // how far inside before the door locks behind the player
    public float exitDistance = 2f;      // how far outside before the level ends

    [Header("When the player escapes")]
    public string nextSceneName = "";    // empty = show the Win screen

    [Header("Message (optional)")]
    public TMP_Text messageText;
    public string lockedMessage = "The door is locked. Collect all the keys!";
    public string unlockedMessage = "The door is unlocked!";
    public float messageTime = 2.5f;

    [Header("Testing")]
    public bool pressKToGetKey = true;   // press K in Play mode to add a key
    public bool showDebug = true;        // prints the distance to the Console every second

    private Transform player;
    private bool lockedBehind, unlocked, finished, wasNear;
    private Vector3 insideDir, doorCenter;
    private float hideTime, nextDebug;

    void Start()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;

        doorCenter = ComputeCenter();      // measured once, while the doors are still closed

        if (doors == null || doors.Length == 0) Debug.LogWarning("ExitDoor: the Doors list is empty!");
        // Which way is INSIDE?
        Vector3 d;
        if (insidePoint != null) d = insidePoint.position - doorCenter;     // use the Inside Point
        else if (player != null) d = doorCenter - player.position;          // player starts outside, so inside is the other way
        else d = Vector3.forward;
        d.y = 0f;
        insideDir = d.normalized;
        Debug.Log("ExitDoor ready. Doors: " + (doors != null ? doors.Length : 0) + ", inside direction: " + insideDir);
        Say("");
    }

    void Update()
    {
        if (pressKToGetKey && Input.GetKeyDown(KeyCode.K) && GameManager.Instance != null)
            GameManager.Instance.GiveKey();

        if (messageText != null && messageText.text != "" && Time.time > hideTime)
            messageText.text = "";

        if (player == null || GameManager.Instance == null || finished) return;

        Vector3 rel = player.position - doorCenter;
        rel.y = 0f;
        float side = Vector3.Dot(rel, insideDir);      // positive = inside, negative = outside
        bool near = rel.magnitude <= useDistance;

        if (showDebug && Time.time > nextDebug)
        {
            nextDebug = Time.time + 1f;
            Debug.Log("ExitDoor: side = " + side.ToString("F1") + " (door locks when side > " + enterDistance + ")  lockedBehind=" + lockedBehind);
        }

        if (!lockedBehind)
        {
            // Player came in: lock the door behind them
            bool inZone = insideZone != null
                ? insideZone.bounds.Contains(player.position + Vector3.up * 0.5f)
                : side > enterDistance;

            if (inZone)
            {
                lockedBehind = true;
                Debug.Log("ExitDoor: player is inside, door LOCKED");
                foreach (AutoDoor d in doors) if (d != null) d.Lock();
            }
        }
        else if (!unlocked)
        {
            if (near && side > 0f)
            {
                if (GameManager.Instance.KeysCollected >= keysRequired)
                {
                    unlocked = true;
                    Debug.Log("ExitDoor: door UNLOCKED");
                    foreach (AutoDoor d in doors) if (d != null) d.Unlock();
                    Say(unlockedMessage);
                }
                else if (!wasNear)
                {
                    Say(lockedMessage);
                }
            }
        }
        else
        {
            // Door is unlocked: when the player walks out, the level ends
            if (side < -exitDistance)
            {
                finished = true;
                if (string.IsNullOrEmpty(nextSceneName)) GameManager.Instance.WinGame();
                else SceneManager.LoadScene(nextSceneName);
            }
        }

        wasNear = near;
    }

    Vector3 ComputeCenter()
    {
        Vector3 sum = Vector3.zero;
        int n = 0;
        foreach (AutoDoor d in doors) if (d != null) { sum += d.transform.position; n++; }
        return n > 0 ? sum / n : transform.position;
    }

    void Say(string msg)
    {
        if (messageText == null) return;
        messageText.text = msg;
        hideTime = Time.time + messageTime;
    }
}