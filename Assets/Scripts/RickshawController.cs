using UnityEngine;

// Drives the player's rickshaw. Uses the classic Input Manager (Edit > Project Settings > Player > Active Input Handling: Both).
[RequireComponent(typeof(Rigidbody))]
public class RickshawController : MonoBehaviour
{
    public float topSpeed = 13f, boostSpeed = 19f, accel = 8f, brakePower = 36f, turnRate = 85f;
    public static bool TouchGas, TouchBrake, TouchBoost;
    public static float TouchSteer;
    public static event System.Action<string> OnPenalty;
    public float Speed { get; private set; }

    Rigidbody rb;
    Transform[] wheels;
    float redCooldown;
    bool wasInside;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.mass = 150f;
        wheels = new Transform[3];
        for (int k = 0; k < 3; k++) wheels[k] = transform.Find("Wheel" + k);
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical"), h = Input.GetAxis("Horizontal") + TouchSteer;
        bool braking = Input.GetKey(KeyCode.Space) || v < -0.1f || TouchBrake;
        bool gas = v > 0.1f || TouchGas;
        bool boost = Input.GetKey(KeyCode.LeftShift) || TouchBoost;
        float dt = Time.fixedDeltaTime;

        Speed = Vector3.Dot(rb.velocity, transform.forward);
        if (braking) Speed -= brakePower * dt;
        else if (gas) Speed += accel * dt;
        else Speed -= 6f * dt;
        float cap = boost && !braking ? boostSpeed : topSpeed;
        Speed = Mathf.Clamp(Speed, 0f, Mathf.Max(cap, Speed - 6f * dt));

        float grip = Mathf.Clamp01(Speed / 3f);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, h * turnRate * grip * dt, 0f));
        Vector3 vel = transform.forward * Speed;
        vel.y = rb.velocity.y;
        rb.velocity = vel;

        foreach (var w in wheels) if (w != null) w.Rotate(Speed * dt * 120f, 0f, 0f, Space.Self);
        CheckRedLight();
    }

    void CheckRedLight()
    {
        redCooldown -= Time.fixedDeltaTime;
        Vector3 p = transform.position;
        int i = Mathf.RoundToInt(p.x / CityBuilder.S), j = Mathf.RoundToInt(p.z / CityBuilder.S);
        bool inside = Mathf.Abs(p.x - i * CityBuilder.S) < CityBuilder.HALF && Mathf.Abs(p.z - j * CityBuilder.S) < CityBuilder.HALF && CityBuilder.RoadCount(i, j) >= 3;
        if (inside && !wasInside && Speed > 2f && redCooldown <= 0f)
        {
            int axis = Mathf.Abs(transform.forward.x) > Mathf.Abs(transform.forward.z) ? 1 : 0;
            if (TrafficLight.StateFor(i, j, axis) == TrafficLight.Phase.Red)
            {
                redCooldown = 3f;
                if (OnPenalty != null) OnPenalty("লাল বাতি ভাঙলেন! -৫ সেকেন্ড");
            }
        }
        wasInside = inside;
    }

    void OnCollisionEnter(Collision c)
    {
        if (c.relativeVelocity.magnitude > 3f && c.gameObject.GetComponentInParent<TrafficCar>() != null && OnPenalty != null)
            OnPenalty("ধাক্কা! -৫ সেকেন্ড");
    }
}