using System;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

[RequireComponent(typeof(Lab7View), typeof(AnchorPersistence))]
public sealed class SceneQuery : MonoBehaviour
{
    [SerializeField] private GameObject effectMeshRoot;
    private EffectMesh effectMesh;
    [SerializeField] private GameObject sampleRoom;
    [SerializeField] private GameObject floorMarkerPrefab;
    [SerializeField] private Material surfaceMaterial;
    [SerializeField] private Transform controller;
    [SerializeField] private bool useDeviceRoomOnQuest = true;

    private MRUK mruk;
    private MRUKRoom currentRoom;
    private Lab7View view;
    private AnchorPersistence persistence;
    private GameObject floorMarker;
    private int surfaceMask;
    private bool roomReady;
    private bool wasTriggerPressed;
    private bool syntheticRoom;

    private async void Start()
    {
        view = GetComponent<Lab7View>();
        persistence = GetComponent<AnchorPersistence>();
        mruk = MRUK.Instance;
        effectMesh = effectMeshRoot != null ? effectMeshRoot.GetComponentInChildren<EffectMesh>(true) : null;
        if (mruk == null || effectMesh == null)
        {
            Debug.LogError("SceneQuery requires an MRUK prefab and EffectMesh.", this);
            return;
        }

        syntheticRoom = Application.isEditor || !useDeviceRoomOnQuest;
        int surfaceLayer = LayerMask.NameToLayer("Lab7Surfaces");
        surfaceMask = 1 << surfaceLayer;
        effectMesh.Layer = surfaceLayer;
        effectMesh.Colliders = true;
        effectMesh.MeshMaterial = surfaceMaterial;
        effectMesh.HideMesh = false;
        mruk.SceneLoadedEvent.AddListener(OnSceneLoaded);

        try
        {
            if (syntheticRoom)
            {
                if (sampleRoom == null)
                {
                    Debug.LogError("SceneQuery: the MRUK sample room reference is missing.", this);
                    return;
                }
                await mruk.LoadSceneFromPrefab(sampleRoom);
            }
            else
                await mruk.LoadSceneFromDevice(requestSceneCaptureIfNoDataFound: true);

            if (this != null && !roomReady)
                Debug.LogWarning("SceneQuery: MRUK did not report a loaded room.", this);
        }
        catch (Exception error)
        {
            if (this != null)
                Debug.LogWarning($"SceneQuery: room loading failed: {error.Message}", this);
        }
    }

    private void OnSceneLoaded()
    {
        var room = mruk.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogWarning("SceneQuery: no current room.", this);
            return;
        }

        if (effectMesh.EffectMeshObjects.Count == 0)
            effectMesh.CreateMesh(room);
        effectMesh.AddColliders();
        effectMesh.ToggleColliders = true;
        currentRoom = room;

        var floor = room.GetFloorAnchor();
        var walls = room.GetWallAnchors();
        Debug.Log($"SceneQuery: found {walls.Count} wall anchor(s).", this);

        if (floor != null)
        {
            if (floorMarker != null)
                Destroy(floorMarker);
            Vector3 position = floor.transform.position;
            floorMarker = Instantiate(floorMarkerPrefab, position + Vector3.up * 0.02f, Quaternion.identity);
            Debug.Log($"SceneQuery: floor marker placed at {position}.", this);
        }

        if (!roomReady)
            persistence.LoadSavedAnchor(syntheticRoom);
        roomReady = true;
    }

    private void Update()
    {
        if (!roomReady)
            return;

        Ray ray;
        if (view.IsDesktop)
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                ray = view.ViewCamera.ScreenPointToRay(mouse.position.ReadValue());
            else if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
                ray = view.ViewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            else
                return;
        }
        else
        {
            bool pressed = InputDevices.GetDeviceAtXRNode(XRNode.RightHand)
                .TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool trigger) && trigger;
            bool place = pressed && !wasTriggerPressed;
            wasTriggerPressed = pressed;
            if (!place)
                return;
            ray = new Ray(controller.position, controller.forward);
        }

        if (!Physics.Raycast(ray, out var hit, 12f, surfaceMask, QueryTriggerInteraction.Ignore) &&
            !currentRoom.Raycast(ray, 12f, out hit, out _))
        {
            Debug.Log("SceneQuery: no room surface hit. Aim at the visible floor or wall.", this);
            return;
        }

        Vector3 normal = Vector3.Dot(hit.normal, ray.direction) > 0f ? -hit.normal : hit.normal;
        Quaternion alignment = Quaternion.FromToRotation(Vector3.up, normal);
        persistence.CreateAndSaveAnchor(hit.point + normal * 0.03f, alignment, syntheticRoom);
    }

    private void OnDestroy()
    {
        if (mruk != null)
            mruk.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }
}
