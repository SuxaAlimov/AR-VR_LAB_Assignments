using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class Lab11DesktopView : MonoBehaviour
{
    private CharacterController controller;
    private float yaw;
    private float pitch;
    private float nextPushTime;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void SetSpawn(ulong playerId)
    {
        bool hostSide = playerId % 2 == 0;
        Vector3 position = new Vector3(hostSide ? -1.35f : 1.35f, 1.65f, hostSide ? -2.8f : 2.8f);
        Vector3 direction = -position;
        direction.y = 0f;
        controller.enabled = false;
        yaw = Quaternion.LookRotation(direction).eulerAngles.y;
        pitch = 8f;
        transform.SetPositionAndRotation(position, Quaternion.Euler(pitch, yaw, 0f));
        controller.enabled = true;
    }

    private void Update()
    {
        var manager = NetworkManager.Singleton;
        var keyboard = Keyboard.current;
        if (manager == null || !manager.IsConnectedClient || keyboard == null || !Application.isFocused)
            return;

        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue() * 0.15f;
            yaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -65f, 65f);
        }

        Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 input = new(
            (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0), 0f,
            (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
        Vector3 movement = heading * Vector3.ClampMagnitude(input, 1f) * 2.6f;
        controller.Move((movement + Vector3.down * 2f) * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Time.unscaledTime < nextPushTime || Mathf.Abs(hit.moveDirection.y) > 0.75f)
            return;

        if (hit.collider.TryGetComponent<PushableCrateNetwork>(out var crate))
        {
            nextPushTime = Time.unscaledTime + 0.13f;
            crate.RequestPush();
        }
    }
}
