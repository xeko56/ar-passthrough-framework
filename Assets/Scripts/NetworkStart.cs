using Fusion;
using UnityEngine;

public class NetworkStart : MonoBehaviour
{
    private NetworkRunner _runner;

    async void Start()
    {
        _runner = GetComponent<NetworkRunner>();
        if (_runner == null) _runner = gameObject.AddComponent<NetworkRunner>();

        _runner.ProvideInput = true;

        // Forcefully ensure the scene manager and object provider are attached
        var sceneManager = GetComponent<NetworkSceneManagerDefault>();
        if (sceneManager == null) sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();

        var objectProvider = GetComponent<NetworkObjectProviderDefault>();
        if (objectProvider == null) objectProvider = gameObject.AddComponent<NetworkObjectProviderDefault>();

        await _runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Shared,
            SessionName = "SnowballTestRoom",
            SceneManager = sceneManager,
            ObjectProvider = objectProvider // <-- EXPLICITLY PASS THIS TO FIX LINE 110 NULL REFERENCE
        });
    }
}