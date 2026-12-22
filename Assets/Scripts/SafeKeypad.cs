using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// Attach to: "SafeTrigger" (empty child of the Safe with a Box Collider, "Is Trigger" ticked).
// The keypad (number buttons 0-9, C, OK) is built automatically when the game starts.
public class SafeKeypad : MonoBehaviour
{
    [Header("Code")]
    public string correctCode = "5243";
    public int maxDigits = 4;

    [Header("Distance")]
    public float useDistance = 3f;         // how close the player must be to press E

    [Header("Optional")]
    public GameObject pressEPrompt;        // a UI text like "Press E to use the safe"
    public GameObject keyInsideSafe;       // a key object that appears when opened

    private GameObject canvasObj, panel;
    private TMP_Text display, message;
    private string entered = "";
    private bool playerInRange, panelOpen, solved;
    private Transform player;

    void Start()
    {
        if (pressEPrompt != null) pressEPrompt.SetActive(false);
        if (keyInsideSafe != null) keyInsideSafe.SetActive(false);
        BuildUI();
        panel.SetActive(false);

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;
        else Debug.LogWarning("SafeKeypad: no object with PlayerController found!");
    }

    void Update()
    {
        if (solved) return;

        // Check if the player is close enough (no trigger box needed)
        if (player != null)
        {
            bool near = Vector3.Distance(player.position, transform.position) <= useDistance;
            if (near != playerInRange)
            {
                playerInRange = near;
                if (pressEPrompt != null) pressEPrompt.SetActive(near && !panelOpen);
                if (!near && panelOpen) ClosePanel();
            }
        }

        if (!panelOpen)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("E pressed. Player near safe: " + playerInRange);
                if (playerInRange) OpenPanel();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) { ClosePanel(); return; }

        // Typing on the keyboard works too
        foreach (char c in Input.inputString)
        {
            if (char.IsDigit(c)) AddDigit(c.ToString());
            else if (c == '\n' || c == '\r') Submit();
            else if (c == '\b') Clear();
        }
    }

    // ---------------- keypad logic ----------------
    void OpenPanel()
    {
        panelOpen = true;
        GameManager.InputBlocked = true;
        entered = "";
        panel.SetActive(true);
        message.text = "Enter the code";
        RefreshDisplay();
        if (pressEPrompt != null) pressEPrompt.SetActive(false);
    }

    void ClosePanel()
    {
        panelOpen = false;
        GameManager.InputBlocked = false;
        panel.SetActive(false);
        if (playerInRange && !solved && pressEPrompt != null) pressEPrompt.SetActive(true);
    }

    void AddDigit(string d)
    {
        if (entered.Length >= maxDigits) return;
        entered += d;
        RefreshDisplay();
    }

    void Clear()
    {
        entered = "";
        RefreshDisplay();
    }

    void Submit()
    {
        if (entered == correctCode)
        {
            solved = true;
            message.text = "Correct! You got the key!";
            if (keyInsideSafe != null) keyInsideSafe.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.GiveKey();
            Invoke(nameof(ClosePanel), 1.5f);
        }
        else
        {
            message.text = "Wrong code. Try again.";
            entered = "";
            RefreshDisplay();
        }
    }

    void RefreshDisplay()
    {
        string s = "";
        for (int i = 0; i < maxDigits; i++)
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

        canvasObj = new GameObject("KeypadCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        panel = MakeImage("Panel", canvasObj.transform, new Vector2(0, 0), new Vector2(420, 640),
                          new Color(0.08f, 0.08f, 0.1f, 0.95f));

        GameObject screen = MakeImage("Screen", panel.transform, new Vector2(0, 245), new Vector2(360, 90),
                                      new Color(0.04f, 0.18f, 0.12f, 1f));
        display = MakeText("Display", screen.transform, Vector2.zero, new Vector2(360, 90), 56, new Color(0.5f, 1f, 0.6f));

        message = MakeText("Message", panel.transform, new Vector2(0, 160), new Vector2(390, 50), 26, Color.white);

        string[] labels = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" };
        for (int i = 0; i < labels.Length; i++)
        {
            int row = i / 3, col = i % 3;
            Vector2 pos = new Vector2((col - 1) * 115f, 70f - row * 95f);
            string label = labels[i];

            Color color = new Color(0.25f, 0.25f, 0.3f);
            if (label == "C") color = new Color(0.7f, 0.25f, 0.2f);
            if (label == "OK") color = new Color(0.2f, 0.6f, 0.3f);

            GameObject b = MakeImage("Btn" + label, panel.transform, pos, new Vector2(100, 80), color);
            Button btn = b.AddComponent<Button>();
            MakeText("Label", b.transform, Vector2.zero, new Vector2(100, 80), 40, Color.white).text = label;

            btn.onClick.AddListener(() =>
            {
                if (label == "C") Clear();
                else if (label == "OK") Submit();
                else AddDigit(label);
            });
        }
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