using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

// Attach to: "CardTrigger" (empty child of the card table).
// The 8 cards are built automatically when the game starts.
public class MemoryCardGame : MonoBehaviour
{
    [Header("Distance")]
    public float useDistance = 3f;          // how close the player must be to press E

    [Header("Optional")]
    public GameObject pressEPrompt;         // a UI text like "Press E to play cards"
    public UnityEvent onCompleted;          // what happens after winning

    private const int Columns = 4;
    private readonly Color backColor = new Color(0.18f, 0.18f, 0.22f);
    private readonly Color[] pairColors =
    {
        new Color(0.86f, 0.2f, 0.2f),       // red
        new Color(0.18f, 0.4f, 0.86f),      // blue
        new Color(0.2f, 0.67f, 0.31f),      // green
        new Color(0.96f, 0.78f, 0.16f)      // yellow
    };

    private GameObject panel;
    private TMP_Text message;
    private Transform player;
    private Image[] cards = new Image[8];
    private Image[] borders = new Image[8];
    private int[] pairId = { 0, 0, 1, 1, 2, 2, 3, 3 };
    private bool[] open = new bool[8];
    private int selected, first = -1, pairsFound;
    private bool playerInRange, panelOpen, solved, busy;

    void Start()
    {
        if (pressEPrompt != null) pressEPrompt.SetActive(false);
        Shuffle();
        BuildUI();
        panel.SetActive(false);

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;
        else Debug.LogWarning("MemoryCardGame: no object with PlayerController found!");
    }

    void Update()
    {
        if (solved || player == null) return;

        bool near = Vector3.Distance(player.position, transform.position) <= useDistance;
        if (near != playerInRange)
        {
            playerInRange = near;
            if (pressEPrompt != null) pressEPrompt.SetActive(near && !panelOpen);
            if (!near && panelOpen) ClosePanel();
        }

        if (!panelOpen)
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E)) OpenPanel();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) { ClosePanel(); return; }

        if (Input.GetKeyDown(KeyCode.LeftArrow)) Move(-1, 0);
        if (Input.GetKeyDown(KeyCode.RightArrow)) Move(1, 0);
        if (Input.GetKeyDown(KeyCode.UpArrow)) Move(0, -1);
        if (Input.GetKeyDown(KeyCode.DownArrow)) Move(0, 1);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            OpenCard();
    }

    // ---------------- game logic ----------------
    void OpenPanel()
    {
        panelOpen = true;
        GameManager.InputBlocked = true;
        panel.SetActive(true);
        message.text = "Arrows: move    Enter: open    Esc: leave";
        RefreshSelection();
        if (pressEPrompt != null) pressEPrompt.SetActive(false);
    }

    void ClosePanel()
    {
        panelOpen = false;
        GameManager.InputBlocked = false;
        panel.SetActive(false);
        if (playerInRange && !solved && pressEPrompt != null) pressEPrompt.SetActive(true);
    }

    void Move(int dx, int dy)
    {
        int col = (selected % Columns + dx + Columns) % Columns;
        int row = (selected / Columns + dy + 2) % 2;
        selected = row * Columns + col;
        RefreshSelection();
    }

    void OpenCard()
    {
        if (busy || open[selected]) return;

        open[selected] = true;
        cards[selected].color = pairColors[pairId[selected]];

        if (first < 0)
        {
            first = selected;
        }
        else if (pairId[first] == pairId[selected])
        {
            first = -1;
            pairsFound++;
            message.text = "Match!";
            if (pairsFound == pairColors.Length) Win();
        }
        else
        {
            StartCoroutine(HidePair(first, selected));
            first = -1;
        }
    }

    IEnumerator HidePair(int a, int b)
    {
        busy = true;
        message.text = "Not a match.";
        yield return new WaitForSeconds(0.8f);
        open[a] = open[b] = false;
        cards[a].color = cards[b].color = backColor;
        busy = false;
    }

    void Win()
    {
        solved = true;
        message.text = "You found all the pairs!";
        onCompleted.Invoke();
        Invoke(nameof(ClosePanel), 1.5f);
    }

    void Shuffle()
    {
        for (int i = pairId.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pairId[i], pairId[j]) = (pairId[j], pairId[i]);
        }
    }

    void RefreshSelection()
    {
        for (int i = 0; i < borders.Length; i++)
            borders[i].color = i == selected ? Color.white : Color.clear;
    }

    // ---------------- builds the card UI ----------------
    void BuildUI()
    {
        GameObject canvasObj = new GameObject("CardCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        panel = MakeImage("Panel", canvasObj.transform, Vector2.zero, new Vector2(900, 700),
                          new Color(0.08f, 0.08f, 0.1f, 0.95f)).gameObject;

        for (int i = 0; i < cards.Length; i++)
        {
            Vector2 pos = new Vector2((i % Columns - 1.5f) * 205f, i < Columns ? 170f : -100f);
            borders[i] = MakeImage("Border" + i, panel.transform, pos, new Vector2(184, 254), Color.clear);
            cards[i] = MakeImage("Card" + i, borders[i].transform, Vector2.zero, new Vector2(168, 238), backColor);
        }

        GameObject text = new GameObject("Message", typeof(RectTransform));
        text.transform.SetParent(panel.transform, false);
        RectTransform rt = text.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(860, 60);
        rt.anchoredPosition = new Vector2(0, -295);
        message = text.AddComponent<TextMeshProUGUI>();
        message.fontSize = 32;
        message.alignment = TextAlignmentOptions.Center;
    }

    Image MakeImage(string name, Transform parent, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        Image img = go.GetComponent<Image>();
        img.color = color;
        return img;
    }
}