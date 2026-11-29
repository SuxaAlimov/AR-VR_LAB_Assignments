using System;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

[RequireComponent(typeof(Lab7View))]
public sealed class SceneQuery : MonoBehaviour
{
    [SerializeField] private GameObject effectMeshRoot;
    private EffectMesh effectMesh;
    [SerializeField] private GameObject sampleRoom;
    [SerializeField] private GameObject floorMarkerPrefab;
    [SerializeField] private Material surfaceMaterial;
    [SerializeField] private Transform controller;
    [SerializeField] private bool useDeviceRoomOnQuest = true;

    [SerializeField] private bool loadRoomInDesktopPreview = true;
    [SerializeField] private bool enablePlacement = true;
    [SerializeField] private bool showFloorMarker = true;
    [SerializeField] private bool hideEffectMeshOnDevice;

    public event Action<MRUKRoom> RoomLoaded;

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
        if (view.IsDesktop && !loadRoomInDesktopPreview)
            return;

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
        effectMesh.HideMesh = hideEffectMeshOnDevice && !syntheticRoom;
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

        if (showFloorMarker && floor != null)
        {
            if (floorMarker != null)
                Destroy(floorMarker);
            Vector3 position = floor.transform.position;
            floorMarker = Instantiate(floorMarkerPrefab, position + Vector3.up * 0.02f, Quaternion.identity);
            Debug.Log($"SceneQuery: floor marker placed at {position}.", this);
        }

        if (!roomReady && enablePlacement && persistence != null)
            persistence.LoadSavedAnchor(syntheticRoom);
        roomReady = true;
        RoomLoaded?.Invoke(room);
    }

    private void Update()
    {
        if (!enablePlacement || persistence == null || !roomReady || currentRoom == null)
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

        if (!TryGetSurface(ray, out Vector3 point, out Vector3 normal))
        {
            Debug.Log("SceneQuery: no room surface hit. Aim at the visible floor or wall.", this);
            return;
        }

        if (Vector3.Dot(normal, ray.direction) > 0f)
            normal = -normal;
        Quaternion alignment = Quaternion.FromToRotation(Vector3.up, normal);
        persistence.CreateAndSaveAnchor(point + normal * 0.03f, alignment, syntheticRoom);
    }

    private bool TryGetSurface(Ray ray, out Vector3 point, out Vector3 normal)
    {
        const float maxDistance = 12f;
        if (Physics.Raycast(ray, out var hit, maxDistance, surfaceMask, QueryTriggerInteraction.Ignore))
        {
            point = hit.point;
            normal = hit.normal;
            return true;
        }

        // A synthetic room can have visible planes without usable mesh colliders.
        // Intersect its bounded floor and wall planes directly.
        float distance = maxDistance;
        point = Vector3.zero;
        normal = Vector3.zero;
        bool found = TryAnchorPlane(currentRoom.GetFloorAnchor(), ray, ref distance, ref point, ref normal);
        var walls = currentRoom.GetWallAnchors();
        if (walls != null)
        {
            foreach (var wall in walls)
                found |= TryAnchorPlane(wall, ray, ref distance, ref point, ref normal);
        }
        return found;
    }

    private static bool TryAnchorPlane(MRUKAnchor anchor, Ray ray, ref float closest,
        ref Vector3 point, ref Vector3 normal)
    {
        if (anchor == null || !anchor.PlaneRect.HasValue)
            return false;

        Transform anchorTransform = anchor.transform;
        Vector3 planeNormal = anchorTransform.forward;
        float denominator = Vector3.Dot(planeNormal, ray.direction);
        if (Mathf.Abs(denominator) < 0.0001f)
            return false;

        float distance = Vector3.Dot(anchorTransform.position - ray.origin, planeNormal) / denominator;
        if (distance <= 0f || distance >= closest)
            return false;

        Vector3 candidate = ray.GetPoint(distance);
        Vector3 local = anchorTransform.InverseTransformPoint(candidate);
        if (!anchor.PlaneRect.Value.Contains(new Vector2(local.x, local.y)))
            return false;

        closest = distance;
        point = candidate;
        normal = planeNormal;
        return true;
    }

    private void OnDestroy()
    {
        if (mruk != null)
            mruk.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }
}
