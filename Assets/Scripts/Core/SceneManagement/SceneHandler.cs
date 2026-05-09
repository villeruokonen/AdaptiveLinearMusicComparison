using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Stores and loads specific scenes (for utility purposes)
/// </summary>
public class SceneHandler : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset _menuScene;
    [SerializeField] private SceneAsset _lobbyScene;
    [SerializeField] private SceneAsset _gameScene;

    void OnValidate()
    {
        if (_menuScene)
            _menuSceneName = _menuScene.name;

        if (_lobbyScene)
            _lobbySceneName = _lobbyScene.name;

        if (_gameScene)
            _gameSceneName = _gameScene.name;
    }
#endif

    [SerializeField] private string _menuSceneName;
    [SerializeField] private string _lobbySceneName;
    [SerializeField] private string _gameSceneName;

    private static SceneHandler _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Set the network scene to lobby scene. Can only be called by host
    /// </summary>
    public static void HostLoadLobby()
    {
        if (!NetworkManager.Singleton.IsHost)
            return;

        LoadScene(_instance._lobbySceneName);
    }

    public static void LoadMenuScene()
    {
        SceneManager.LoadScene(_instance._menuSceneName);
    }

    /// <summary>
    /// Set the network scene to game scene. Can only be called by host
    /// </summary>
    public static void HostLoadGameScene(Action onFinished = null)
    {
        if (!NetworkManager.Singleton.IsHost)
            return;

        LoadScene(_instance._gameSceneName, onFinished);
    }

    /// <summary>
    /// Load a scene. Can only be called by host
    /// </summary>
    /// <param name="sceneName">String name of the scene to be loaded</param>
    private static void LoadScene(string sceneName, Action onFinished = null)
    {
        if (!NetworkManager.Singleton.IsHost)
            return;

        NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);

        _instance.StartCoroutine(_instance.AwaitClientsLoadScene(sceneName, onFinished));
    }

    /// <summary>
    /// Coroutine to wait for all clients to load the scene
    /// </summary>
    /// <param name="sceneName">Name of the scene to be loaded</param>
    /// <returns></returns>
    private IEnumerator AwaitClientsLoadScene(string sceneName, Action onFinished = null)
    {
        var clientCount = NetworkManager.Singleton.ConnectedClientsIds.Count;
        var readyClients = new HashSet<ulong>();

        void OnClientLoaded(ulong clientId, string scene, LoadSceneMode loadSceneMode)
        {
            // In case multiple scenes are being loaded. Should never be done :P
            if (scene != sceneName)
                return;

            readyClients.Add(clientId);
        }

        NetworkManager.Singleton.SceneManager.OnLoadComplete += OnClientLoaded;

        // Wait for host to load scene
        while (!SceneManager.GetSceneByName(sceneName).isLoaded)
            yield return new WaitForEndOfFrame();

        // Wait for all the clients to finish loading
        while (readyClients.Count < clientCount)
            yield return new WaitForEndOfFrame();

        NetworkManager.Singleton.SceneManager.OnLoadComplete -= OnClientLoaded;

        // LoadingScreen.ToggleLoadingScreen(false);

        onFinished?.Invoke();
    }
}
