using UnityEngine;

// Chases the rickshaw from behind and widens the view as it speeds up.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 6.8f, height = 4.2f, baseFov = 60f;
    Camera cam;
    RickshawController car;

    void Start() { cam = GetComponent<Camera>(); car = target.GetComponent<RickshawController>(); }

    void LateUpdate()
    {
        Vector3 want = target.position - target.forward * distance + Vector3.up * height;
        transform.position = Vector3.Lerp(transform.position, want, Time.deltaTime * 6f);
        Vector3 look = target.position + target.forward * 8f + Vector3.up * 2.1f;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look - transform.position), Time.deltaTime * 8f);
        if (cam != null && car != null) cam.fieldOfView = baseFov + Mathf.Min(car.Speed, 19f) * 0.55f;
    }
}