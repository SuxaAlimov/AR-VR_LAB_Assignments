using TMPro;
using UnityEngine;

[DefaultExecutionOrder(110)]
public sealed class PoseReadout : MonoBehaviour
{
    public Transform trackedCamera;
    public TMP_Text readoutText;

    private void LateUpdate()
    {
        if (trackedCamera == null || readoutText == null)
            return;

        Vector3 pos = trackedCamera.position;
        Vector3 rot = trackedCamera.eulerAngles;
        readoutText.text = $"Position (m)   X {pos.x:F2}   Y {pos.y:F2}   Z {pos.z:F2}\n" +
                           $"Rotation (°)   Pitch {rot.x:F1}   Yaw {rot.y:F1}   Roll {rot.z:F1}";
    }
}
