
using System.Collections;
using UnityEngine;

public class RPSBoardInput : MonoBehaviour
{
    [Header("References")]
    public RPSBoardManager boardManager;

    private bool isExecuting = false;

    public void ExecuteSequence(string movements)
    {
        if (isExecuting || boardManager == null)
            return;

        StartCoroutine(ExecuteMovements(movements));
    }

    private IEnumerator ExecuteMovements(string movements)
    {
        isExecuting = true;

        foreach (char direction in movements)
        {
            Vector2Int movement = Vector2Int.zero;

            switch (direction)
            {
                case 'W':
                    movement = new Vector2Int(0, 1);
                    break;

                case 'S':
                    movement = new Vector2Int(0, -1);
                    break;

                case 'A':
                    movement = new Vector2Int(-1, 0);
                    break;

                case 'D':
                    movement = new Vector2Int(1, 0);
                    break;

                default:
                    continue;
            }

            bool started = boardManager.MoveCube(movement);

            if (!started)
                break;

            while (boardManager.symbolCube != null &&
                   boardManager.symbolCube.IsMoving)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
        }

        isExecuting = false;
    }
}
