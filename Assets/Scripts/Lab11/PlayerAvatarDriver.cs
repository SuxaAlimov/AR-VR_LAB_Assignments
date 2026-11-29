using Unity.Netcode;
using UnityEngine;

public sealed class PlayerAvatarDriver : NetworkBehaviour
{
    public Transform headTarget;

    public override void OnNetworkSpawn()
    {
        var renderer = GetComponent<Renderer>();
        renderer.enabled = !IsOwner;
        if (!IsOwner)
        {
            var properties = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(properties);
            properties.SetColor("_BaseColor", OwnerClientId % 2 == 0
                ? new Color(0.04f, 0.7f, 0.95f) : new Color(0.9f, 0.2f, 0.8f));
            renderer.SetPropertyBlock(properties);
            return;
        }

        Camera view = Camera.main;
        headTarget = view != null ? view.transform : headTarget;
        if (view != null && view.TryGetComponent<Lab11DesktopView>(out var desktop))
            desktop.SetSpawn(OwnerClientId);
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner || headTarget == null)
            return;

        float yaw = headTarget.eulerAngles.y;
        transform.SetPositionAndRotation(headTarget.position - Vector3.up * 0.8f,
            Quaternion.Euler(0f, yaw, 0f));
    }
}
