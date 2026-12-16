
using UnityEngine;
using TMPro;

public enum RPSSymbol
{
    Rock,
    Paper,
    Scissors
}

public class RPSBoardManager : MonoBehaviour
{
    [Header("Board")]
    public BoardCell[] cells = new BoardCell[49];
    public CubeMovement symbolCube;

    [Header("Rules")]
    public int pointsToGetKey = 3;
    public int maximumRolls = 10;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text rollsText;
    public TMP_Text resultText;

    private int score;
    private int rollsUsed;
    private int stepsRemaining;

    private bool roundActive;
    private bool moveInProgress;

    void Start()
{
    UpdateUI();

    BoardCell startingCell = null;

    foreach (BoardCell cell in cells)
    {
        if (cell != null &&
            cell.column == 0 &&
            cell.row == 0)
        {
            startingCell = cell;
            break;
        }
    }

    if (symbolCube != null && startingCell != null)
    {
        symbolCube.SetStartingCell(startingCell);
        Debug.Log("Cube starting cell assigned!");
    }
    else
    {
        Debug.LogError("Starting cell or Symbol Cube is missing!");
    }
}

    // Check whether the player is allowed to roll.
    public bool CanRollDice()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameState.Playing)
            return false;

        return score < pointsToGetKey &&
               !roundActive &&
               !moveInProgress &&
               rollsUsed < maximumRolls;
    }

    // Receive the result from DiceController.
    public void OnDiceRolled(int diceResult)
    {
        if (!CanRollDice())
            return;

        if (diceResult < 1 || diceResult > 6)
            return;

        stepsRemaining = diceResult;
        rollsUsed++;
        roundActive = true;

        if (resultText != null)
        {
            resultText.text =
                "Rolled " + diceResult +
                ". Enter " + diceResult + " movements!";
        }

        UpdateUI();
    }

    // Move the cube one tile.
    public bool MoveCube(Vector2Int direction)
    {
        if (!roundActive ||
            stepsRemaining <= 0 ||
            symbolCube == null ||
            moveInProgress)
            return false;

        bool started = symbolCube.MoveOneCell(
            direction,
            cells,
            OnCubeMoveCompleted
        );

        if (started)
        {
            moveInProgress = true;
            return true;
        }

        // Reaching the board edge ends this attempt.
        if (resultText != null)
            resultText.text = "Board edge! Checking your current tile.";

        FinishRound();

        return false;
    }

    // Called after the cube finishes rolling one tile.
    private void OnCubeMoveCompleted()
    {
        moveInProgress = false;
        stepsRemaining--;

        if (stepsRemaining <= 0)
        {
            FinishRound();
        }
        else if (resultText != null)
        {
            resultText.text =
                "Steps remaining: " + stepsRemaining;
        }

        UpdateUI();
    }

    // Finish the attempt and check the destination tile.
    private void FinishRound()
    {
        if (!roundActive)
            return;

        roundActive = false;
        stepsRemaining = 0;

        CheckLandingResult();
        UpdateUI();
    }

    private void CheckLandingResult()
    {
        if (symbolCube == null || symbolCube.CurrentCell == null)
        {
            if (resultText != null)
                resultText.text = "Cube destination cell is missing.";

            CheckAttempts();
            return;
        }

        RPSSymbol cubeSymbol = symbolCube.GetBackSymbol();
        RPSSymbol cellSymbol = symbolCube.CurrentCell.symbol;

        if (Beats(cubeSymbol, cellSymbol))
        {
            score++;

            if (resultText != null)
            {
                resultText.text =
                    cubeSymbol + " beats " + cellSymbol +
                    "! You earned 1 point.";
            }
        }
        else if (cubeSymbol == cellSymbol)
        {
            if (resultText != null)
                resultText.text = "Tie! No point.";
        }
        else
        {
            if (resultText != null)
            {
                resultText.text =
                    cellSymbol + " beats " + cubeSymbol +
                    ". No point.";
            }
        }

        if (score >= pointsToGetKey)
        {
            if (resultText != null)
                resultText.text += " You earned the key!";

            if (GameManager.Instance != null)
                GameManager.Instance.GiveKey();

            UpdateUI();
            return;
        }

        CheckAttempts();
    }

    private bool Beats(RPSSymbol first, RPSSymbol second)
    {
        return
            (first == RPSSymbol.Paper &&
             second == RPSSymbol.Rock) ||

            (first == RPSSymbol.Rock &&
             second == RPSSymbol.Scissors) ||

            (first == RPSSymbol.Scissors &&
             second == RPSSymbol.Paper);
    }

    private void CheckAttempts()
    {
        if (rollsUsed >= maximumRolls &&
            score < pointsToGetKey)
        {
            if (resultText != null)
                resultText.text += " No attempts remaining!";

            if (GameManager.Instance != null)
                GameManager.Instance.LoseGame();
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text =
                "Score: " + score + "/" + pointsToGetKey;
        }

        if (rollsText != null)
        {
            rollsText.text =
                "Rolls: " + rollsUsed + "/" + maximumRolls;
        }
    }

    public void ResetBoardGame()
    {
        score = 0;
        rollsUsed = 0;
        stepsRemaining = 0;

        roundActive = false;
        moveInProgress = false;

        UpdateUI();
    }
}
