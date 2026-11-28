using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit.UI;

[DefaultExecutionOrder(-200)]
public sealed class Lab5InteractionRig : MonoBehaviour
{
    [SerializeField] private GameObject xrRig;
    [SerializeField] private Camera xrCamera;
    [SerializeField] private Transform rightController;
    [SerializeField] private bool desktopPreview = true;
    [SerializeField] private GameObject nearTarget;
    [SerializeField] private GameObject farTarget;
    [SerializeField] private Material rayMaterial;

    internal bool IsDesktop { get; private set; }
    internal Camera ViewCamera { get; private set; }
    internal Transform MenuHand { get; private set; }

    private XRDirectInteractor direct;
    private XRRayInteractor ray;
    private Transform cursorPose;
    private bool useDirect;

    private void Awake()
    {
        IsDesktop = Application.isEditor && desktopPreview;
        ViewCamera = xrCamera;
        MenuHand = rightController;

        if (IsDesktop)
        {
            xrRig.SetActive(false);
            ViewCamera = new GameObject("Lab 5 Desktop Camera").AddComponent<Camera>();
            ViewCamera.transform.SetParent(transform, false);
            ViewCamera.transform.SetPositionAndRotation(new Vector3(0f, 1.55f, -0.85f),
                Quaternion.Euler(6f, 0f, 0f));
            ViewCamera.stereoTargetEye = StereoTargetEyeMask.None;
            ViewCamera.nearClipPlane = 0.03f;
            cursorPose = new GameObject("Desktop Interactor Pose").transform;
            cursorPose.SetParent(transform, false);
            MenuHand = new GameObject("Desktop Hand Anchor").transform;
            MenuHand.SetParent(ViewCamera.transform, false);
            MenuHand.localPosition = new Vector3(0.18f, -0.08f, 0.9f);
        }

        var manager = gameObject.AddComponent<XRInteractionManager>();
        Transform pose = IsDesktop ? cursorPose : rightController;

        var directObject = CreateInteractor("Direct Interactor", pose);
        var proximity = directObject.AddComponent<SphereCollider>();
        proximity.radius = 0.075f;
        proximity.isTrigger = true;
        var body = directObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        direct = directObject.AddComponent<XRDirectInteractor>();
        direct.interactionManager = manager;
        Bind(direct.selectInput, IsDesktop ? "<Mouse>/leftButton" : "<XRController>{RightHand}/gripPressed");
        directObject.SetActive(!IsDesktop);

        if (nearTarget == null)
        {
            var eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));
            eventObject.transform.SetParent(transform, false);
            var inputModule = eventObject.GetComponent<XRUIInputModule>();
            inputModule.enableXRInput = !IsDesktop;
            inputModule.enableMouseInput = IsDesktop;
        }

        var rayObject = CreateInteractor("Ray Interactor", pose);
        ray = rayObject.AddComponent<XRRayInteractor>();
        ray.interactionManager = manager;
        ray.lineType = XRRayInteractor.LineType.StraightLine;
        ray.maxRaycastDistance = 8f;
        ray.raycastTriggerInteraction = QueryTriggerInteraction.Ignore;
        ray.enableUIInteraction = !IsDesktop && nearTarget == null;
        Bind(ray.selectInput, IsDesktop ? "<Mouse>/leftButton" : "<XRController>{RightHand}/triggerPressed");
        Bind(ray.uiPressInput, "<XRController>{RightHand}/triggerPressed");
        if (!IsDesktop)
        {
            var line = rayObject.AddComponent<LineRenderer>();
            line.sharedMaterial = rayMaterial;
            var visual = rayObject.AddComponent<XRInteractorLineVisual>();
            visual.lineWidth = 0.004f;
        }
        rayObject.SetActive(!IsDesktop || nearTarget != null);

        if (nearTarget != null && farTarget != null)
        {
            ConfigureTarget(nearTarget, manager);
            ConfigureTarget(farTarget, manager);
        }
    }

    private static GameObject CreateInteractor(string name, Transform parent)
    {
        var child = new GameObject(name);
        child.SetActive(false);
        child.transform.SetParent(parent, false);
        return child;
    }

    private static void Bind(XRInputButtonReader input, string binding)
    {
        input.inputSourceMode = XRInputButtonReader.InputSourceMode.InputAction;
        input.inputActionPerformed.AddBinding(binding);
        input.inputActionValue.AddBinding(binding);
    }

    private static void ConfigureTarget(GameObject target, XRInteractionManager manager)
    {
        var feedback = target.GetComponent<InteractionFeedback>();
        var interactable = target.AddComponent<XRSimpleInteractable>();
        interactable.interactionManager = manager;
        interactable.hoverEntered.AddListener(_ => feedback.OnHoverStart());
        interactable.hoverExited.AddListener(_ => feedback.OnHoverEnd());
        interactable.selectEntered.AddListener(_ => feedback.OnSelected());
        interactable.selectExited.AddListener(_ => feedback.OnDeselected());
    }

    private void Update()
    {
        if (!IsDesktop || Mouse.current == null)
            return;

        if (nearTarget != null && Keyboard.current != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
                SetDirect(true);
            else if (Keyboard.current.eKey.wasPressedThisFrame)
                SetDirect(false);
        }

        Ray pointer = ViewCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Vector3 position = pointer.origin;
        if (useDirect)
        {
            var reachPlane = new Plane(Vector3.forward, nearTarget.transform.position);
            if (reachPlane.Raycast(pointer, out float distance))
                position = pointer.GetPoint(distance);
        }
        cursorPose.SetPositionAndRotation(position, Quaternion.LookRotation(pointer.direction));
    }

    private void SetDirect(bool enabled)
    {
        if (useDirect == enabled)
            return;

        useDirect = enabled;
        direct.gameObject.SetActive(enabled);
        ray.gameObject.SetActive(!enabled);
        Debug.Log("Desktop input: " + (enabled ? "Direct" : "Ray"), this);
    }
}
