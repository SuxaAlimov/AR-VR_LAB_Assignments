using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject), typeof(MeshRenderer))]
public sealed class NetworkColorSync : NetworkBehaviour
{
    private readonly NetworkVariable<Color> syncedColor = new(Color.white);
    private Renderer surface;
    private MaterialPropertyBlock properties;

    private void Awake()
    {
        surface = GetComponent<Renderer>();
        properties = new MaterialPropertyBlock();
    }

    public override void OnNetworkSpawn()
    {
        ApplyColor(syncedColor.Value, syncedColor.Value);
        syncedColor.OnValueChanged += ApplyColor;
    }

    public override void OnNetworkDespawn()
    {
        syncedColor.OnValueChanged -= ApplyColor;
    }

    private void ApplyColor(Color previous, Color current)
    {
        surface.GetPropertyBlock(properties);
        properties.SetColor("_BaseColor", current);
        surface.SetPropertyBlock(properties);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RandomizeColorRpc()
    {
        syncedColor.Value = Color.HSVToRGB(Random.value, 0.72f, 0.95f);
    }

    private void OnGUI()
    {
        if (!IsSpawned)
            return;

        GUILayout.BeginArea(new Rect(12, 175, 220, 44), GUI.skin.box);
        if (GUILayout.Button("Randomize Color"))
            RandomizeColorRpc();
        GUILayout.EndArea();
    }
}
