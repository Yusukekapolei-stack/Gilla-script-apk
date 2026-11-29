
using UnityEngine;
using UnityEngine.XR;

public class QuestControllerInput : MonoBehaviour
{
    public InputDevice leftController;
    public InputDevice rightController;

    public bool FlightButtonPressed { get; private set; }
    public bool TeleportButtonPressed { get; private set; }

    void Update()
    {
        if (!leftController.isValid)
            leftController = InputDevices.GetDeviceAtXRNode(
                XRNode.LeftHand);

        if (!rightController.isValid)
            rightController = InputDevices.GetDeviceAtXRNode(
                XRNode.RightHand);

        bool primaryButton;
        bool secondaryButton;

        FlightButtonPressed =
            leftController.TryGetFeatureValue(
                CommonUsages.primaryButton,
                out primaryButton) && primaryButton;

        TeleportButtonPressed =
            rightController.TryGetFeatureValue(
                CommonUsages.primaryButton,
                out secondaryButton) && secondaryButton;
    }
}
