using UnityEngine;

public sealed class HeadLockedMenu : MonoBehaviour
{
    public Transform headCamera;
    public float distance = 1f;
    public float heightOffset = -0.1f;

    private void LateUpdate()
    {
        if (headCamera == null)
            return;

        Vector3 position = headCamera.position + headCamera.forward * distance;
        position.y += heightOffset;
        transform.SetPositionAndRotation(position,
            Quaternion.LookRotation(position - headCamera.position, headCamera.up));
    }
}
