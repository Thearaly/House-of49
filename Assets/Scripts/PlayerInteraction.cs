
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Distance")]
    public float useDistance = 3f;

    [Header("UI")]
    public GameObject pressEPrompt;

    private Transform player;
    private DiceController diceController;
    private bool playerInRange;

    void Start()
    {
        if (pressEPrompt != null)
            pressEPrompt.SetActive(false);

        PlayerController pc = FindFirstObjectByType<PlayerController>();

        if (pc != null)
            player = pc.transform;
        else
            Debug.LogWarning("Player not found!");

        diceController = GetComponentInParent<DiceController>();

        if (diceController == null)
            Debug.LogError("DiceController not found!");
    }

    void Update()
    {
        if (player == null || diceController == null)
            return;

        bool near = Vector3.Distance(
            player.position,
            transform.position
        ) <= useDistance;

        if (near != playerInRange)
        {
            playerInRange = near;

            if (pressEPrompt != null)
                pressEPrompt.SetActive(near);
        }

      if (playerInRange &&
    Input.GetKeyDown(KeyCode.E) &&
    !GameManager.InputBlocked)
{
    Debug.Log("E pressed! Starting dice roll!");
    diceController.StartRolling();
}
    }
}
