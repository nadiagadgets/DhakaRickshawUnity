using UnityEngine;

// A signal head at each junction corner. Axis 0 runs along Z, axis 1 along X.
public class TrafficLight : MonoBehaviour
{
    public enum Phase { Green, Yellow, Red }
    const float Cycle = 18f;
    int i, j;
    Renderer lamp0, lamp1;

    public static float Offset(int i, int j) { return (i * 3 + j * 5) % 18; }

    public static Phase StateFor(int i, int j, int axis)
    {
        if (CityBuilder.RoadCount(i, j) < 3) return Phase.Green;
        float t = (Time.time + Offset(i, j) + axis * 9f) % Cycle;
        return t < 7f ? Phase.Green : (t < 8.5f ? Phase.Yellow : Phase.Red);
    }

    public static Color ColorOf(Phase p)
    {
        return p == Phase.Green ? new Color(0.1f, 1f, 0.4f) : (p == Phase.Yellow ? new Color(1f, 0.8f, 0f) : new Color(1f, 0.15f, 0.1f));
    }

    public void Setup(int ci, int cj)
    {
        i = ci; j = cj;
        float r = CityBuilder.HALF + 0.6f;
        Material dark = CityBuilder.Mat(new Color(0.1f, 0.1f, 0.11f));
        lamp0 = Pole(new Vector3(i * CityBuilder.S + r, 0, j * CityBuilder.S - r), dark);
        lamp1 = Pole(new Vector3(i * CityBuilder.S - r, 0, j * CityBuilder.S + r), dark);
    }

    Renderer Pole(Vector3 p, Material dark)
    {
        CityBuilder.Shape(PrimitiveType.Cylinder, p + Vector3.up * 1.8f, new Vector3(0.18f, 1.8f, 0.18f), dark, transform);
        CityBuilder.Shape(PrimitiveType.Cube, p + Vector3.up * 4f, new Vector3(0.5f, 1.4f, 0.5f), dark, transform);
        var bulb = CityBuilder.Shape(PrimitiveType.Sphere, p + Vector3.up * 4f + Vector3.back * 0.3f, Vector3.one * 0.4f, CityBuilder.Mat(Color.green), transform);
        return bulb.GetComponent<Renderer>();
    }

    void Update()
    {
        Paint(lamp0, StateFor(i, j, 0));
        Paint(lamp1, StateFor(i, j, 1));
    }

    static void Paint(Renderer r, Phase p)
    {
        Color c = ColorOf(p);
        r.material.color = c;
        r.material.EnableKeyword("_EMISSION");
        if (r.material.HasProperty("_EmissionColor")) r.material.SetColor("_EmissionColor", c * 2f);
    }
}