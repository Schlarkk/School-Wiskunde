using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// One script that recreates three small vector-math demos.
///
/// SETUP:
/// 1. Create an empty GameObject and add this script.
/// 2. Create 3 sprites (circle/rocket/planet) and assign them to Point A, B and C.
/// 3. Pick a Mode in the inspector.
///    - Orbit:       A = planet, B = rocket (add a TrailRenderer to B for the white trail).
///    - Determinant: A, B, C = triangle corners. Drag them in the Scene view.
///    - LineBasis:   A and B = points on the line, C = the red point.
/// 4. Enable "Gizmos" in the Game view to see the arrows and lines there too.
/// </summary>
public class VectorMathDemo : MonoBehaviour
{
    public enum DemoMode { Orbit, Determinant, LineBasis }

    [Header("Mode")]
    [Tooltip("Which demo to run.")]
    [SerializeField] private DemoMode mode = DemoMode.Orbit;

    [Header("Points")]
    [Tooltip("Orbit: planet | Determinant: green corner | LineBasis: first line point.")]
    [SerializeField] private Transform pointA;
    [Tooltip("Orbit: rocket | Determinant: blue corner | LineBasis: second line point.")]
    [SerializeField] private Transform pointB;
    [Tooltip("Determinant: red corner | LineBasis: the red point. Unused in Orbit.")]
    [SerializeField] private Transform pointC;

    [Header("Orbit Settings")]
    [Tooltip("How strongly the planet pulls the rocket.")]
    [SerializeField] private float gravityStrength = 20f;
    [Tooltip("Starting velocity of the rocket.")]
    [SerializeField] private Vector2 startVelocity = new Vector2(0f, 3f);
    [Tooltip("Scales the length of the drawn arrows.")]
    [SerializeField] private float arrowScale = 1f;

    /// <summary>Fires whenever the triangle determinant changes (Determinant mode).</summary>
    public event System.Action<float> OnDeterminantChanged;

    private Vector2 velocity;
    private float determinant;

    private void Awake()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogWarning("VectorMathDemo: Point A and Point B must be assigned.", this);
            enabled = false;
            return;
        }
        velocity = startVelocity;
    }

    private void Update()
    {
        if (mode == DemoMode.Orbit) StepOrbit();
        else if (mode == DemoMode.Determinant) UpdateDeterminant();
    }

    // ---------- ORBIT ----------
    // Gravity points from rocket to planet and gets weaker with distance squared.
    private Vector2 GetGravity()
    {
        Vector2 toPlanet = pointA.position - pointB.position;
        float dist = Mathf.Max(toPlanet.magnitude, 0.5f); // avoids huge forces up close
        return toPlanet.normalized * (gravityStrength / (dist * dist));
    }

    private void StepOrbit()
    {
        velocity += GetGravity() * Time.deltaTime;              // gravity changes velocity
        pointB.position += (Vector3)(velocity * Time.deltaTime); // velocity changes position
        if (velocity.sqrMagnitude > 0.0001f) pointB.up = velocity; // rocket faces where it flies
    }

    // ---------- DETERMINANT ----------
    // 2D cross product of (B-A) and (C-A) = twice the signed triangle area.
    private float CalcDeterminant()
    {
        Vector2 ab = pointB.position - pointA.position;
        Vector2 ac = pointC.position - pointA.position;
        return ab.x * ac.y - ab.y * ac.x;
    }

    private void UpdateDeterminant()
    {
        if (pointC == null) return;
        float det = CalcDeterminant();
        if (!Mathf.Approximately(det, determinant))
        {
            determinant = det;
            OnDeterminantChanged?.Invoke(det);
        }
    }

    private void OnGUI()
    {
        if (mode != DemoMode.Determinant || pointA == null || pointB == null || pointC == null) return;
        GUI.Label(new Rect(20, 15, 300, 30), $"Determinant: {CalcDeterminant():F2}");
    }

    // ---------- DRAWING (works in Scene view, and Game view with Gizmos on) ----------
    private void OnDrawGizmos()
    {
        if (pointA == null || pointB == null) return;

        switch (mode)
        {
            case DemoMode.Orbit: DrawOrbit(); break;
            case DemoMode.Determinant: DrawTriangle(); break;
            case DemoMode.LineBasis: DrawLineBasis(); break;
        }
    }

    private void DrawOrbit()
    {
        Vector2 v = Application.isPlaying ? velocity : startVelocity;
        DrawArrow(pointB.position, v * arrowScale, Color.red);                  // velocity
        DrawArrow(pointB.position, GetGravity().normalized * 2f * arrowScale, Color.green); // gravity direction
    }

    private void DrawTriangle()
    {
        if (pointC == null) return;
#if UNITY_EDITOR
        Handles.color = new Color(0.1f, 0.8f, 0.3f, 0.85f);
        Handles.DrawAAConvexPolygon(pointA.position, pointB.position, pointC.position);
#endif
        Gizmos.color = Color.white;
        Gizmos.DrawLine(pointA.position, pointB.position);
        Gizmos.DrawLine(pointB.position, pointC.position);
        Gizmos.DrawLine(pointC.position, pointA.position);
    }

    private void DrawLineBasis()
    {
        if (pointC == null) return;

        Vector2 a = pointA.position;
        Vector2 dir = ((Vector2)pointB.position - a).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x);
        Vector2 c = pointC.position;

        // the (infinite) line
        Gizmos.color = Color.white;
        Gizmos.DrawLine(a - dir * 1000f, a + dir * 1000f);

        // red = the line's own axes (direction + normal) drawn at the red point
        DrawArrow(c, dir * arrowScale, Color.red);
        DrawArrow(c, normal * arrowScale, Color.red);

        // green = vector from the red point to its closest point on the line
        Vector2 closest = a + dir * Vector2.Dot(c - a, dir);
        DrawArrow(c, closest - c, Color.green);
    }

    private static void DrawArrow(Vector2 from, Vector2 vec, Color color)
    {
        if (vec.sqrMagnitude < 0.0001f) return;
        Gizmos.color = color;
        Vector2 to = from + vec;
        Gizmos.DrawLine(from, to);

        Vector2 back = -vec.normalized * 0.25f;
        Gizmos.DrawLine(to, to + Rotate(back, 25f));
        Gizmos.DrawLine(to, to + Rotate(back, -25f));
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(r), sin = Mathf.Sin(r);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }
}
