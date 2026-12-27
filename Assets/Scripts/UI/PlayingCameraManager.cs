using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// Keeps the game at 16:9, the shape it was made for, in a window of any shape.
public class PlayingCameraManager : MonoBehaviour
{
    const float Shape = 16f / 9f;
    Camera cam; Canvas canvas; CanvasScaler scaler; RectTransform[] hearts; float[] at; SpriteRenderer icon;
    int w, h; float covered;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.backgroundColor = new Color32(0x0b, 0x0c, 0x12, 255);
        // Something has to paint the bars.
        var bars = new GameObject("Bars").AddComponent<Camera>();
        bars.depth = cam.depth - 1; bars.cullingMask = 0; bars.clearFlags = CameraClearFlags.SolidColor; bars.backgroundColor = cam.backgroundColor;

        canvas = FindAnyObjectByType<PlayingCanvas>().GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;   // drawn inside the picture, not across the bars
        scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        hearts = new[] { "HeartImage1", "HeartImage2", "HeartImage3" }.Select(n => (RectTransform)canvas.transform.Find(n)).ToArray();
        icon = GameObject.Find("PinMetal")?.GetComponent<SpriteRenderer>();   // the marble beside its count is part of the scene
        at = hearts.Select(r => r.anchoredPosition.x).ToArray();
        Fit();
    }

    void Update() { if (Screen.width != w || Screen.height != h || Covered() != covered) Fit(); }

    // Half a score showing under the page's strip looks broken, so it all waits for the first move.
    void LateUpdate()
    {
        bool show = !(Web.Waiting && Screen.height - cam.pixelRect.yMax < Web.Inset.y - 2 * Web.Px);
        if (canvas.enabled != show) canvas.enabled = show;
        if (icon && icon.enabled != show) icon.enabled = show;
    }

    void Fit()
    {
        w = Screen.width; h = Screen.height;
        float shape = (float)w / h, wide = Mathf.Min(1, Shape / shape), tall = Mathf.Min(1, shape / Shape);
        cam.rect = new Rect((1 - wide) / 2, (1 - tall) / 2, wide, tall);
        cam.aspect = Shape;
        scaler.scaleFactor = cam.pixelRect.height / 1080;
        covered = Covered();
        for (int i = 0; i < hearts.Length; i++) hearts[i].anchoredPosition = new Vector2(at[i] - covered, hearts[i].anchoredPosition.y);
    }

    /// How far the page's buttons reach over the batteries, which move along by that much.
    float Covered()
    {
        var p = cam.pixelRect; var t = Web.Tools;
        if (h - p.yMax > t.y * .8f) return 0;
        return Mathf.Max(0, t.x - (w - p.xMax)) / (p.height / 1080);
    }
}
