using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, Win, Lose }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public CountdownTimer timer;
    public GameObject mainMenuPanel;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Keys")]
    public int totalKeys = 3;
    [Tooltip("Tick in the FIRST scene only. It resets the keys when a new game starts.")]
    public bool isFirstScene = true;

    [Header("Testing")]
    public bool autoStartForTesting = true;   // tick this in scenes that have no main menu

    public GameState CurrentState { get; private set; } = GameState.Menu;

    private static int keys;                  // kept when a new scene loads
    public int KeysCollected => keys;
    public bool HasKey => keys > 0;
    public bool HasAllKeys => keys >= totalKeys;

    public static bool InputBlocked;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        InputBlocked = false;
    }

    void Start()
    {
        SetState(GameState.Menu);
        if (autoStartForTesting) StartGame();
    }

    public void StartGame()
    {
        if (isFirstScene) keys = 0;
        SetState(GameState.Playing);
        if (timer != null) timer.StartTimer();
    }

    public void GiveKey()
    {
        if (keys >= totalKeys) return;
        keys++;
        Debug.Log("Keys: " + keys + " / " + totalKeys);
    }

    public void WinGame()
    {
        if (CurrentState != GameState.Playing) return;
        if (timer != null) timer.StopTimer();
        SetState(GameState.Win);
    }

    public void LoseGame()
    {
        if (CurrentState != GameState.Playing) return;
        if (timer != null) timer.StopTimer();
        SetState(GameState.Lose);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SetState(GameState newState)
    {
        CurrentState = newState;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(newState == GameState.Menu);
        if (winPanel != null) winPanel.SetActive(newState == GameState.Win);
        if (losePanel != null) losePanel.SetActive(newState == GameState.Lose);

        Debug.Log("Game state: " + newState);
    }
}