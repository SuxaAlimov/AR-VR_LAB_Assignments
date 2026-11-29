using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

[DefaultExecutionOrder(-200)]
public sealed class Lab6Locomotion : MonoBehaviour
{
    [SerializeField] private GameObject metaRig;
    [SerializeField] private GameObject metaInteractions;
    [SerializeField] private Camera trackedCamera;
    [SerializeField] private Transform trackingSpace;
    [SerializeField] private Transform rightController;
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject testCrate;
    [SerializeField] private Material rayMaterial;
    [SerializeField] private bool desktopPreview = true;

    private const int TeleportInteraction = 1 << 8;
    private bool desktop;
    private Camera view;
    private Transform pointer;
    private ComfortVignette vignette;
    private InputAction motion;
    private InputAction rotation;

    private void Awake()
    {
        desktop = Application.isEditor && desktopPreview;
        metaInteractions.SetActive(false);

        GameObject originObject = metaRig;
        view = trackedCamera;
        Transform offset = trackingSpace;
        if (desktop)
        {
            metaRig.SetActive(false);
            originObject = gameObject;
            offset = new GameObject("Desktop Camera Offset").transform;
            offset.SetParent(transform, false);
            view = new GameObject("Lab 6 Desktop Camera").AddComponent<Camera>();
            view.transform.SetParent(offset, false);
            view.transform.localPosition = Vector3.up * 1.65f;
            view.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
            view.stereoTargetEye = StereoTargetEyeMask.None;
            view.nearClipPlane = 0.03f;
        }

        originObject.SetActive(false);
        var origin = originObject.AddComponent<XROrigin>();
        origin.Origin = originObject;
        origin.Camera = view;
        origin.CameraFloorOffsetObject = offset.gameObject;
        origin.CameraYOffset = 0f;
        origin.RequestedTrackingOriginMode = desktop
            ? XROrigin.TrackingOriginMode.NotSpecified : XROrigin.TrackingOriginMode.Floor;

        var controller = originObject.AddComponent<CharacterController>();
        controller.height = 1.75f;
        controller.radius = 0.2f;
        controller.center = Vector3.up * (controller.height * 0.5f);
        controller.stepOffset = 0.22f;

        var transformer = originObject.AddComponent<XRBodyTransformer>();
        transformer.xrOrigin = origin;
        var mediator = originObject.AddComponent<LocomotionMediator>();
        var teleport = originObject.AddComponent<TeleportationProvider>();
        teleport.mediator = mediator;
        var move = originObject.AddComponent<ContinuousMoveProvider>();
        move.mediator = mediator;
        move.forwardSource = view.transform;
        move.moveSpeed = 1.8f;
        var turn = originObject.AddComponent<ContinuousTurnProvider>();
        turn.mediator = mediator;
        turn.turnSpeed = 65f;
        ConfigureMovement(move, turn);
        originObject.SetActive(true);

        var manager = gameObject.AddComponent<XRInteractionManager>();
        var area = floor.AddComponent<TeleportationArea>();
        area.interactionManager = manager;
        area.teleportationProvider = teleport;
        area.teleportTrigger = BaseTeleportationInteractable.TeleportTrigger.OnSelectEntered;
        area.interactionLayers = TeleportInteraction;

        var crate = testCrate.AddComponent<XRGrabInteractable>();
        crate.interactionManager = manager;
        crate.useDynamicAttach = true;
        crate.throwOnDetach = true;
        crate.trackRotation = !desktop;

        pointer = rightController;
        if (desktop)
        {
            pointer = new GameObject("Desktop Pointer").transform;
            pointer.SetParent(transform, false);
        }

        int groundMask = LayerMask.GetMask("Lab6Ground");
        CreateRay(manager, "Teleport Ray", TeleportInteraction,
            desktop ? "<Mouse>/rightButton" : "<XRController>{RightHand}/primaryButton", groundMask, !desktop);
        CreateRay(manager, "Grab Ray", 1,
            desktop ? "<Mouse>/leftButton" : "<XRController>{RightHand}/gripPressed", ~groundMask, false);
        BuildVignette(originObject.transform);
    }

