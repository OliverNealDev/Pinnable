using UnityEngine;

/// Where the mouse is asking the bucket to go. It stays in the middle until the first click.
public class Aim : MonoBehaviour
{
    public static float X { get; private set; }
    public static Vector2 Point { get; private set; }

    Camera cam;

    public static void Reset() { X = 0; Point = Vector2.zero; }
    void Start() => cam = Camera.main;

    void Update()
    {
        if (Web.Waiting)
        {
            // A click, so nobody starts it by moving the mouse out of the way while they read.
            if (Input.GetMouseButtonDown(0)) Web.Go();
            return;
        }
        Point = cam.ScreenToWorldPoint(Input.mousePosition);
        X = Point.x;
    }
}
