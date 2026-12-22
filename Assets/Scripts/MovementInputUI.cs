
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MovementInputUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField movementInput;
    public TMP_Text statusText;
    public Button confirmButton;

    [Header("Board Input")]
    public RPSBoardInput boardInput;

    [Header("Movement Settings")]
    public int requiredMoves = 4;

    private void Start()
    {
        movementInput.text = "";
        statusText.text = "";

        confirmButton.onClick.AddListener(ValidateMovement);
        confirmButton.gameObject.SetActive(false);
    }

    // Receive the dice result
    public void SetRequiredMoves(int diceResult)
    {
        requiredMoves = diceResult;

        movementInput.text = "";

        statusText.text = "Dice result: " + diceResult
            + ". Enter " + diceResult + " movements!";

        confirmButton.gameObject.SetActive(true);

        Debug.Log("Required movements: " + requiredMoves);
    }

    // Validate player's movement input
    public void ValidateMovement()
    {
        string input = movementInput.text.ToUpper().Trim();

        if (string.IsNullOrEmpty(input))
        {
            statusText.text = "Please enter your movements!";
            return;
        }

        if (input.Length != requiredMoves)
        {
            statusText.text = "You must enter exactly "
                + requiredMoves + " movements!";
            return;
        }

        foreach (char direction in input)
        {
            if (direction != 'W' &&
                direction != 'A' &&
                direction != 'S' &&
                direction != 'D')
            {
                statusText.text =
                    "Only W, A, S, D are allowed!";
                return;
            }
        }

        if (boardInput == null)
        {
            statusText.text = "Board Input is not assigned!";
            return;
        }

        statusText.text = "Moving cube...";

        Debug.Log("Player movements: " + input);

        boardInput.ExecuteSequence(input);
    }
}
