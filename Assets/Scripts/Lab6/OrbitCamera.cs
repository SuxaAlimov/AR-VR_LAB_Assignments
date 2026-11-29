using UnityEngine;
using UnityEngine.InputSystem;

public sealed class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 0.16f;
    public float minPitch = -12f;
    public float maxPitch = 60f;
    public LayerMask obstructionMask;

    private float yaw;
    private float pitch = 18f;

    private void LateUpdate()
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
        }

        Vector3 pivot = target.position + Vector3.up * (height * 0.5f);
        Vector3 offset = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back;
        float followDistance = distance;
        if (Physics.SphereCast(pivot, 0.12f, offset, out var hit, distance,
                obstructionMask, QueryTriggerInteraction.Ignore))
        {
            followDistance = Mathf.Max(0.15f, hit.distance - 0.06f);
        }

        transform.SetPositionAndRotation(pivot + offset * followDistance,
            Quaternion.LookRotation(-offset, Vector3.up));
    }
}
