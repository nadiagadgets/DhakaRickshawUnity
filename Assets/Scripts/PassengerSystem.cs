using UnityEngine;

// Pick up a passenger (yellow beam), then drop them at a named place (green beam) before time runs out.
public class PassengerSystem : MonoBehaviour
{
    public Transform rickshaw;
    public float timeLeft = 90f;
    public int score, trips;
    public string task = "যাত্রী তুলুন";
    public string toast = "";
    public bool gameOver;
    public Vector3 target;
    public bool picking = true;
    float toastUntil;
    GameObject beam;
    Material beamMat;
    int fare;

    static readonly string[] Places = { "নিউ মার্কেট", "শাহবাগ", "ফার্মগেট", "সদরঘাট", "গুলশান", "মিরপুর", "কমলাপুর স্টেশন", "ধানমন্ডি লেক" };
    static readonly Vector2Int[] PlaceNodes = { new Vector2Int(1, 1), new Vector2Int(3, 2), new Vector2Int(5, 1), new Vector2Int(1, 5), new Vector2Int(5, 5), new Vector2Int(0, 3), new Vector2Int(4, 4), new Vector2Int(2, 4) };
    string placeName;

    void Start()
    {
        beamMat = CityBuilder.Mat(new Color(1f, 0.77f, 0.19f, 1f));
        beam = CityBuilder.Shape(PrimitiveType.Cylinder, Vector3.zero, new Vector3(3.5f, 13f, 3.5f), beamMat, transform);
        RickshawController.OnPenalty += Penalty;
        NewPassenger();
    }

    void OnDestroy() { RickshawController.OnPenalty -= Penalty; }

    void Penalty(string text) { timeLeft = Mathf.Max(0f, timeLeft - 5f); Say(text); }
    void Say(string t) { toast = t; toastUntil = Time.time + 1.4f; }

    void NewPassenger()
    {
        Vector3 p;
        do
        {
            int road = Random.Range(0, CityBuilder.N + 1), along = Random.Range(0, CityBuilder.N);
            float a = along * CityBuilder.S + CityBuilder.S / 2f, r = road * CityBuilder.S + CityBuilder.HALF + 1f;
            p = Random.value < 0.5f ? new Vector3(r, 0, a) : new Vector3(a, 0, r);
        } while (Vector3.Distance(p, rickshaw.position) < 35f);
        SetTarget(p, true, "যাত্রী তুলুন");
    }

    void NewDestination()
    {
        int k;
        do k = Random.Range(0, Places.Length);
        while (Vector3.Distance(CityBuilder.Node(PlaceNodes[k]), rickshaw.position) < 50f);
        Vector3 p = CityBuilder.Node(PlaceNodes[k]);
        fare = Mathf.RoundToInt((Mathf.Abs(p.x - rickshaw.position.x) + Mathf.Abs(p.z - rickshaw.position.z)) / 4f) * 2;
        placeName = Places[k];
        SetTarget(p, false, "যান: " + placeName);
    }

    void SetTarget(Vector3 p, bool pick, string text)
    {
        target = p; picking = pick; task = text;
        beam.transform.position = p + Vector3.up * 6.5f;
        beamMat.color = pick ? new Color(1f, 0.77f, 0.19f) : new Color(0.12f, 0.75f, 0.45f);
    }

    void Update()
    {
        if (gameOver) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) { gameOver = true; beam.SetActive(false); return; }
        Vector3 d = rickshaw.position - target; d.y = 0;
        if (d.magnitude < (picking ? CityBuilder.HALF + 4f : 7f))
        {
            if (picking) { Say("যাত্রী উঠেছে"); NewDestination(); }
            else { score += fare; trips++; timeLeft = Mathf.Min(120f, timeLeft + 12f + fare / 3); Say("+৳ " + fare); NewPassenger(); }
        }
        if (Time.time > toastUntil) toast = "";
    }

    public void Restart()
    {
        timeLeft = 90f; score = 0; trips = 0; gameOver = false; beam.SetActive(true);
        NewPassenger();
    }
}