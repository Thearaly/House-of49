using UnityEngine;
using UnityEngine.UI;

// Attach to: the GameManager object (or any object) in EVERY scene.
// It builds its own canvas and shows the key icons at the top center of the screen.
public class KeyBarUI : MonoBehaviour
{
    [Header("Picture")]
    public Sprite keySprite;                 // drag your key sprite here

    [Header("Layout")]
    public float iconSize = 80f;
    public float spacing = 15f;
    public float topMargin = 110f;           // distance from the top (so it sits under the timer)
    public int fallbackKeyCount = 3;         // used if there is no GameManager

    [Header("Colors")]
    public Color missingColor = new Color(0.12f, 0.12f, 0.12f, 0.75f);   // dark = not collected
    public Color collectedColor = Color.white;                           // normal = collected

    private Image[] icons;

    void Start()
    {
        if (keySprite == null) keySprite = Resources.Load<Sprite>("key");   // Assets/Resources/key.png
        if (keySprite == null) Debug.LogWarning("KeyBarUI: no key sprite assigned!");

        int count = GameManager.Instance != null ? GameManager.Instance.totalKeys : fallbackKeyCount;
        Build(count);
    }

    void Update()
    {
        if (icons == null || GameManager.Instance == null) return;
        int have = GameManager.Instance.KeysCollected;
        for (int i = 0; i < icons.Length; i++)
            icons[i].color = i < have ? collectedColor : missingColor;
    }

    void Build(int count)
    {
        GameObject canvasObj = new GameObject("KeyBarCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Holder: anchored to the TOP CENTER of the screen
        GameObject holder = new GameObject("Keys", typeof(RectTransform));
        holder.transform.SetParent(canvasObj.transform, false);
        RectTransform hr = holder.GetComponent<RectTransform>();
        hr.anchorMin = hr.anchorMax = hr.pivot = new Vector2(0.5f, 1f);
        hr.anchoredPosition = new Vector2(0f, -topMargin);
        hr.sizeDelta = new Vector2(count * (iconSize + spacing), iconSize);

        icons = new Image[count];
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Key" + (i + 1), typeof(RectTransform), typeof(Image));
            go.transform.SetParent(holder.transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(iconSize, iconSize);
            rt.anchoredPosition = new Vector2((i - (count - 1) / 2f) * (iconSize + spacing), 0f);

            Image img = go.GetComponent<Image>();
            img.sprite = keySprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = missingColor;
            icons[i] = img;
        }
    }
}