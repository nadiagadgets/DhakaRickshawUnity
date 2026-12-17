using System.Collections.Generic;
using UnityEngine;

// Builds the whole city from simple shapes: roads, blocks, buildings, trees, signals and traffic.
public class CityBuilder : MonoBehaviour
{
    public const int N = 6;
    public const float S = 44f;
    public const float HALF = 8f;
    public static CityBuilder Instance;
    public int carCount = 24;
    public int seed = 7;

    public static Vector3 Node(Vector2Int n) { return new Vector3(n.x * S, 0f, n.y * S); }
    public static bool InMap(Vector2Int n) { return n.x >= 0 && n.y >= 0 && n.x <= N && n.y <= N; }

    public static Material Mat(Color c, float smooth = 0.15f)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        Material m = new Material(sh);
        m.color = c;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        return m;
    }

    public static GameObject Shape(PrimitiveType t, Vector3 pos, Vector3 scale, Material m, Transform parent, bool collider = false)
    {
        GameObject g = GameObject.CreatePrimitive(t);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!collider) Destroy(g.GetComponent<Collider>());
        return g;
    }

    void Awake() { Instance = this; Build(); }

    void Build()
    {
        Random.InitState(seed);
        float end = N * S;
        Material asphalt = Mat(new Color(0.30f, 0.30f, 0.33f), 0.05f);
        Material paving = Mat(new Color(0.78f, 0.45f, 0.40f));
        Material kerb = Mat(new Color(0.9f, 0.9f, 0.88f));
        Material grass = Mat(new Color(0.37f, 0.58f, 0.28f));
        Material marking = Mat(new Color(0.95f, 0.93f, 0.85f));
        Material yellow = Mat(new Color(0.95f, 0.76f, 0.19f));
        Material trunk = Mat(new Color(0.42f, 0.3f, 0.2f));
        Material[] leaves = { Mat(new Color(0.25f, 0.55f, 0.2f)), Mat(new Color(0.33f, 0.65f, 0.24f)), Mat(new Color(0.9f, 0.25f, 0.1f)) };
        Color[] paints = { new Color(0.91f, 0.86f, 0.77f), new Color(0.85f, 0.7f, 0.55f), new Color(0.72f, 0.78f, 0.84f), new Color(0.94f, 0.93f, 0.89f), new Color(0.79f, 0.53f, 0.48f) };

        Transform root = new GameObject("City").transform;
        root.SetParent(transform, false);

        Shape(PrimitiveType.Cube, new Vector3(end / 2f, -0.3f, end / 2f), new Vector3(end + 200f, 0.2f, end + 200f), grass, root, true);
        for (int i = 0; i <= N; i++)
        {
            Shape(PrimitiveType.Cube, new Vector3(i * S, -0.1f, end / 2f), new Vector3(HALF * 2f, 0.2f, end + HALF * 2f), asphalt, root, true);
            Shape(PrimitiveType.Cube, new Vector3(end / 2f, -0.09f, i * S), new Vector3(end + HALF * 2f, 0.2f, HALF * 2f), asphalt, root, true);
            for (int j = 0; j < N; j++)
                for (float k = 9f; k < S - 8f; k += 5f)
                {
                    Shape(PrimitiveType.Cube, new Vector3(i * S, 0.02f, j * S + k), new Vector3(0.18f, 0.02f, 2.2f), marking, root);
                    Shape(PrimitiveType.Cube, new Vector3(j * S + k, 0.025f, i * S), new Vector3(2.2f, 0.02f, 0.18f), marking, root);
                }
        }

        for (int i = 0; i < N; i++)
            for (int j = 0; j < N; j++)
            {
                float cx = i * S + S / 2f, cz = j * S + S / 2f, w = S - HALF * 2f;
                Shape(PrimitiveType.Cube, new Vector3(cx, 0.05f, cz), new Vector3(w, 0.3f, w), kerb, root, true);
                Shape(PrimitiveType.Cube, new Vector3(cx, 0.1f, cz), new Vector3(w - 0.6f, 0.3f, w - 0.6f), paving, root, true);
                bool park = (i * 7 + j * 3) % 11 == 4 || (i * 7 + j * 3) % 11 == 9;
                if (park)
                {
                    Shape(PrimitiveType.Cube, new Vector3(cx, 0.3f, cz), new Vector3(w - 8f, 0.1f, w - 8f), grass, root);
                    for (int n = 0; n < 12; n++)
                    {
                        float a = n * Mathf.PI / 6f;
                        MakeTree(root, new Vector3(cx + Mathf.Cos(a) * 9f, 0f, cz + Mathf.Sin(a) * 9f), 1f + Random.value * 0.3f, trunk, leaves);
                    }
                }
                else
                {
                    foreach (float dx in new[] { -5f, 5f })
                        foreach (float dz in new[] { -5f, 5f })
                        {
                            int floors = Random.Range(3, 8);
                            if (Random.value < 0.14f) floors = Random.Range(9, 14);
                            float h = floors * 2.6f;
                            Material wall = Mat(paints[Random.Range(0, paints.Length)]);
                            Shape(PrimitiveType.Cube, new Vector3(cx + dx, h / 2f + 0.25f, cz + dz), new Vector3(9.4f, h, 9.4f), wall, root, true);
                            for (int f = 1; f < floors; f++)
                                Shape(PrimitiveType.Cube, new Vector3(cx + dx, f * 2.6f + 0.9f, cz + dz), new Vector3(9.5f, 1.1f, 9.5f), Mat(new Color(0.16f, 0.24f, 0.33f), 0.6f), root);
                        }
                }
                float edge = w / 2f;
                for (int s = -1; s <= 1; s += 2)
                    for (float t = -8f; t <= 8f; t += 13f)
                    {
                        MakeTree(root, new Vector3(cx + s * (edge - 1.4f), 0f, cz + t), 0.9f, trunk, leaves);
                        MakeTree(root, new Vector3(cx + t, 0f, cz + s * (edge - 1.4f)), 0.9f, trunk, leaves);
                    }
            }

        for (int i = 0; i <= N; i++)
            for (int j = 0; j <= N; j++)
            {
                if (RoadCount(i, j) < 3) continue;
                var go = new GameObject("Signal " + i + "," + j);
                go.transform.SetParent(root, false);
                go.AddComponent<TrafficLight>().Setup(i, j);
            }

        for (int n = 0; n < carCount; n++)
        {
            var from = new Vector2Int(Random.Range(1, N), Random.Range(1, N));
            var to = from + (Random.value < 0.5f ? new Vector2Int(1, 0) : new Vector2Int(0, 1));
            TrafficCar.Spawn(root, from, to, n % 3);
        }
    }

    public static int RoadCount(int i, int j)
    {
        return (i > 0 ? 1 : 0) + (i < N ? 1 : 0) + (j > 0 ? 1 : 0) + (j < N ? 1 : 0);
    }

    void MakeTree(Transform p, Vector3 pos, float k, Material trunk, Material[] leaves)
    {
        Shape(PrimitiveType.Cylinder, pos + Vector3.up * 1.6f * k, new Vector3(0.4f * k, 1.6f * k, 0.4f * k), trunk, p);
        Material m = leaves[Random.value < 0.18f ? 2 : Random.Range(0, 2)];
        Shape(PrimitiveType.Sphere, pos + Vector3.up * 4.2f * k, new Vector3(3.6f * k, 2.8f * k, 3.6f * k), m, p);
        Shape(PrimitiveType.Sphere, pos + new Vector3(0.9f, 3.5f, 0.4f) * k, new Vector3(2.4f * k, 2f * k, 2.4f * k), m, p);
    }
}