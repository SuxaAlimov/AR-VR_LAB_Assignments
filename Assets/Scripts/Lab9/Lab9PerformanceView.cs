using UnityEngine;
using UnityEngine.InputSystem;

public sealed class Lab9PerformanceView : MonoBehaviour
{
    [SerializeField] private string profile;
    [SerializeField] private GameObject staticGeometry;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        transform.GetPositionAndRotation(out startPosition, out startRotation);
    }

    private void Start()
    {
        if (staticGeometry == null || !Application.isEditor)
            return;

        var renderer = staticGeometry.GetComponentInChildren<MeshRenderer>();
        if (renderer != null && !renderer.isPartOfStaticBatch)
            StaticBatchingUtility.Combine(staticGeometry);
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null)
            return;

        if (keys.rKey.wasPressedThisFrame)
            transform.SetPositionAndRotation(startPosition, startRotation);

        float forward = (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0);
        float sideways = (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0);
        transform.position += Vector3.ClampMagnitude(transform.forward * forward +
            transform.right * sideways, 1f) * (3f * Time.deltaTime);
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 320, 44), $"{profile}\nWASD dolly   |   R reset view for Stats comparison");
    }
}
