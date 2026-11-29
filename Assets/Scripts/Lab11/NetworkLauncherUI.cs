using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

[RequireComponent(typeof(NetworkManager), typeof(UnityTransport))]
public sealed class NetworkLauncherUI : MonoBehaviour
{
    public string ip = "127.0.0.1";
    public ushort port = 7777;
    [SerializeField] private GameObject playerAvatarPrefab;

    private NetworkManager manager;
    private UnityTransport transport;
    private bool runInBackgroundBeforeLab;
    private string status = "Open a second copy of this build.";

    private void Awake()
    {
        runInBackgroundBeforeLab = Application.runInBackground;
        Application.runInBackground = true;
        if (!Application.isEditor)
            Screen.SetResolution(960, 600, FullScreenMode.Windowed);

        manager = GetComponent<NetworkManager>();
        transport = GetComponent<UnityTransport>();
        manager.NetworkConfig ??= new NetworkConfig();
        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.EnableSceneManagement = true;
        manager.NetworkConfig.PlayerPrefab = playerAvatarPrefab;
    }

    private void OnDestroy()
    {
        Application.runInBackground = runInBackgroundBeforeLab;
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(12, 12, 340, 158), GUI.skin.box);
        if (manager.IsListening)
        {
            string role = manager.IsHost ? "HOST" : manager.IsServer ? "SERVER" : "CLIENT";
            GUILayout.Label((manager.IsConnectedClient || manager.IsServer ? "Connected as: " : "Connecting as: ") + role);
            GUILayout.Label($"{ip}:{port}");
            if (playerAvatarPrefab != null)
            {
                int avatars = FindObjectsByType<PlayerAvatarDriver>(FindObjectsSortMode.None).Length;
                GUILayout.Label($"Avatars in this session: {avatars}");
                GUILayout.Label("WASD move   |   Hold right mouse to look");
            }
            if (GUILayout.Button("Disconnect"))
            {
                manager.Shutdown();
                status = "Disconnected.";
            }
        }
        else
        {
            GUILayout.Label($"Week 11   |   {ip}:{port}");
            if (GUILayout.Button("Start Host"))
                StartConnection(true);
            if (GUILayout.Button("Start Client"))
                StartConnection(false);
            GUILayout.Label(string.IsNullOrEmpty(manager.DisconnectReason) ? status : manager.DisconnectReason);
        }
        GUILayout.EndArea();
    }

    private void StartConnection(bool host)
    {
        transport.SetConnectionData(ip, port, ip);
        bool started = host ? manager.StartHost() : manager.StartClient();
        status = started ? "Connection started." : "Could not start. Check the port and Console.";
    }
}
