using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Lab7View))]
public sealed class Lab10Passthrough : MonoBehaviour
{
    [SerializeField] private GameObject passthroughLayer;
    [SerializeField] private GameObject desktopStage;
    [SerializeField] private Renderer standInWall;
    [SerializeField] private Material depthOnlyMaterial;
    [SerializeField] private GameObject testCube;

    private bool desktop;
    private Material opaqueMaterial;
    private int displayMode;

    private void Start()
    {
        var view = GetComponent<Lab7View>();
        desktop = view.IsDesktop;
        passthroughLayer.SetActive(!desktop);
        if (desktopStage != null)
            desktopStage.SetActive(desktop);

        if (standInWall != null)
        {
            opaqueMaterial = standInWall.sharedMaterial;
            if (desktop)
                ApplyDisplayMode(0);
        }

        if (!desktop)
        {
            view.ViewCamera.clearFlags = CameraClearFlags.SolidColor;
            view.ViewCamera.backgroundColor = Color.clear;
        }

        if (!desktop && testCube != null)
        {
            var cameraTransform = view.ViewCamera.transform;
            testCube.transform.position = cameraTransform.position + cameraTransform.forward * 2.8f;
        }
    }

    private void Update()
    {
        if (!desktop || standInWall == null)
            return;

        var keys = Keyboard.current;
        if (keys != null && keys.pKey.wasPressedThisFrame)
            ApplyDisplayMode((displayMode + 1) % 3);
    }

    private void ApplyDisplayMode(int mode)
    {
        displayMode = mode;
        standInWall.enabled = mode != 2;
        standInWall.sharedMaterial = mode == 1 ? depthOnlyMaterial : opaqueMaterial;
    }

    private void OnGUI()
    {
        if (!desktop || standInWall == null)
            return;

        string label = displayMode switch
        {
            0 => "Opaque wall",
            1 => "Depth-only wall",
            _ => "Occluder off"
        };
        GUI.Box(new Rect(12, 43, 460, 26), $"{label}   |   P switches the wall display mode");
    }
}
