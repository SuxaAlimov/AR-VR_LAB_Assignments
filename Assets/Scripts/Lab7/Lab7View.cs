using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-200)]
public sealed class Lab7View : MonoBehaviour
{
    [SerializeField] private GameObject metaRig;
    [SerializeField] private GameObject metaInteractions;
    [SerializeField] private Camera headsetCamera;
    [SerializeField] private bool trackingExercise;
    [SerializeField] private bool desktopPreview = true;

    [SerializeField] private string desktopInstructions;

    public Camera ViewCamera { get; private set; }
    public bool IsDesktop { get; private set; }

    private Transform motionRoot;
    private ThreeDofSimulator threeDof;
    private float yaw;
    private float pitch;
    private TMP_FontAsset runtimeFont;
    private GameObject panel;

    private void Awake()
    {
        IsDesktop = Application.isEditor && desktopPreview;
        metaInteractions.SetActive(false);
        ViewCamera = headsetCamera;
        motionRoot = metaRig.transform;
        if (IsDesktop)
        {
            metaRig.SetActive(false);
            var cameraObject = new GameObject("Lab 7 Desktop Camera");
            motionRoot = transform;
            cameraObject.transform.SetParent(motionRoot, false);
            cameraObject.transform.localPosition = Vector3.up * 1.6f;
            ViewCamera = cameraObject.AddComponent<Camera>();
            ViewCamera.stereoTargetEye = StereoTargetEyeMask.None;
            ViewCamera.nearClipPlane = 0.04f;
        }

        if (trackingExercise)
            ConfigureTrackingExercise();
    }

    private void ConfigureTrackingExercise()
    {
        threeDof = motionRoot.gameObject.AddComponent<ThreeDofSimulator>();
        threeDof.xrRig = motionRoot;
        threeDof.trackedCamera = ViewCamera.transform;

        panel = new GameObject("PoseReadoutCanvas", typeof(RectTransform), typeof(Canvas));
        panel.transform.position = new Vector3(0, 1.98f, 1.35f);
        panel.transform.localScale = Vector3.one * 0.0022f;
        panel.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        panel.GetComponent<RectTransform>().sizeDelta = new Vector2(560, 100);
        var label = new GameObject("PoseReadoutText", typeof(RectTransform));
        label.transform.SetParent(panel.transform, false);
        var readout = label.AddComponent<TextMeshProUGUI>();
        readout.rectTransform.sizeDelta = new Vector2(560, 100);
        runtimeFont = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        readout.font = runtimeFont;
        readout.fontSize = 23;
        readout.alignment = TextAlignmentOptions.Center;
        readout.color = Color.white;
        readout.raycastTarget = false;

        var pose = panel.AddComponent<PoseReadout>();
        pose.trackedCamera = ViewCamera.transform;
        pose.readoutText = readout;
        var detector = panel.AddComponent<TrackingLossDetector>();
        detector.trackedCamera = ViewCamera.transform;
        detector.threeDof = threeDof;
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null)
            return;

        if (IsDesktop)
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue() * 0.14f;
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, -75f, 75f);
                ViewCamera.transform.localRotation = Quaternion.Euler(pitch, yaw, 0);
            }

            Vector3 forward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            Vector3 direction = forward * ((keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0)) +
                                right * ((keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0));
            if (threeDof == null || !threeDof.simulate3Dof)
                motionRoot.position += Vector3.ClampMagnitude(direction, 1f) * (1.25f * Time.deltaTime);
        }

        if (!trackingExercise)
            return;

        if (keys.tKey.wasPressedThisFrame)
            threeDof.simulate3Dof = !threeDof.simulate3Dof;

        if (keys.jKey.wasPressedThisFrame)
            motionRoot.position += Vector3.right * (motionRoot.position.x < 0 ? 3 : -3);
    }

    private void OnGUI()
    {
        if (!IsDesktop)
            return;

        string controls = trackingExercise
            ? $"WASD Move   |   RMB Look   |   T {(threeDof.simulate3Dof ? "3DoF" : "6DoF")}   |   J Pose jump"
            : "WASD Move   |   RMB Look   |   LMB Place   |   F Place at center";
        if (!string.IsNullOrEmpty(desktopInstructions))
            controls = desktopInstructions;
        GUI.Box(new Rect(12, 12, 465, 27), controls);
    }

    private void OnDestroy()
    {
        if (panel != null)
            Destroy(panel);
        if (runtimeFont != null)
            Destroy(runtimeFont);
    }
}
