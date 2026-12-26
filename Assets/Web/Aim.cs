using UnityEngine;

/// Where the bucket is being asked to go. A mouse points at the place. A finger pushes it along from wherever it is,
/// so the thumb never covers the bucket and putting it down again never throws the bucket across the floor.
public class Aim : MonoBehaviour
{
    public static float X { get; private set; }
    public static Vector2 Point { get; private set; }

    Camera cam; int finger = -1; float last, from;

    public static void Reset() { X = 0; Point = Vector2.zero; }
    void Awake() => Input.simulateMouseWithTouches = false;
    void Start() => cam = Camera.main;

    void Update()
    {
        if (Web.Touch) Fingers(); else Mouse();
    }

    void Fingers()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Began) { finger = t.fingerId; last = from = t.position.x; continue; }   // the newest finger has it
            if (t.fingerId != finger) continue;
            float moved = t.position.x - last;
            if (Web.Waiting && Mathf.Abs(t.position.x - from) < 8 * Web.Px) continue;   // a drag, not a tap
            last = t.position.x;
            Web.Go();
            // A thumb's comfortable reach is about 260 CSS pixels: that crosses the whole floor on any phone.
            float perPixel = Mathf.Max(20f / cam.pixelRect.width, 20f / (300 * Web.Px));
            X = Mathf.Clamp(X + moved * perPixel, -9.5f, 9.5f);
        }
        Point = new Vector2(X, -4);
    }

    void Mouse()
    {
        Vector2 at = Input.mousePosition;
        if (Web.Waiting)
        {
            // A click, so nobody starts it by moving the mouse out of the way while they read.
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) Web.Go();
            return;
        }
        Point = cam.ScreenToWorldPoint(at);
        X = Point.x;
    }
}
