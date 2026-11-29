using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class PushableCrateNetwork : NetworkBehaviour
{
    public float pushForce = 4f;
    private Rigidbody body;
    private float nextPushTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void RequestPush()
    {
        if (IsSpawned)
            RequestPushRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestPushRpc(RpcParams parameters = default)
    {
        ulong playerId = parameters.Receive.SenderClientId;
        if (Time.unscaledTime < nextPushTime ||
            !NetworkManager.ConnectedClients.TryGetValue(playerId, out var client) ||
            client.PlayerObject == null)
            return;

        Vector3 direction = Vector3.ProjectOnPlane(
            body.position - client.PlayerObject.transform.position, Vector3.up);
        if (direction.sqrMagnitude < 0.001f || direction.sqrMagnitude > 2.25f)
            return;

        nextPushTime = Time.unscaledTime + 0.12f;
        body.AddForce(direction.normalized * pushForce, ForceMode.Impulse);
    }
}
