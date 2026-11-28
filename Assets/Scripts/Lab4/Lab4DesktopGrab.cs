using UnityEngine;

#if UNITY_EDITOR
using Oculus.Interaction;
using UnityEngine.InputSystem;
#endif

public sealed class Lab4DesktopGrab : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private bool desktopPreview = true;
    [SerializeField] private GameObject xrRig;
    [SerializeField] private Grabbable grabbable;
    [SerializeField] private Collider grabCollider;

    private const int MousePointer = -4004;
    private Camera previewCamera;
    private Plane dragPlane;
    private Pose pointerPose;
    private bool held;
    private bool restoreRig;

    private void Start()
    {
        if (!desktopPreview)
            return;

        restoreRig = xrRig.activeSelf;
        xrRig.SetActive(false);

        var cameraObject = new GameObject("Lab 4 Desktop Preview");
        var cameraPosition = new Vector3(0f, 1.65f, -0.9f);
        var lookAt = new Vector3(0f, 1.05f, 0.88f);
        cameraObject.transform.SetPositionAndRotation(
            cameraPosition, Quaternion.LookRotation(lookAt - cameraPosition));

        previewCamera = cameraObject.AddComponent<Camera>();
        previewCamera.stereoTargetEye = StereoTargetEyeMask.None;
        previewCamera.depth = 100;
        previewCamera.nearClipPlane = 0.05f;
    }

    private void Update()
    {
        if (previewCamera == null)
            return;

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
        Release();
        if (previewCamera != null)
        {
            previewCamera.enabled = false;
            Destroy(previewCamera.gameObject);
            previewCamera = null;
        }

        if (restoreRig && xrRig != null)
        {
            xrRig.SetActive(true);
            restoreRig = false;
        }
    }
#endif
}
