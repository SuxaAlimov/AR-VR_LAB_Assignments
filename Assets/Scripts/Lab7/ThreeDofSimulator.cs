using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class ThreeDofSimulator : MonoBehaviour
{
    public Transform xrRig;
    public Transform trackedCamera;
    public bool simulate3Dof;

    private Vector3 lockedPosition;
    private Vector3 translationCorrection;
    private bool locked;

    public Vector3 TranslationCorrection => translationCorrection;

    private void LateUpdate()
    {
        if (!simulate3Dof)
        {
            RemoveCorrection();
            return;
        }

        if (!locked)
        {
            lockedPosition = trackedCamera.position;
            locked = true;
        }

        // Counter rig movement and room-scale head translation without changing the camera's rotation.
        Vector3 correction = lockedPosition - trackedCamera.position;
        xrRig.position += correction;
        translationCorrection += correction;
    }

    private void OnDisable()
    {
        RemoveCorrection();
    }

    private void RemoveCorrection()
    {
        if (!locked)
            return;

        if (xrRig != null)
            xrRig.position -= translationCorrection;
        translationCorrection = Vector3.zero;
        locked = false;
    }
}
