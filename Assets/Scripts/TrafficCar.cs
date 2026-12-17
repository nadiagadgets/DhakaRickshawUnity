using UnityEngine;

// Cars drive junction to junction on the left, stop at a red or yellow light and queue behind each other.
public class TrafficCar : MonoBehaviour
{
    public Vector2Int from, to;
    public float speed = 6f;
    float t, len, lane = 2.8f, size = 2.4f;
    Vector2Int prev;

    public static void Spawn(Transform parent, Vector2Int from, Vector2Int to, int kind)
    {
        var g = new GameObject("Car " + kind);
        g.transform.SetParent(parent, false);
        Color[] paints = { new Color(0.75f, 0.13f, 0.18f), new Color(0.07f, 0.45f, 0.31f), new Color(0.95f, 0.95f, 0.95f), new Color(0.18f, 0.37f, 0.56f) };
        Color body = kind == 1 ? new Color(0.07f, 0.45f, 0.31f) : paints[Random.Range(0, paints.Length)];
        var c = g.AddComponent<TrafficCar>();
        c.from = from; c.to = to; c.t = Random.value * 0.6f;
        c.speed = kind == 0 ? 6f : 5f + Random.value * 3f;
        c.lane = kind == 1 ? 5.8f : 2.8f;
        float length = kind == 0 ? 8f : (kind == 1 ? 3.2f : 4.4f), width = kind == 0 ? 2.6f : (kind == 1 ? 1.5f : 2f);
        c.size = length / 2f + 0.3f;
        var box = g.AddComponent<BoxCollider>();
        box.size = new Vector3(width, 1.8f, length); box.center = Vector3.up * 1.1f;
        CityBuilder.Shape(PrimitiveType.Cube, g.transform.position + Vector3.up * 1.0f, new Vector3(width, 1.2f, length), CityBuilder.Mat(body, 0.5f), g.transform);
        CityBuilder.Shape(PrimitiveType.Cube, g.transform.position + Vector3.up * 1.8f, new Vector3(width * 0.9f, 0.7f, length * 0.55f), CityBuilder.Mat(new Color(0.2f, 0.3f, 0.4f), 0.7f), g.transform);
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -0.35f, 0.35f })
            {
                var w = CityBuilder.Shape(PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.7f, 0.12f, 0.7f), CityBuilder.Mat(Color.black, 0.2f), g.transform);
                w.transform.localPosition = new Vector3(sx * width / 2f, 0.4f, sz * length);
                w.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
        g.transform.position = c.PositionNow();
    }

    Vector3 PositionNow()
    {
        Vector3 a = CityBuilder.Node(from), b = CityBuilder.Node(to);
        len = (b - a).magnitude;
        Vector3 d = (b - a).normalized, right = Vector3.Cross(Vector3.up, d);
        return Vector3.Lerp(a, b, t) - right * lane;
    }

    void Update()
    {
        Vector3 a = CityBuilder.Node(from), b = CityBuilder.Node(to);
        Vector3 dir = (b - a).normalized;
        len = (b - a).magnitude;
        float remaining = (1f - t) * len, stopAt = CityBuilder.HALF + 3.6f + size;
        bool hold = false;

        int axis = Mathf.Abs(dir.x) > 0.5f ? 1 : 0;
        if (remaining <= stopAt + 0.3f && remaining > stopAt - 4f && TrafficLight.StateFor(to.x, to.y, axis) != TrafficLight.Phase.Green) hold = true;

        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 1f + dir * (size + 0.1f);
        if (Physics.Raycast(origin, dir, out hit, 4f) && hit.collider.GetComponentInParent<Rigidbody>() != null) hold = true;
        if (Physics.Raycast(origin, dir, out hit, 4f) && hit.collider.GetComponentInParent<TrafficCar>() != null) hold = true;

        if (!hold) t += speed * Time.deltaTime / len;
        if (t >= 1f) { t -= 1f; Advance(); }

        Vector3 pos = PositionNow();
        Vector3 fwd = (CityBuilder.Node(to) - CityBuilder.Node(from)).normalized;
        transform.position = Vector3.Lerp(transform.position, pos, Mathf.Min(1f, Time.deltaTime * 8f));
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(fwd), Mathf.Min(1f, Time.deltaTime * 6f));
    }

    void Advance()
    {
        prev = from; from = to;
        Vector2Int[] dirs = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
        for (int tries = 0; tries < 12; tries++)
        {
            var n = from + dirs[Random.Range(0, 4)];
            if (n != prev && CityBuilder.InMap(n)) { to = n; return; }
        }
        to = prev;
    }
}