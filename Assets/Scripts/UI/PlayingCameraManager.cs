using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.UI;

/// Keeps the game's own 16:9 picture whole on any screen. The bars are the page's dark, so on a phone they're where the thumbs go.
/// Upright, the picture is small, so the score and the batteries move out of it into the space above, at a size that can be read.
public class PlayingCameraManager : MonoBehaviour
{
    const float Shape = 16f / 9f;
    Camera cam; Canvas canvas; CanvasScaler scaler; RectTransform[] hearts;
    RectTransform score, marbles, combo, power; SpriteRenderer icon; Image iconAbove;
    (RectTransform r, Vector2 at, Vector2 size, Vector2 pivot, Vector4 margin)[] drawn;   // where everything goes inside the picture
    int w, h; float covered; bool above;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.aspect = Shape;
        cam.backgroundColor = new Color32(0x0b, 0x0c, 0x12, 255);
        // Something has to paint the bars.
        var bars = new GameObject("Bars").AddComponent<Camera>();
        bars.depth = cam.depth - 1; bars.cullingMask = 0; bars.clearFlags = CameraClearFlags.SolidColor; bars.backgroundColor = cam.backgroundColor;

        var c = FindAnyObjectByType<PlayingCanvas>().transform;
        canvas = c.GetComponent<Canvas>();
        scaler = c.GetComponent<CanvasScaler>();
        hearts = new[] { "HeartImage1", "HeartImage2", "HeartImage3" }.Select(n => (RectTransform)c.Find(n)).ToArray();
        score = (RectTransform)c.Find("ScoreText"); marbles = (RectTransform)c.Find("DefaultMarblesCollectedText");
        combo = (RectTransform)c.Find("ComboText"); power = (RectTransform)c.Find("PowerUpText");
        drawn = hearts.Concat(new[] { score, marbles, combo, power }).Select(r => (r, r.anchoredPosition, r.sizeDelta, r.pivot, Margin(r))).ToArray();
        // The marble beside its count is part of the scene; above the picture it needs a copy.
        icon = GameObject.Find("PinMetal")?.GetComponent<SpriteRenderer>();
        iconAbove = new GameObject("Marble", typeof(RectTransform)).AddComponent<Image>();
        iconAbove.transform.SetParent(c, false); iconAbove.preserveAspect = true; iconAbove.raycastTarget = false;
        if (icon) iconAbove.sprite = icon.sprite;
        Fit();
    }
    static Vector4 Margin(RectTransform r) => r.TryGetComponent(out TextMeshProUGUI t) ? t.margin : Vector4.zero;

    void Update() { if (Screen.width != w || Screen.height != h || Covered() != covered) Fit(); }

    // Half a score showing under the page's strip looks broken, so it all waits for the first move.
    void LateUpdate()
    {
        bool show = !(Web.Waiting && !above && Screen.height - cam.pixelRect.yMax < Web.Inset.y - 2 * Web.Px);
        if (canvas.enabled != show) canvas.enabled = show;
        if (icon && icon.enabled != (show && !above)) icon.enabled = show && !above;
    }

    void Fit()
    {
        w = Screen.width; h = Screen.height;
        float shape = (float)w / h;
        if (shape > Shape) cam.rect = new Rect((1 - Shape / shape) / 2, 0, Shape / shape, 1);
        else
        {
            // Upright, the picture and the score above it sit in the middle between them, with room under them for the thumb.
            float tall = shape / Shape;
            cam.rect = new Rect(0, (1 - tall) * (shape < 1 ? .53f : .5f), 1, tall);
        }
        cam.aspect = Shape;
        var p = cam.pixelRect; float u = Web.Px;
        above = shape < 1 && h - p.yMax > Web.Tools.y + 110 * u;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = above ? .42f * u : p.height / 1080;
        canvas.renderMode = above ? RenderMode.ScreenSpaceOverlay : RenderMode.ScreenSpaceCamera;
        if (!above) canvas.worldCamera = cam;
        iconAbove.enabled = above;
        foreach (var d in drawn)
        {
            d.r.anchoredPosition = d.at; d.r.sizeDelta = d.size; d.r.pivot = d.pivot;
            if (d.r.TryGetComponent(out TextMeshProUGUI t)) t.margin = d.margin;
        }
        covered = Covered();
        if (above)
        {
            float line = p.yMax + 76 * u, under = p.yMax + 32 * u;
            Put(score, 16 * u, line, 900);
            Put(marbles, 44 * u, under, 260);
            Put(combo, 104 * u, under, 500);
            iconAbove.rectTransform.pivot = new Vector2(.5f, .5f); iconAbove.rectTransform.sizeDelta = Vector2.one * 52;
            At(iconAbove.rectTransform, 27 * u, under);
            for (int i = 0; i < hearts.Length; i++) { hearts[i].sizeDelta = Vector2.one * 96; At(hearts[i], w - (34 + 40 * i) * u, line - 4 * u); }
            At(power, w / 2f, p.yMin - 34 * u);
        }
        // The batteries move over if the page's buttons are on top of them.
        else for (int i = 0; i < hearts.Length; i++) hearts[i].anchoredPosition -= new Vector2(covered, 0);
    }
    /// A line of text starting here, wherever it was drawn from before.
    void Put(RectTransform r, float x, float y, float width)
    {
        if (r.TryGetComponent(out TextMeshProUGUI t)) t.margin = Vector4.zero;
        r.pivot = new Vector2(0, .5f); r.sizeDelta = new Vector2(width, r.sizeDelta.y);
        At(r, x, y);
    }
    /// A place on the screen, in pixels from its bottom left corner.
    void At(RectTransform r, float x, float y) => r.anchoredPosition = new Vector2(x - w / 2f, y - h / 2f) / scaler.scaleFactor;

    float Covered()
    {
        var p = cam.pixelRect; var t = Web.Tools;
        if (above || Screen.height - p.yMax > t.y * .8f) return 0;
        return Mathf.Max(0, t.x - (Screen.width - p.xMax)) / (p.height / 1080);
    }
}
