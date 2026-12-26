using UnityEngine;
using System.Linq;
using UnityEngine.UI;

/// Keeps the game's own 16:9 picture whole on any screen. The bars are the page's dark, so on a phone they're where the thumbs go.
public class PlayingCameraManager : MonoBehaviour
{
    const float Shape = 16f / 9f;
    Camera cam; CanvasScaler scaler; RectTransform[] hearts; float[] at;
    int w, h; float covered;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.aspect = Shape;
        cam.backgroundColor = new Color32(0x0b, 0x0c, 0x12, 255);
        // Something has to paint the bars.
        var bars = new GameObject("Bars").AddComponent<Camera>();
        bars.depth = cam.depth - 1; bars.cullingMask = 0; bars.clearFlags = CameraClearFlags.SolidColor; bars.backgroundColor = cam.backgroundColor;
        var canvas = FindAnyObjectByType<PlayingCanvas>().transform;
        scaler = canvas.GetComponent<CanvasScaler>();
        hearts = new[] { "HeartImage1", "HeartImage2", "HeartImage3" }.Select(n => (RectTransform)canvas.Find(n)).ToArray();
        at = hearts.Select(r => r.anchoredPosition.x).ToArray();
        Fit();
    }

    void Update() { if (Screen.width != w || Screen.height != h || Covered() != covered) Fit(); }

    void Fit()
    {
        w = Screen.width; h = Screen.height;
        float shape = (float)w / h;
        if (shape > Shape) cam.rect = new Rect((1 - Shape / shape) / 2, 0, Shape / shape, 1);
        else
        {
            // Upright, the picture sits above the middle and the space under it is for the thumb.
            float tall = shape / Shape;
            cam.rect = new Rect(0, (1 - tall) * (shape < 1 ? .62f : .5f), 1, tall);
        }
        cam.aspect = Shape;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = cam.pixelRect.height / 1080;

        // The batteries move over if the page's buttons are on top of them.
        covered = Covered();
        for (int i = 0; i < hearts.Length; i++) hearts[i].anchoredPosition = new Vector2(at[i] - covered, hearts[i].anchoredPosition.y);
    }
    float Covered()
    {
        var p = cam.pixelRect; var t = Web.Tools;
        if (Screen.height - p.yMax > t.y * .8f) return 0;
        return Mathf.Max(0, t.x - (Screen.width - p.xMax)) / scaler.scaleFactor;
    }
}
