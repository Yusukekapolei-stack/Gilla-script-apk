
using UnityEngine;

public class TeleportController : MonoBehaviour
{
    public bool teleportEnabled = true;

    public void TeleportTo(Vector3 destination)
    {
        if (!teleportEnabled)
            return;

        transform.position = destination;
    }

    public void ToggleTeleport()
    {
        teleportEnabled = !teleportEnabled;
    }
}
