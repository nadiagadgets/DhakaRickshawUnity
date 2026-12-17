using UnityEngine;

// A simple on-screen display and touch buttons drawn with OnGUI, so no UI setup is needed.
public class GameHud : MonoBehaviour
{
    public PassengerSystem game;
    public RickshawController car;
    GUIStyle big, small, toastStyle;
    Texture2D bg;

    void Start()
    {
        bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0.05f, 0.1f, 0.17f, 0.85f)); bg.Apply();
    }

    void OnGUI()
    {
        float u = Screen.height / 540f;
        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            small = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.white } };
            toastStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.77f, 0.19f) } };
        }
        big.fontSize = Mathf.RoundToInt(22 * u); small.fontSize = Mathf.RoundToInt(16 * u); toastStyle.fontSize = Mathf.RoundToInt(34 * u);

        GUI.DrawTexture(new Rect(Screen.width - 250 * u, 10 * u, 240 * u, 118 * u), bg);
        GUI.Label(new Rect(Screen.width - 240 * u, 14 * u, 230 * u, 30 * u), "৳ " + game.score + "   ⏱ " + Mathf.CeilToInt(game.timeLeft), big);
        GUI.Label(new Rect(Screen.width - 240 * u, 48 * u, 230 * u, 28 * u), "মূল মিশন", small);
        GUI.Label(new Rect(Screen.width - 240 * u, 72 * u, 230 * u, 28 * u), game.task, big);
        Vector3 p = car.transform.position;
        int i = Mathf.RoundToInt(p.x / CityBuilder.S), j = Mathf.RoundToInt(p.z / CityBuilder.S);
        int axis = Mathf.Abs(car.transform.forward.x) > Mathf.Abs(car.transform.forward.z) ? 1 : 0;
        GUI.Label(new Rect(Screen.width - 240 * u, 98 * u, 230 * u, 28 * u), "সিগন্যাল: " + Name(TrafficLight.StateFor(i, j, axis)), small);
        if (game.toast != "") GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 60 * u), game.toast, toastStyle);

        RickshawController.TouchGas = GUI.RepeatButton(new Rect(Screen.width - 150 * u, Screen.height - 190 * u, 130 * u, 80 * u), "▲");
        RickshawController.TouchBrake = GUI.RepeatButton(new Rect(Screen.width - 150 * u, Screen.height - 100 * u, 130 * u, 80 * u), "ব্রেক");
        RickshawController.TouchBoost = GUI.RepeatButton(new Rect(Screen.width - 290 * u, Screen.height - 100 * u, 130 * u, 80 * u), "⚡");
        bool l = GUI.RepeatButton(new Rect(20 * u, Screen.height - 100 * u, 110 * u, 80 * u), "◀");
        bool r = GUI.RepeatButton(new Rect(140 * u, Screen.height - 100 * u, 110 * u, 80 * u), "▶");
        RickshawController.TouchSteer = (r ? 1f : 0f) - (l ? 1f : 0f);

        if (game.gameOver)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), bg);
            GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, 60 * u), "সময় শেষ! " + game.trips + "টি ট্রিপে আয় ৳ " + game.score, toastStyle);
            if (GUI.Button(new Rect(Screen.width / 2 - 120 * u, Screen.height * 0.5f, 240 * u, 70 * u), "আবার খেলুন")) game.Restart();
        }
    }

    static string Name(TrafficLight.Phase p) { return p == TrafficLight.Phase.Green ? "সবুজ, চলুন" : (p == TrafficLight.Phase.Yellow ? "হলুদ, সাবধান" : "লাল, থামুন"); }
}