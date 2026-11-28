using UnityEngine;

#if UNITY_EDITOR
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine.InputSystem;
using UnityEngine.XR;
#endif

public sealed class Lab4DesktopGrab : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private Grabbable grabbable;
    [SerializeField] private Collider grabCollider;

    private const int MousePointer = -4004;
    private readonly List<XRDisplaySubsystem> displays = new();
    private Camera previewCamera;
    private Plane dragPlane;
    private Pose pointerPose;
    private bool held;

    private void Update()
    {
        SubsystemManager.GetSubsystems(displays);
        foreach (var display in displays)
        {
            if (display.running)
            {
                StopPreview();
                return;
            }
        }

        if (previewCamera == null)
        {
            var cameraObject = new GameObject("Lab 4 Desktop Preview");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.transform.SetPositionAndRotation(
                new Vector3(0f, 1.65f, -0.9f),
                Quaternion.LookRotation(new Vector3(0f, 1.05f, 0.88f) -
                                        new Vector3(0f, 1.65f, -0.9f)));
            previewCamera = cameraObject.AddComponent<Camera>();
            previewCamera.stereoTargetEye = StereoTargetEyeMask.None;
            previewCamera.depth = 100;
            previewCamera.nearClipPlane = 0.05f;
        }

        var mouse = Mouse.current;
        if (mouse == null || !Application.isFocused)
        {
            Release();
            return;
        }

        Ray ray = previewCamera.ScreenPointToRay(mouse.position.ReadValue());
        if (held)
        {
            if (!mouse.leftButton.isPressed)
            {
                Release();
            }
            else if (dragPlane.Raycast(ray, out float distance))
            {
                pointerPose.position = ray.GetPoint(distance);
                Send(PointerEventType.Move);
            }
        }
        else if (mouse.leftButton.wasPressedThisFrame &&
                 grabCollider.Raycast(ray, out var hit, 20f))
        {
            pointerPose = new Pose(hit.point, previewCamera.transform.rotation);
            dragPlane = new Plane(previewCamera.transform.forward, hit.point);
            held = true;
            Send(PointerEventType.Hover);
            Send(PointerEventType.Select);
        }
    }

    private void Send(PointerEventType type)
    {
        grabbable.ProcessPointerEvent(new PointerEvent(MousePointer, type, pointerPose));
    }

    private void Release()
    {
        if (!held)
            return;

        held = false;
        if (grabbable != null && grabbable.isActiveAndEnabled)
        {
            Send(PointerEventType.Unselect);
            Send(PointerEventType.Unhover);
        }
    }

    private void OnDisable()
    {
        StopPreview();
    }

    private void StopPreview()
    {
        Release();
        if (previewCamera != null)
        {
            previewCamera.enabled = false;
            Destroy(previewCamera.gameObject);
            previewCamera = null;
        }
    }
#endif
}
