using UnityEngine;

// Starts the whole game by itself in any scene when you press Play. No setup in the editor is needed.
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        Camera old = Camera.main;
        if (old != null) Object.Destroy(old.gameObject);
        foreach (var l in Object.FindObjectsOfType<Light>()) Object.Destroy(l.gameObject);

        new GameObject("City").AddComponent<CityBuilder>();

        var sunGo = new GameObject("Sun");
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional; sun.color = new Color(1f, 0.94f, 0.82f); sun.intensity = 1.2f; sun.shadows = LightShadows.Soft;
        sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.68f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(0.81f, 0.9f, 0.97f); RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 80f; RenderSettings.fogEndDistance = 230f;

        GameObject car = BuildRickshaw();
        car.transform.position = new Vector3(CityBuilder.S * 2 + 5.8f, 0.3f, CityBuilder.S * 2 + 16f);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.45f, 0.72f, 0.94f); cam.farClipPlane = 400f;
        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<CameraFollow>().target = car.transform;

        var rules = new GameObject("Game");
        var ps = rules.AddComponent<PassengerSystem>(); ps.rickshaw = car.transform;
        var hud = rules.AddComponent<GameHud>(); hud.game = ps; hud.car = car.GetComponent<RickshawController>();
    }

    static GameObject BuildRickshaw()
    {
        var r = new GameObject("Rickshaw");
        Material red = CityBuilder.Mat(new Color(0.8f, 0.12f, 0.2f), 0.4f), blue = CityBuilder.Mat(new Color(0.09f, 0.28f, 0.78f), 0.4f);
        Material green = CityBuilder.Mat(new Color(0.07f, 0.5f, 0.25f), 0.4f), yellow = CityBuilder.Mat(new Color(1f, 0.78f, 0.12f)), steel = CityBuilder.Mat(new Color(0.85f, 0.87f, 0.9f), 0.6f), black = CityBuilder.Mat(new Color(0.08f, 0.08f, 0.1f));
        var rb = r.AddComponent<Rigidbody>();
        var box = r.AddComponent<BoxCollider>(); box.size = new Vector3(1.8f, 1.8f, 3.2f); box.center = new Vector3(0f, 1f, 0f);
        r.AddComponent<RickshawController>();
        Transform t = r.transform;
        P(PrimitiveType.Cube, t, new Vector3(0, 0.75f, 0.55f), new Vector3(1.3f, 0.12f, 1.2f), blue);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.0f, 0.75f), new Vector3(1.25f, 0.45f, 0.8f), green);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.3f, 0.65f), new Vector3(1.15f, 0.2f, 0.65f), red);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.6f, 1.05f), new Vector3(1.15f, 0.7f, 0.18f), red);
        var hood = P(PrimitiveType.Cylinder, t, new Vector3(0, 1.95f, 0.8f), new Vector3(1.55f, 0.65f, 1.55f), blue);
        hood.localRotation = Quaternion.Euler(0, 0, 90f); hood.localScale = new Vector3(1.4f, 0.65f, 1.4f);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.5f, 1.2f), new Vector3(1.3f, 0.9f, 0.1f), green);
        P(PrimitiveType.Cube, t, new Vector3(0, 2.25f, 1.6f), new Vector3(1.5f, 0.12f, 0.12f), yellow);
        P(PrimitiveType.Cube, t, new Vector3(0, 0.75f, -0.4f), new Vector3(0.08f, 0.08f, 1.9f), steel);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.3f, -1.2f), new Vector3(0.9f, 0.05f, 0.05f), steel);
        P(PrimitiveType.Cube, t, new Vector3(0, 1.45f, -0.3f), new Vector3(0.3f, 0.08f, 0.4f), black);
        P(PrimitiveType.Capsule, t, new Vector3(0, 1.85f, -0.5f), new Vector3(0.5f, 0.55f, 0.4f), CityBuilder.Mat(new Color(0.18f, 0.43f, 0.62f)));
        P(PrimitiveType.Sphere, t, new Vector3(0, 2.5f, -0.6f), new Vector3(0.32f, 0.36f, 0.32f), CityBuilder.Mat(new Color(0.61f, 0.4f, 0.27f)));
        Wheel(t, "Wheel0", new Vector3(-0.8f, 0.5f, 0.9f), 1.0f, black, steel);
        Wheel(t, "Wheel1", new Vector3(0.8f, 0.5f, 0.9f), 1.0f, black, steel);
        Wheel(t, "Wheel2", new Vector3(0f, 0.5f, -1.4f), 1.0f, black, steel);
        return r;
    }

    static Transform P(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material m)
    {
        var g = GameObject.CreatePrimitive(type);
        Object.Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false); g.transform.localPosition = pos; g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g.transform;
    }

    static void Wheel(Transform parent, string name, Vector3 pos, float size, Material tyre, Material rim)
    {
        var w = new GameObject(name).transform; w.SetParent(parent, false); w.localPosition = pos;
        var tr = P(PrimitiveType.Cylinder, w, Vector3.zero, new Vector3(1f, 0.1f, 1f) * size, tyre); tr.localRotation = Quaternion.Euler(0, 0, 90f);
        var rm = P(PrimitiveType.Cylinder, w, Vector3.zero, new Vector3(0.7f, 0.12f, 0.7f) * size, rim); rm.localRotation = Quaternion.Euler(0, 0, 90f);
        P(PrimitiveType.Cube, w, Vector3.zero, new Vector3(0.14f, 0.9f * size, 0.04f), rim);
    }
}