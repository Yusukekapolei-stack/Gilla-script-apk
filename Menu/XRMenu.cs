
using UnityEngine;

public class XRMenu : MonoBehaviour
{
    public FlightController flight;
    public TeleportController teleport;

    public void ToggleFlight()
    {
        if (flight != null)
            flight.ToggleFlight();
    }

    public void ToggleTeleport()
    {
        if (teleport != null)
            teleport.ToggleTeleport();
    }
}
