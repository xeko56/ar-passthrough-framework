using UnityEngine;
using Fusion;

public class SnowballSpawner : MonoBehaviour
{
    [Header("Network Prefab")]
    public NetworkObject snowballPrefab;
    public float respawnDelay = 2f;

    private NetworkObject currentSnowball;
    private float respawnTimer;
    private NetworkRunner networkRunner;

    void Update()
    {
        // 1. Find the runner if we don't have it yet
        if (networkRunner == null)
        {
            networkRunner = Object.FindFirstObjectByType<NetworkRunner>();
        }

        // 2. Guard rail: Only proceed if the runner exists, is active, and is fully initialized
        if (networkRunner == null || !networkRunner.IsRunning || !networkRunner.IsCloudReady) return;

        // 3. Spawning countdown loop
        if (currentSnowball == null)
        {
            respawnTimer += Time.deltaTime;
            if (respawnTimer >= respawnDelay)
            {
                SpawnSnowball();
            }
        }
    }

    void SpawnSnowball()
    {
        if (snowballPrefab == null || networkRunner == null || currentSnowball != null) return;

        // Force explicit local variables to avoid timing mismatch allocations
        Vector3 spawnPos = transform.position;
        Quaternion spawnRot = transform.rotation;
        PlayerRef localPlayer = networkRunner.LocalPlayer;

        // Execute the native spawn
        currentSnowball = networkRunner.Spawn(
            snowballPrefab,
            spawnPos,
            spawnRot,
            localPlayer
        );

        respawnTimer = 0f;
    }
}