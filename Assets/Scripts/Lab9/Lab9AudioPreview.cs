using UnityEngine;
using UnityEngine.InputSystem;

public sealed class Lab9AudioPreview : MonoBehaviour
{
    [SerializeField] private AudioCue cue;
    [SerializeField] private ControllerHaptics haptics;

    private Camera preview;
    private string condition = "Both";

    private void LateUpdate()
    {
        if (!Application.isEditor)
            return;

        if (preview == null)
        {
            var cameraObject = GameObject.Find("Lab 4 Desktop Preview");
            if (cameraObject == null)
                return;

            preview = cameraObject.GetComponent<Camera>();
            if (!cameraObject.TryGetComponent<AudioListener>(out _))
                cameraObject.AddComponent<AudioListener>();
        }

        var keys = Keyboard.current;
        if (keys == null)
            return;

        if (keys.digit1Key.wasPressedThisFrame)
            SetCondition(false, false, "Neither");
        else if (keys.digit2Key.wasPressedThisFrame)
            SetCondition(true, false, "Audio only");
        else if (keys.digit3Key.wasPressedThisFrame)
            SetCondition(true, true, "Both");

        float turn = (keys.eKey.isPressed ? 1 : 0) - (keys.qKey.isPressed ? 1 : 0);
        preview.transform.Rotate(Vector3.up, turn * 85f * Time.deltaTime, Space.World);
        Vector3 forward = Vector3.ProjectOnPlane(preview.transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(preview.transform.right, Vector3.up).normalized;
        Vector3 movement = forward * ((keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0)) +
                           right * ((keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0));
        preview.transform.position += Vector3.ClampMagnitude(movement, 1f) * (2f * Time.deltaTime);

        if (keys.spaceKey.wasPressedThisFrame)
            cue.PlayCue();
    }

    private void SetCondition(bool audio, bool vibration, string label)
    {
        cue.enabled = audio;
        haptics.enabled = vibration;
        condition = label;
    }

    private void OnGUI()
    {
        if (preview != null)
        {
            GUI.Box(new Rect(12, 12, 380, 45),
                $"Feedback: {condition}   |   1 Neither   2 Audio   3 Both\nLMB Grab   |   WASD Move   Q/E Turn   |   Space Audio test");
        }
    }
}
