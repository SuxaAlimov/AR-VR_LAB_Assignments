using UnityEngine;
using UnityEngine.XR;

public sealed class ControllerHaptics : MonoBehaviour
{
    public XRNode controllerNode = XRNode.RightHand;
    [Range(0f, 1f)] public float amplitude = 0.6f;
    [Min(0f)] public float duration = 0.15f;

    public void PlayHapticPulse()
    {
        if (!isActiveAndEnabled)
            return;

        var device = InputDevices.GetDeviceAtXRNode(controllerNode);
        if (device.isValid && device.TryGetHapticCapabilities(out var caps) &&
            caps.supportsImpulse && caps.numChannels > 0)
        {
            device.SendHapticImpulse(0, amplitude, duration);
        }
    }
}
