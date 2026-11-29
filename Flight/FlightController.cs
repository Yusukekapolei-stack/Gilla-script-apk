
using UnityEngine;

public class FlightController : MonoBehaviour
{
    public float flightSpeed = 3f;
    public bool flightEnabled = false;

    public void ToggleFlight()
    {
        flightEnabled = !flightEnabled;
    }

    public void Fly(Vector3 direction)
    {
        if (!flightEnabled) return;

        transform.position +=
            direction.normalized *
            flightSpeed *
            Time.deltaTime;
    }
}
