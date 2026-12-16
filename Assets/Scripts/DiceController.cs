
using System.Collections;
using UnityEngine;

public class DiceController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody diceRigidbody;
    public DiceFace[] diceFaces;
    public MovementInputUI movementInputUI;
    public RPSBoardManager boardManager;

    [Header("Rolling Settings")]
    public float upwardForce = 3f;
    public float torqueForce = 8f;
    public float maxRollTime = 10f;

    private bool isRolling = false;

    private void OnMouseDown()
    {
        Debug.Log("Dice was clicked!");
        if (isRolling)
            return;

        if (diceRigidbody == null || movementInputUI == null || boardManager == null)
        {
            Debug.LogError("DiceController references are missing!");
            return;
        }

        StartCoroutine(RollDice());
    }

    private IEnumerator RollDice()
    {
        isRolling = true;

        diceRigidbody.isKinematic = false;
        diceRigidbody.WakeUp();

        Vector3 force = new Vector3(
            Random.Range(-2f, 2f),
            upwardForce,
            Random.Range(-2f, 2f)
        );

        diceRigidbody.AddForce(force, ForceMode.Impulse);

        diceRigidbody.AddTorque(
            Random.insideUnitSphere * torqueForce,
            ForceMode.Impulse
        );

        float timer = 0f;

        
while (!diceRigidbody.IsSleeping() && timer < maxRollTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        diceRigidbody.linearVelocity = Vector3.zero;
        diceRigidbody.angularVelocity = Vector3.zero;
        diceRigidbody.Sleep();

        DiceFace topFace = null;
        float highestDot = -1f;

        foreach (DiceFace face in diceFaces)
        {
            if (face == null)
                continue;

            float dot = Vector3.Dot(
                face.transform.forward,
                Vector3.up
            );

            if (dot > highestDot)
            {
                highestDot = dot;
                topFace = face;
            }
        }

        if (topFace != null)
        {
            int result = topFace.value;

            Debug.Log("Dice Result: " + result);

            movementInputUI.SetRequiredMoves(result);
            boardManager.OnDiceRolled(result);
        }
        else
        {
            Debug.LogError("No dice face was detected!");
        }

        isRolling = false;
    }
}
