using UnityEngine;

[DefaultExecutionOrder(120)]
public sealed class TrackingLossDetector : MonoBehaviour
{
    public Transform trackedCamera;
    public ThreeDofSimulator threeDof;
    public float maxPlausibleSpeed = 8f;

    private Vector3 lastPosition;
    private bool hasLastPosition;
    private bool wasLocked;

    private void LateUpdate()
    {
        if (trackedCamera == null)
            return;

        Vector3 pose = trackedCamera.position;
        bool locked = threeDof != null && threeDof.simulate3Dof;
        if (locked)
            pose -= threeDof.TranslationCorrection;

        float deltaTime = Time.unscaledDeltaTime;
        if (hasLastPosition && locked == wasLocked && deltaTime > 0f)
        {
            float speed = Vector3.Distance(lastPosition, pose) / deltaTime;
            if (speed > maxPlausibleSpeed)
                Debug.LogWarning($"Possible tracking loss: implied speed {speed:F1} m/s this frame.", this);
        }

        lastPosition = pose;
        hasLastPosition = true;
        wasLocked = locked;
    }
}
