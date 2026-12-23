using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// W A S D keypad, built automatically when the game starts.
public class MovementInputUI : MonoBehaviour
{
    [Header("Board Input")]
    public RPSBoardInput boardInput;

    [Header("Movement Settings")]
    public int requiredMoves = 4;

    private GameObject panel;
    private TMP_Text display, message;
    private string entered = "";
    private bool isOpen;
    private CursorLockMode oldLockState;
    private bool oldCursorVisible;

    void Awake()
    {
        BuildUI();
        panel.SetActive(false);
    }

    void Update()
    {
        if (!isOpen) return;

        // Typing on the keyboard works too
        foreach (char c in Input.inputString)
        {
            if (c == '\n' || c == '\r') { Submit(); return; }
            if (c == '\b') DeleteLast();
            else AddMove(char.ToUpper(c));
        }
    }

    void LateUpdate()
    {
        if (!isOpen) return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------------- called by other scripts ----------------
    public void SetRequiredMoves(int diceResult)
    {
        requiredMoves = diceResult;
        entered = "";
        ShowMovementUI();
        message.text = "Dice: " + diceResult + ". Enter " + diceResult + " moves";
        RefreshDisplay();
    }

    public void ShowMovementUI()
    {
        if (!isOpen)
        {
            oldLockState = Cursor.lockState;
            oldCursorVisible = Cursor.visible;
        }
        isOpen = true;
        GameManager.InputBlocked = true; // stops the player walking
        panel.SetActive(true);
    }

    public void HideMovementUI()
    {
        if (panel != null) panel.SetActive(false);
        if (!isOpen) return;
        isOpen = false;
        GameManager.InputBlocked = false;
        Cursor.lockState = oldLockState;
        Cursor.visible = oldCursorVisible;
    }

    // ---------------- keypad logic ----------------
    void AddMove(char move)
    {
        if ("WASD".IndexOf(move) < 0 || entered.Length >= requiredMoves) return;
        entered += move;
        RefreshDisplay();
    }

    void DeleteLast()
    {
        if (entered.Length == 0) return;
        entered = entered.Substring(0, entered.Length - 1);
        RefreshDisplay();
    }

    void Submit()
    {
        if (entered.Length != requiredMoves)
        {
            message.text = "Enter exactly " + requiredMoves + " moves!";
            return;
        }
        if (boardInput == null)
        {
            message.text = "Board Input is not assigned!";
            return;
        }

        string moves = entered;
        HideMovementUI();
        boardInput.ExecuteSequence(moves);
    }

    void RefreshDisplay()
    {
        string s = "";
        for (int i = 0; i < requiredMoves; i++)
            s += (i < entered.Length ? entered[i].ToString() : "_") + " ";
        display.text = s.Trim();
    }

    // ---------------- builds the keypad UI ----------------
    void BuildUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("MoveKeypadCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Placed on the right so the board stays visible
        panel = MakeImage("Panel", canvasObj.transform, new Vector2(560, 0), new Vector2(420, 540),
                          new Color(0.08f, 0.08f, 0.1f, 0.95f));

        display = MakeText("Display", panel.transform, new Vector2(0, 200), new Vector2(400, 90), 40, new Color(0.5f, 1f, 0.6f));
        message = MakeText("Message", panel.transform, new Vector2(0, 125), new Vector2(400, 50), 26, Color.white);

        MakeButton("W", new Vector2(0, 45), new Color(0.25f, 0.25f, 0.3f), () => AddMove('W'));
        MakeButton("A", new Vector2(-115, -50), new Color(0.25f, 0.25f, 0.3f), () => AddMove('A'));
        MakeButton("S", new Vector2(0, -50), new Color(0.25f, 0.25f, 0.3f), () => AddMove('S'));
        MakeButton("D", new Vector2(115, -50), new Color(0.25f, 0.25f, 0.3f), () => AddMove('D'));
        MakeButton("DEL", new Vector2(-85, -180), new Color(0.7f, 0.25f, 0.2f), DeleteLast);
        MakeButton("OK", new Vector2(85, -180), new Color(0.2f, 0.6f, 0.3f), Submit);
    }

    void MakeButton(string label, Vector2 pos, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject b = MakeImage("Btn" + label, panel.transform, pos, new Vector2(100, 80), color);
        Button btn = b.AddComponent<Button>();
        // Stops the Enter key from also "clicking" the last button
        Navigation nav = btn.navigation;
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;
        btn.onClick.AddListener(() =>
        {
            action();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        });
        MakeText("Label", b.transform, Vector2.zero, new Vector2(100, 80), 36, Color.white).text = label;
    }

    GameObject MakeImage(string name, Transform parent, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        go.GetComponent<Image>().color = color;
        return go;
    }

    TMP_Text MakeText(string name, Transform parent, Vector2 pos, Vector2 size, float fontSize, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }
}