    private void ConfigureMovement(ContinuousMoveProvider move, ContinuousTurnProvider turn)
    {
        motion = new InputAction("Lab 6 Move", InputActionType.Value);
        rotation = new InputAction("Lab 6 Turn", InputActionType.Value);
        if (desktop)
        {
            motion.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            rotation.AddCompositeBinding("2DVector")
                .With("Left", "<Keyboard>/q").With("Right", "<Keyboard>/e");
        }
        else
        {
            motion.AddBinding("<XRController>{LeftHand}/primary2DAxis");
            rotation.AddBinding("<XRController>{RightHand}/primary2DAxis");
        }

        move.leftHandMoveInput.inputAction = motion;
        move.leftHandMoveInput.inputSourceMode = XRInputValueReader<Vector2>.InputSourceMode.InputAction;
        turn.rightHandTurnInput.inputAction = rotation;
        turn.rightHandTurnInput.inputSourceMode = XRInputValueReader<Vector2>.InputSourceMode.InputAction;
    }

    private void CreateRay(XRInteractionManager manager, string rayName, int interactionMask,
        string binding, int physicsMask, bool showLine)
    {
        var rayObject = new GameObject(rayName);
        rayObject.SetActive(false);
        rayObject.transform.SetParent(pointer, false);
        var ray = rayObject.AddComponent<XRRayInteractor>();
        ray.interactionManager = manager;
        ray.interactionLayers = interactionMask;
        ray.raycastMask = physicsMask;
        ray.raycastTriggerInteraction = QueryTriggerInteraction.Ignore;
        ray.maxRaycastDistance = 15f;
        ray.enableUIInteraction = false;
        ray.useForceGrab = false;
        ray.selectInput.inputSourceMode = XRInputButtonReader.InputSourceMode.InputAction;
        ray.selectInput.inputActionPerformed.AddBinding(binding);
        ray.selectInput.inputActionValue.AddBinding(binding);

        if (showLine)
        {
            rayObject.AddComponent<LineRenderer>().sharedMaterial = rayMaterial;
            rayObject.AddComponent<XRInteractorLineVisual>().lineWidth = 0.006f;
        }
        rayObject.SetActive(true);
    }

    private void BuildVignette(Transform trackedOrigin)
    {
        var canvasObject = new GameObject("Comfort Vignette", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup));
        canvasObject.SetActive(false);
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = view;
        canvas.planeDistance = 0.35f;
        canvas.sortingOrder = 30;

        var group = canvasObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
        AddEdge(canvasObject.transform, "Left", new Vector2(0, 0), new Vector2(0.12f, 1));
        AddEdge(canvasObject.transform, "Right", new Vector2(0.88f, 0), new Vector2(1, 1));
        AddEdge(canvasObject.transform, "Bottom", new Vector2(0.12f, 0), new Vector2(0.88f, 0.14f));
        AddEdge(canvasObject.transform, "Top", new Vector2(0.12f, 0.86f), new Vector2(0.88f, 1));

        vignette = canvasObject.AddComponent<ComfortVignette>();
        vignette.trackedOrigin = trackedOrigin;
        vignette.vignetteGroup = group;
        canvasObject.SetActive(true);
    }

    private static void AddEdge(Transform parent, string edgeName, Vector2 min, Vector2 max)
    {
        var bar = new GameObject(edgeName, typeof(RectTransform), typeof(Image));
        var rect = bar.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = bar.GetComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.82f);
        image.raycastTarget = false;
    }

    private void Update()
    {
        if (desktop && Mouse.current != null)
        {
            Ray ray = view.ScreenPointToRay(Mouse.current.position.ReadValue());
            pointer.SetPositionAndRotation(ray.origin, Quaternion.LookRotation(ray.direction));
        }

        if (Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame)
            vignette.enabled = !vignette.enabled;
    }

    private void OnGUI()
    {
        if (desktop)
            GUI.Box(new Rect(16, 16, 370, 48),
                "WASD  Move    Q / E  Turn    V  Comfort\nLeft mouse  Grab    Right mouse  Teleport");
    }
}
