using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

[RequireComponent(typeof(Lab5InteractionRig))]
public sealed class Lab5SpatialMenu : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private Transform spawnPoint;

    private enum Attachment { World, Hand, Head }

    private Lab5InteractionRig rig;
    private RectTransform menu;
    private HeadLockedMenu headLock;
    private Text modeLabel;
    private Font font;
    private Attachment attachment;
    private InputAction cycleMode;

    private void Start()
    {
        rig = GetComponent<Lab5InteractionRig>();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var canvasObject = new GameObject("SpatialMenu", typeof(RectTransform), typeof(Canvas));
        menu = canvasObject.GetComponent<RectTransform>();
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = rig.ViewCamera;
        menu.sizeDelta = new Vector2(400f, 300f);
        canvasObject.AddComponent<GraphicRaycaster>();
        canvasObject.AddComponent<TrackedDeviceGraphicRaycaster>();

        var actions = canvasObject.AddComponent<MenuActions>();
        actions.targetRenderer = targetRenderer;
        actions.spawnPrefab = spawnPrefab;
        actions.spawnPoint = spawnPoint;
        headLock = canvasObject.AddComponent<HeadLockedMenu>();
        headLock.headCamera = rig.ViewCamera.transform;

        var panel = MakeRect("Background", menu, Vector2.zero, menu.sizeDelta);
        var background = panel.gameObject.AddComponent<Image>();
        background.color = new Color(0.055f, 0.085f, 0.14f, 1f);
        background.raycastTarget = false;

        AddText("Title", menu, "Spatial Menu", new Vector2(0, 112), 40);
        modeLabel = AddText("Attachment Mode", menu, "", new Vector2(0, 75), 25);
        AddButton("ChangeColorButton", "Change color", 22, actions.ChangeColor);
        AddButton("SpawnObjectButton", "Spawn object", -44, actions.SpawnObject);
        AddButton("ResetSceneButton", "Reset scene", -110, actions.ResetScene);
        SetAttachment(Attachment.World);
        cycleMode = new InputAction("Cycle menu attachment", InputActionType.Button,
            "<XRController>{RightHand}/primaryButton");
        cycleMode.Enable();
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys != null && keys.digit1Key.wasPressedThisFrame)
            SetAttachment(Attachment.World);
        else if (keys != null && keys.digit2Key.wasPressedThisFrame)
            SetAttachment(Attachment.Hand);
        else if (keys != null && keys.digit3Key.wasPressedThisFrame)
            SetAttachment(Attachment.Head);
        else if (cycleMode.WasPressedThisFrame())
            SetAttachment((Attachment)(((int)attachment + 1) % 3));
    }

    private void LateUpdate()
    {
        if (attachment != Attachment.Hand)
            return;

        Transform head = rig.ViewCamera.transform;
        Vector3 away = menu.position - head.position;
        if (away.sqrMagnitude > 0.001f)
            menu.rotation = Quaternion.LookRotation(away, head.up);
    }

    private void SetAttachment(Attachment mode)
    {
        attachment = mode;
        headLock.enabled = mode == Attachment.Head;
        menu.SetParent(mode == Attachment.Hand ? rig.MenuHand : transform, false);
        menu.localScale = Vector3.one * (rig.IsDesktop ? 0.00165f : 0.00125f);
        menu.localRotation = Quaternion.identity;

        if (mode == Attachment.Hand)
        {
            menu.localPosition = rig.IsDesktop
                ? new Vector3(-0.22f, 0.04f, 0f)
                : new Vector3(-0.22f, 0.12f, 0.22f);
        }
        else if (mode == Attachment.World)
        {
            menu.position = new Vector3(-0.38f, 1.42f, 1.5f);
        }

        modeLabel.text = mode + "-locked";
        Debug.Log("Menu attachment: " + mode, this);
    }

    private static RectTransform MakeRect(string name, Transform parent, Vector2 center, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = center;
        rect.sizeDelta = size;
        return rect;
    }

    private Text AddText(string name, Transform parent, string label, Vector2 center, int size)
    {
        var rect = MakeRect(name, parent, center, new Vector2(340, 46));
        var text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.text = label;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void AddButton(string name, string label, float y, UnityAction action)
    {
        var rect = MakeRect(name, menu, new Vector2(0, y), new Vector2(350, 56));
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = new Color(0.16f, 0.34f, 0.58f);
        colors.highlightedColor = new Color(0.24f, 0.55f, 0.83f);
        colors.pressedColor = new Color(0.09f, 0.25f, 0.46f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;
        button.onClick.AddListener(action);
        AddText("Text", rect, label, Vector2.zero, 32);
    }

    private void OnDestroy()
    {
        cycleMode?.Dispose();
        if (menu != null)
            Destroy(menu.gameObject);
    }
}
