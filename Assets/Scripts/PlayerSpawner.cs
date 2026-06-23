using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour, INetworkRunnerCallbacks
{
    [Header("Avatar Prefabs")]
    public NetworkObject localPlayerPrefab;
    public NetworkObject remotePlayerPrefab;

    private Dictionary<PlayerRef, NetworkObject> _spawnedPlayers = new Dictionary<PlayerRef, NetworkObject>();

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (player == runner.LocalPlayer)
        {
            // Spawn you slightly above the floor so you land cleanly
            Vector3 spawnPos = new Vector3(-0.5f, -0.1f, 0);
            NetworkObject myRig = runner.Spawn(localPlayerPrefab, spawnPos, Quaternion.identity, player);
            _spawnedPlayers.Add(player, myRig);
        }
        else
        {
            // Spawn the remote capsule slightly raised and 2 meters forward
            Vector3 remoteSpawnPos = new Vector3(0, 0, 2f);
            NetworkObject peerAvatar = runner.Spawn(remotePlayerPrefab, remoteSpawnPos, Quaternion.identity, player);
            _spawnedPlayers.Add(player, peerAvatar);
        }
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (_spawnedPlayers.TryGetValue(player, out NetworkObject avatar))
        {
            runner.Despawn(avatar);
            _spawnedPlayers.Remove(player);
        }
    }

    // Required empty interface methods for Fusion 2
    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

    // Fixed Fusion 2 signatures:
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, System.ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}